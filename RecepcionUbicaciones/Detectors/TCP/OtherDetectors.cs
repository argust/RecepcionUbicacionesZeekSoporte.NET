namespace RecepcionUbicaciones.Detectors.TCP;

using RecepcionUbicaciones.Models;

/// <summary>
/// Detector Teltonika TCP - equivalente a Detectores/TCP/TeltonikaDetector.js
/// </summary>
public class TeltonikaDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.Teltonika;

    public override bool Identify(byte[] trama)
    {
        var hexString = ToHexString(trama);
        
        // Detecta tramas Teltonika TCP (comienzan con 00000000 seguido de longitud)
        if (hexString.Length >= 8 && hexString.StartsWith("00000000"))
            return true;
        
        // Detecta handshake IMEI (comienza con 000F - longitud del IMEI)
        if (hexString.Length >= 4 && hexString.StartsWith("000F"))
            return true;

        return false;
    }
}

/// <summary>
/// Detector Teltonika Legacy TCP - equivalente a Detectores/TCP/TeltonikaLegacyDetector.js
/// </summary>
public class TeltonikaLegacyDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.TeltonikaLegacy;

    public override bool Identify(byte[] trama)
    {
        var hexString = ToHexString(trama);
        return hexString.Length >= 8 && hexString.StartsWith("FF");
    }
}

/// <summary>
/// Detector Ruptela TCP - equivalente a Detectores/TCP/RuptelaDetector.js
/// El original verifica: tramaString.includes("Ruptela")
/// </summary>
public class RuptelaDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.Ruptela;

    public override bool Identify(byte[] trama)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            return asciiString.Contains("Ruptela");
        }
        catch { return false; }
    }
}

/// <summary>
/// Detector Concox TCP - equivalente a Detectores/TCP/ConcoxDetector.js
/// El original verifica: tramaString.includes("Concox")
/// Pero también detectamos por el header típico 0x7878 o 0x7979
/// </summary>
public class ConcoxDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.Concox;

    public override bool Identify(byte[] trama)
    {
        try
        {
            // Primero verificar si contiene "Concox" como el original
            var asciiString = ToAsciiString(trama);
            if (asciiString.Contains("Concox"))
                return true;
            
            // También detectar por header binario típico de GT06
            var hexString = ToHexString(trama);
            return hexString.StartsWith("7878") || hexString.StartsWith("7979");
        }
        catch { return false; }
    }
}

/// <summary>
/// Detector Meitrack TCP - equivalente a Detectores/TCP/MeitrackDetector.js
/// </summary>
public class MeitrackDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.Meitrack;

    public override bool Identify(byte[] trama)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            return asciiString.StartsWith("$$");
        }
        catch { return false; }
    }
}

/// <summary>
/// Detector Cellotraductor TCP - equivalente a Detectores/TCP/CellotraductorDetector.js
/// </summary>
public class CellotraductorDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.CelloTraductor;

    public override bool Identify(byte[] trama)
    {
        var hexString = ToHexString(trama);
        return hexString.StartsWith("4D43") || hexString.StartsWith("4D47");
    }
}

/// <summary>
/// Detector Starlink TCP - equivalente a Detectores/TCP/StarlinkDetector.js
/// </summary>
public class StarlinkDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.Starlink;

    public override bool Identify(byte[] trama)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            return asciiString.Contains("Starlink") || asciiString.StartsWith("$SL");
        }
        catch { return false; }
    }
}

/// <summary>
/// Detector Huaten TCP - equivalente a Detectores/TCP/HuatenDetector.js
/// </summary>
public class HuatenDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.Huaten;

    public override bool Identify(byte[] trama)
    {
        var hexString = ToHexString(trama);
        return hexString.StartsWith("2929") || hexString.StartsWith("2424");
    }
}

/// <summary>
/// Detector Cantrack TCP - equivalente a Detectores/TCP/CantrackDetector.js
/// </summary>
public class CantrackDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.Cantrack;

    public override bool Identify(byte[] trama)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            return asciiString.StartsWith("#") && asciiString.Contains(",");
        }
        catch { return false; }
    }
}
