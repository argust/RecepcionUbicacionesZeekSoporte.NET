using Microsoft.Extensions.Options;
using MongoDB.Driver;
using RecepcionUbicaciones.Configuration;
using RecepcionUbicaciones.Models;
using RecepcionUbicaciones.Services.Interfaces;

namespace RecepcionUbicaciones.Services;

/// <summary>
/// Servicio de MongoDB - equivalente a Mongo.js
/// </summary>
public class MongoDbService : IMongoDbService
{
    private readonly IMongoCollection<GpsReport> _collection;
    private readonly ILogger<MongoDbService> _logger;

    public MongoDbService(IOptions<ServerConfig> config, ILogger<MongoDbService> logger)
    {
        _logger = logger;
        
        var mongoConfig = config.Value.MongoDB;
        var client = new MongoClient(mongoConfig.ConnectionString);
        var database = client.GetDatabase(mongoConfig.DatabaseName);
        _collection = database.GetCollection<GpsReport>(mongoConfig.CollectionName);
        
        _logger.LogInformation("MongoDB conectado a {Database}/{Collection}", 
            mongoConfig.DatabaseName, mongoConfig.CollectionName);
    }

    public async Task InsertReportAsync(GpsReport report)
    {
        try
        {
            report.FechaHoraRecepcion = DateTime.UtcNow;
            await _collection.InsertOneAsync(report);
            _logger.LogDebug("{GpsId} ({IP}:{Port}) [{Lat}, {Lon}]",
                report.GPS_ID, report.IP, report.Puerto, 
                report.GPS_Latitud, report.GPS_Longitud);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error insertando reporte para {GpsId}", report.GPS_ID);
            throw;
        }
    }

    public async Task InsertReportsAsync(IEnumerable<GpsReport> reports)
    {
        try
        {
            var reportsList = reports.ToList();
            foreach (var report in reportsList)
            {
                report.FechaHoraRecepcion = DateTime.UtcNow;
            }
            
            await _collection.InsertManyAsync(reportsList);
            _logger.LogDebug("Insertados {Count} reportes", reportsList.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error insertando múltiples reportes");
            throw;
        }
    }
}
