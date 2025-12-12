using RecepcionUbicaciones.Models;

namespace RecepcionUbicaciones.Services.Interfaces;

/// <summary>
/// Servicio de detección de dispositivos GPS
/// </summary>
public interface IDetectorService
{
    /// <summary>
    /// Detecta el tipo de dispositivo basado en la trama recibida
    /// </summary>
    DetectedDevice? Detect(byte[] trama, string protocol);
}

/// <summary>
/// Servicio de parsing de tramas GPS
/// </summary>
public interface IParserService
{
    /// <summary>
    /// Parsea una trama GPS y devuelve el reporte
    /// </summary>
    ParseResult? Parse(byte[] trama, string ip, int puerto, string deviceType);
}

/// <summary>
/// Servicio de MongoDB
/// </summary>
public interface IMongoDbService
{
    /// <summary>
    /// Inserta un reporte GPS
    /// </summary>
    Task InsertReportAsync(GpsReport report);

    /// <summary>
    /// Inserta múltiples reportes GPS
    /// </summary>
    Task InsertReportsAsync(IEnumerable<GpsReport> reports);
}
