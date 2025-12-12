using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using Microsoft.Extensions.Options;
using RecepcionUbicaciones.Configuration;
using RecepcionUbicaciones.Hubs;
using RecepcionUbicaciones.Models;
using RecepcionUbicaciones.Services.Interfaces;

namespace RecepcionUbicaciones.Services;

/// <summary>
/// Servicio de escucha TCP para recepción de ubicaciones GPS
/// Equivalente a la funcionalidad TCP del proyecto original
/// </summary>
public class TcpListenerService : BackgroundService
{
    private readonly ILogger<TcpListenerService> _logger;
    private readonly ServerConfig _config;
    private readonly IServiceProvider _serviceProvider;
    private TcpListener? _tcpListener;
    private readonly ConcurrentDictionary<string, TcpClientInfo> _connectedClients = new();

    public TcpListenerService(
        ILogger<TcpListenerService> logger,
        IOptions<ServerConfig> config,
        IServiceProvider serviceProvider)
    {
        _logger = logger;
        _config = config.Value;
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Iniciando servidor TCP en puerto {Port}", _config.Ports.TCP);

        try
        {
            _tcpListener = new TcpListener(IPAddress.Any, _config.Ports.TCP);
            _tcpListener.Start();
            _logger.LogInformation("Servidor TCP escuchando en puerto {Port}", _config.Ports.TCP);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var tcpClient = await _tcpListener.AcceptTcpClientAsync(stoppingToken);
                    var clientId = Guid.NewGuid().ToString();
                    var clientInfo = new TcpClientInfo
                    {
                        Client = tcpClient,
                        ClientId = clientId,
                        RemoteEndPoint = tcpClient.Client.RemoteEndPoint?.ToString() ?? "Unknown"
                    };

                    _connectedClients[clientId] = clientInfo;
                    _logger.LogInformation("Cliente TCP conectado: {RemoteEndPoint}", clientInfo.RemoteEndPoint);

                    _ = HandleClientAsync(clientInfo, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error aceptando conexión TCP");
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fatal en servidor TCP");
            throw;
        }
        finally
        {
            _tcpListener?.Stop();
            foreach (var client in _connectedClients.Values)
            {
                client.Client.Close();
            }
        }
    }

    private async Task HandleClientAsync(TcpClientInfo clientInfo, CancellationToken cancellationToken)
    {
        var buffer = new byte[4096];
        var dataBuffer = new List<byte>();

        try
        {
            using var stream = clientInfo.Client.GetStream();
            stream.ReadTimeout = 60000; // 60 segundos timeout

            while (!cancellationToken.IsCancellationRequested && clientInfo.Client.Connected)
            {
                try
                {
                    var bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length, cancellationToken);

                    if (bytesRead == 0)
                    {
                        _logger.LogInformation("Cliente TCP desconectado: {RemoteEndPoint}", clientInfo.RemoteEndPoint);
                        break;
                    }

                    // Agregar datos al buffer
                    dataBuffer.AddRange(buffer.Take(bytesRead));

                    // Procesar datos completos
                    var processedLength = await ProcessTcpDataAsync(
                        dataBuffer.ToArray(),
                        stream,
                        clientInfo,
                        cancellationToken);

                    if (processedLength > 0)
                    {
                        dataBuffer.RemoveRange(0, processedLength);
                    }
                }
                catch (IOException ex) when (ex.InnerException is SocketException)
                {
                    _logger.LogInformation("Cliente TCP desconectado por timeout: {RemoteEndPoint}", clientInfo.RemoteEndPoint);
                    break;
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error manejando cliente TCP {RemoteEndPoint}", clientInfo.RemoteEndPoint);
        }
        finally
        {
            _connectedClients.TryRemove(clientInfo.ClientId, out _);
            clientInfo.Client.Close();
            _logger.LogInformation("Cliente TCP removido: {RemoteEndPoint}", clientInfo.RemoteEndPoint);
        }
    }

    private async Task<int> ProcessTcpDataAsync(
        byte[] data,
        NetworkStream stream,
        TcpClientInfo clientInfo,
        CancellationToken cancellationToken)
    {
        if (data.Length == 0) return 0;

        try
        {
            using var scope = _serviceProvider.CreateScope();
            var detectorService = scope.ServiceProvider.GetRequiredService<IDetectorService>();
            var parserService = scope.ServiceProvider.GetRequiredService<IParserService>();
            var mongoService = scope.ServiceProvider.GetRequiredService<IMongoDbService>();
            var hubService = scope.ServiceProvider.GetRequiredService<ILocationHubService>();

            // Detectar el tipo de dispositivo
            var detected = detectorService.Detect(data, "TCP");

            if (detected == null)
            {
                _logger.LogDebug("Dispositivo TCP no detectado desde {RemoteEndPoint}. Trama parcial, esperando más datos...",
                    clientInfo.RemoteEndPoint);
                return 0; // No remover datos, puede ser trama incompleta
            }

            // Actualizar información del cliente si detectamos el dispositivo
            if (!string.IsNullOrEmpty(detected.DeviceId))
            {
                clientInfo.DeviceType = detected.DeviceType;
                clientInfo.DeviceId = detected.DeviceId;
            }

            _logger.LogDebug("Dispositivo TCP detectado: {DeviceType} desde {RemoteEndPoint}",
                detected.DeviceType, clientInfo.RemoteEndPoint);

            // Parsear los datos usando IP:Puerto del cliente
            var remoteIp = clientInfo.Client.Client.RemoteEndPoint is IPEndPoint ep ? ep.Address.ToString() : "0.0.0.0";
            var remotePort = clientInfo.Client.Client.RemoteEndPoint is IPEndPoint ep2 ? ep2.Port : 0;

            var result = parserService.Parse(data, remoteIp, remotePort, detected.DeviceType);

            if (result == null || !result.Success)
            {
                _logger.LogWarning("No se pudieron parsear reportes para {DeviceType}: {Error}",
                    detected.DeviceType, result?.Error ?? "Unknown error");
                return data.Length; // Descartar datos mal formados
            }

            // Obtener reportes
            var reports = new List<GpsReport>();
            if (result.Json != null)
            {
                reports.Add(result.Json);
            }
            if (result.MultipleReports?.Ubicaciones != null)
            {
                reports.AddRange(result.MultipleReports.Ubicaciones);
            }

            // Procesar cada reporte
            foreach (var report in reports)
            {
                await mongoService.InsertReportAsync(report);
                await hubService.BroadcastLocationAsync(report);

                _logger.LogInformation(
                    "TCP Ubicación guardada - GPS_ID: {GpsId}, Lat: {Lat}, Lon: {Lon}, Vel: {Vel}",
                    report.GPS_ID, report.GPS_Latitud, report.GPS_Longitud, report.GPS_Velocidad);
            }

            // Enviar respuesta/ACK si es necesario
            var response = result.Response ?? detected.AckData;
            if (response != null)
            {
                await stream.WriteAsync(response, 0, response.Length, cancellationToken);
                _logger.LogDebug("Respuesta TCP enviada a {RemoteEndPoint}, {Length} bytes",
                    clientInfo.RemoteEndPoint, response.Length);
            }

            return data.Length;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error procesando datos TCP desde {RemoteEndPoint}", clientInfo.RemoteEndPoint);
            return data.Length; // Descartar datos problemáticos
        }
    }

    public override void Dispose()
    {
        _tcpListener?.Stop();
        foreach (var client in _connectedClients.Values)
        {
            client.Client?.Dispose();
        }
        base.Dispose();
    }
}

/// <summary>
/// Información de un cliente TCP conectado
/// </summary>
public class TcpClientInfo
{
    public TcpClient Client { get; set; } = null!;
    public string ClientId { get; set; } = string.Empty;
    public string RemoteEndPoint { get; set; } = string.Empty;
    public string? DeviceType { get; set; }
    public string? DeviceId { get; set; }
    public DateTime ConnectedAt { get; set; } = DateTime.UtcNow;
    public byte[] Buffer { get; set; } = Array.Empty<byte>();
}
