using RecepcionUbicaciones.Models;

namespace RecepcionUbicaciones.Parsers;

/// <summary>
/// Interfaz base para parsers de dispositivos GPS
/// </summary>
public interface IDeviceParser
{
    /// <summary>
    /// Tipo de dispositivo que parsea
    /// </summary>
    string DeviceType { get; }

    /// <summary>
    /// Parsea una trama y devuelve el resultado
    /// </summary>
    ParseResult? Parse(byte[] trama, string ip, int puerto);
}

/// <summary>
/// Clase base abstracta para parsers
/// </summary>
public abstract class BaseParser : IDeviceParser
{
    public abstract string DeviceType { get; }
    public abstract ParseResult? Parse(byte[] trama, string ip, int puerto);

    /// <summary>
    /// Convierte bytes a string hexadecimal
    /// </summary>
    protected static string ToHexString(byte[] bytes)
    {
        return BitConverter.ToString(bytes).Replace("-", "").ToUpper();
    }

    /// <summary>
    /// Convierte bytes a string ASCII
    /// </summary>
    protected static string ToAsciiString(byte[] bytes)
    {
        return System.Text.Encoding.ASCII.GetString(bytes);
    }

    /// <summary>
    /// Crea un reporte GPS básico
    /// </summary>
    protected GpsReport CreateBaseReport(string gpsId, string gpsType)
    {
        return new GpsReport
        {
            GPS_ID = gpsId,
            GPS_Tipo = gpsType,
            FechaHoraRecepcion = DateTime.UtcNow
        };
    }
}
