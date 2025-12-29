using Apache.NMS;
using Apache.NMS.ActiveMQ;
using Microsoft.Extensions.Options;
using MongoDB.Driver.Core.Connections;
using RecepcionUbicaciones.Configuration;
using RecepcionUbicaciones.Hubs;
using RecepcionUbicaciones.Models;
using RecepcionUbicaciones.Services.Interfaces;

namespace RecepcionUbicaciones.Services;

/// <summary>
/// Servicio de escucha ActiveMQ para recepción de ubicaciones GPS
/// Reemplaza al UdpListenerService
/// </summary>
public class QueueListenerService : BackgroundService
{
    private readonly ILogger<QueueListenerService> _logger;
    private readonly ServerConfig _config;
    private readonly IServiceProvider _serviceProvider;

    private Apache.NMS.IConnection? _connection;
    private Apache.NMS.ISession? _session;
    private IMessageConsumer? _consumer;

    public QueueListenerService(
        ILogger<QueueListenerService> logger,
        IOptions<ServerConfig> config,
        IServiceProvider serviceProvider)
    {
        _logger = logger;
        _config = config.Value;
        _serviceProvider = serviceProvider;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Iniciando listener ActiveMQ...");

        try
        {
            var factory = new ConnectionFactory(_config.ActiveMQ.BrokerUri);

            _connection = factory.CreateConnection(
                _config.ActiveMQ.Username,
                _config.ActiveMQ.Password);

            _connection.Start();

            _session = _connection.CreateSession(AcknowledgementMode.ClientAcknowledge);

            var destination = _session.GetQueue(_config.ActiveMQ.QueueName);
            _consumer = _session.CreateConsumer(destination);

            _consumer.Listener += message =>
            {
                try
                {
                    ProcessMessage(message, stoppingToken).GetAwaiter().GetResult();
                    message.Acknowledge();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error procesando mensaje de ActiveMQ");
                }
            };

            _logger.LogInformation("Escuchando queue ActiveMQ: {Queue}", _config.ActiveMQ.QueueName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error iniciando ActiveMQ Listener");
            throw;
        }

        return Task.CompletedTask;
    }

    private async Task ProcessMessage(IMessage message, CancellationToken cancellationToken)
    {
        try
        {
            if (message is not IBytesMessage bytesMessage)
            {
                _logger.LogWarning("Mensaje recibido no es binario");
                return;
            }

            var data = new byte[bytesMessage.BodyLength];
            bytesMessage.ReadBytes(data);

            // Metadata opcional
            string remoteIp = "67.21.115.247";
            int remotePort;
            var dataString = BitConverter.ToString(data);

            if (dataString.Contains("TCP") || dataString.Contains("RMUId"))
            {
                remotePort = 2019;
            }
            else if(dataString.Contains("UDP"))
            {
                remotePort = 2018;
            }
            else
            {
                if(dataString.StartsWith("8305"))
                {
                    remotePort = 2018;
                }
                else
                {
                    remotePort = 2018;
                }
            }

            using var scope = _serviceProvider.CreateScope();
            var detectorService = scope.ServiceProvider.GetRequiredService<IDetectorService>();
            var parserService = scope.ServiceProvider.GetRequiredService<IParserService>();
            var mongoService = scope.ServiceProvider.GetRequiredService<IMongoDbService>();
            var hubService = scope.ServiceProvider.GetRequiredService<ILocationHubService>();

            // Detectar dispositivo
            var detected = detectorService.Detect(data, "ACTIVEMQ");

            if (detected == null)
            {
                _logger.LogWarning("Dispositivo no detectado. Trama: {Trama}",
                   dataString);
                return;
            }

            var result = parserService.Parse(
                data,
                remoteIp,
                remotePort,
                detected.DeviceType);

            if (result == null || !result.Success)
            {
                _logger.LogWarning("Error parseando trama para {DeviceType}: {Error}",
                    detected.DeviceType,
                    result?.Error ?? "Unknown");
                return;
            }

            var reports = new List<GpsReport>();

            if (result.Json != null)
                reports.Add(result.Json);

            if (result.MultipleReports?.Ubicaciones != null)
                reports.AddRange(result.MultipleReports.Ubicaciones);

            foreach (var report in reports)
            {
                await mongoService.InsertReportAsync(report);
                await hubService.BroadcastLocationAsync(report);

                _logger.LogInformation(
                    "Ubicación guardada - GPS_ID: {GpsId}, Lat: {Lat}, Lon: {Lon}",
                    report.GPS_ID,
                    report.GPS_Latitud,
                    report.GPS_Longitud);
            }

            // ACK lógico (si quieres responder por otro queue)
            if (result.Response != null || detected.AckData != null)
            {
                await SendAckAsync(result.Response ?? detected.AckData!);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error procesando mensaje ActiveMQ");
            throw;
        }
    }

    private Task SendAckAsync(byte[] ackData)
    {
        // OPCIONAL:
        // enviar ACK a otra queue si tu arquitectura lo requiere
        _logger.LogDebug("ACK lógico generado ({Length} bytes)", ackData.Length);
        return Task.CompletedTask;
    }

    public override void Dispose()
    {
        _consumer?.Close();
        _session?.Close();
        _connection?.Close();
        base.Dispose();
    }
}

