using System.Net;
using System.Net.Sockets;
using System.Text;
using Microsoft.Extensions.Options;
using RecepcionUbicaciones.Configuration;
using RecepcionUbicaciones.Hubs;
using RecepcionUbicaciones.Models;
using RecepcionUbicaciones.Services.Interfaces;

namespace RecepcionUbicaciones.Services;

/// <summary>
/// Servicio de escucha UDP para recepción de ubicaciones GPS
/// Equivalente a UDPServer.js del proyecto original
/// </summary>
public class UdpListenerService : BackgroundService
{
    private readonly ILogger<UdpListenerService> _logger;
    private readonly ServerConfig _config;
    private readonly IServiceProvider _serviceProvider;
    private UdpClient? _udpClient;
    private readonly Dictionary<string, (byte[] Buffer, DateTime LastReceived)> _deviceBuffers = new();

    public UdpListenerService(
        ILogger<UdpListenerService> logger,
        IOptions<ServerConfig> config,
        IServiceProvider serviceProvider)
    {
        _logger = logger;
        _config = config.Value;
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Iniciando servidor UDP en puerto {Port}", _config.Ports.UDP);

        try
        {
            _udpClient = new UdpClient(_config.Ports.UDP);
            _logger.LogInformation("Servidor UDP escuchando en puerto {Port}", _config.Ports.UDP);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var result = await _udpClient.ReceiveAsync(stoppingToken);
                    _ = ProcessMessageAsync(result.Buffer, result.RemoteEndPoint, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al recibir mensaje UDP");
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fatal en servidor UDP");
            throw;
        }
        finally
        {
            _udpClient?.Close();
        }
    }

    private async Task ProcessMessageAsync(byte[] data, IPEndPoint remoteEndPoint, CancellationToken cancellationToken)
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var detectorService = scope.ServiceProvider.GetRequiredService<IDetectorService>();
            var parserService = scope.ServiceProvider.GetRequiredService<IParserService>();
            var mongoService = scope.ServiceProvider.GetRequiredService<IMongoDbService>();
            var hubService = scope.ServiceProvider.GetRequiredService<ILocationHubService>();

            // Detectar el tipo de dispositivo
            var detected = detectorService.Detect(data, "UDP");

            if (detected == null)
            {
                _logger.LogWarning("Dispositivo no detectado desde {RemoteEndPoint}. Trama: {Trama}",
                    remoteEndPoint, BitConverter.ToString(data));
                return;
            }

            _logger.LogDebug("Dispositivo detectado: {DeviceType} desde {RemoteEndPoint}",
                detected.DeviceType, remoteEndPoint);

            // Parsear la trama
            var result = parserService.Parse(data, remoteEndPoint.Address.ToString(), remoteEndPoint.Port, detected.DeviceType);

            if (result == null || !result.Success)
            {
                _logger.LogWarning("No se pudieron parsear reportes para {DeviceType}: {Error}", 
                    detected.DeviceType, result?.Error ?? "Unknown error");
                return;
            }

            // Obtener reportes (puede ser uno o múltiples)
            var reports = new List<GpsReport>();
            if (result.Json != null)
            {
                reports.Add(result.Json);
            }
            if (result.MultipleReports?.Ubicaciones != null)
            {
                reports.AddRange(result.MultipleReports.Ubicaciones);
            }

            if (reports.Count == 0)
            {
                _logger.LogWarning("No se obtuvieron reportes para {DeviceType}", detected.DeviceType);
                return;
            }

            // Procesar cada reporte
            foreach (var report in reports)
            {
                // Guardar en MongoDB
                await mongoService.InsertReportAsync(report);

                // Broadcast por SignalR
                await hubService.BroadcastLocationAsync(report);

                _logger.LogInformation(
                    "Ubicación guardada - GPS_ID: {GpsId}, Lat: {Lat}, Lon: {Lon}, Vel: {Vel}",
                    report.GPS_ID, report.GPS_Latitud, report.GPS_Longitud, report.GPS_Velocidad);
            }

            // Enviar ACK si es necesario (desde el resultado del parser o del detector)
            var ackToSend = result.Response ?? detected.AckData;
            if (ackToSend != null)
            {
                await SendAckAsync(ackToSend, remoteEndPoint, cancellationToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error procesando mensaje UDP desde {RemoteEndPoint}", remoteEndPoint);
        }
    }

    private async Task SendAckAsync(byte[] ackData, IPEndPoint remoteEndPoint, CancellationToken cancellationToken)
    {
        try
        {
            if (_udpClient != null)
            {
                await _udpClient.SendAsync(ackData, ackData.Length, remoteEndPoint);
                _logger.LogDebug("ACK enviado a {RemoteEndPoint}", remoteEndPoint);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error enviando ACK a {RemoteEndPoint}", remoteEndPoint);
        }
    }

    public override void Dispose()
    {
        _udpClient?.Dispose();
        base.Dispose();
    }
}
