using System.Text;

namespace RecepcionUbicaciones.Tests;

/// <summary>
/// Utilidades comunes para los tests
/// </summary>
public static class TestHelpers
{
    /// <summary>
    /// Convierte un string hexadecimal a un array de bytes
    /// </summary>
    public static byte[] HexStringToByteArray(string hex)
    {
        if (string.IsNullOrEmpty(hex))
            return Array.Empty<byte>();

        hex = hex.Replace(" ", "").Replace("-", "");
        int length = hex.Length;
        byte[] bytes = new byte[length / 2];
        for (int i = 0; i < length; i += 2)
        {
            bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
        }
        return bytes;
    }

    /// <summary>
    /// Convierte un array de bytes a string hexadecimal
    /// </summary>
    public static string ByteArrayToHexString(byte[] bytes)
    {
        return BitConverter.ToString(bytes).Replace("-", "").ToLower();
    }

    /// <summary>
    /// Convierte un string ASCII a bytes
    /// </summary>
    public static byte[] AsciiToBytes(string text)
    {
        return Encoding.ASCII.GetBytes(text);
    }

    /// <summary>
    /// Genera una trama ST300STT válida con parámetros personalizados
    /// </summary>
    public static string GenerateST300STT(
        string deviceId = "205550008",
        double lat = 19.432608,
        double lon = -99.133209,
        double speed = 45.5,
        double course = 180.0)
    {
        var date = DateTime.UtcNow.ToString("yyyyMMdd");
        var time = DateTime.UtcNow.ToString("HH:mm:ss");
        return $"ST300STT;{deviceId};02;350;{date};{time};0ABCD;{lat};{lon};{speed};{course};8;1;125000;12.5;00000000;1;1;0;4.2;1";
    }

    /// <summary>
    /// Genera una trama SA200STT válida con parámetros personalizados
    /// </summary>
    public static string GenerateSA200STT(
        string deviceId = "860123456789012",
        double lat = 19.432608,
        double lon = -99.133209,
        double speed = 50.5)
    {
        var date = DateTime.UtcNow.ToString("yyyyMMdd");
        var time = DateTime.UtcNow.ToString("HH:mm:ss");
        var latStr = lat >= 0 ? $"+{lat:F6}" : $"{lat:F6}";
        var lonStr = lon >= 0 ? $"+{lon:F6}" : $"{lon:F6}";
        return $"SA200STT;{deviceId};000;{date};{time};00001;{latStr};{lonStr};{speed:F1};180.0;9;1;0;12.5;00";
    }
}
