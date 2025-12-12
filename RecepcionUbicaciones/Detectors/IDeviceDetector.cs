using RecepcionUbicaciones.Models;

namespace RecepcionUbicaciones.Detectors;

/// <summary>
/// Interfaz base para detectores de dispositivos GPS
/// </summary>
public interface IDeviceDetector
{
    /// <summary>
    /// Tipo de dispositivo que detecta
    /// </summary>
    string DeviceType { get; }

    /// <summary>
    /// Identifica si la trama pertenece a este tipo de dispositivo
    /// </summary>
    bool Identify(byte[] trama);
}

/// <summary>
/// Clase base abstracta para detectores
/// </summary>
public abstract class BaseDetector : IDeviceDetector
{
    public abstract string DeviceType { get; }
    public abstract bool Identify(byte[] trama);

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
}
