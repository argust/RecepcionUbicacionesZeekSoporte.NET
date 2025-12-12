namespace RecepcionUbicaciones.Detectors.UDP;

using RecepcionUbicaciones.Models;

/// <summary>
/// Detector Teltonika UDP - equivalente a Detectores/UDP/TeltonikaDetector.js
/// </summary>
public class TeltonikaDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.TeltonikaUDP;

    public override bool Identify(byte[] trama)
    {
        var hexString = ToHexString(trama);
        return hexString.StartsWith("0003") || hexString.StartsWith("0005");
    }
}

/// <summary>
/// Detector Ruptela UDP - equivalente a Detectores/UDP/RuptelaDetector.js
/// El original solo detecta si la trama contiene literalmente "Ruptela"
/// </summary>
public class RuptelaDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.RuptelaUDP;

    public override bool Identify(byte[] trama)
    {
        try
        {
            // El original verifica: tramaString.includes("Ruptela")
            var asciiString = ToAsciiString(trama);
            return asciiString.Contains("Ruptela");
        }
        catch { return false; }
    }
}

/// <summary>
/// Detector Xirgo UDP - equivalente a Detectores/UDP/XirgoDetector.js
/// </summary>
public class XirgoDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.Xirgo;

    public override bool Identify(byte[] trama)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            return asciiString.StartsWith("$$") && asciiString.Contains(",");
        }
        catch { return false; }
    }
}

/// <summary>
/// Detector Xirgo 2100 Series UDP - equivalente a Detectores/UDP/Xirgo2100SeriesDetector.js
/// </summary>
public class Xirgo2100SeriesDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.Xirgo2100;

    public override bool Identify(byte[] trama)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            return asciiString.StartsWith("$$") && asciiString.Contains("2100");
        }
        catch { return false; }
    }
}

/// <summary>
/// Detector TopFly UDP - equivalente a Detectores/UDP/TopFlyDetector.js
/// </summary>
public class TopFlyDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.TopFly;

    public override bool Identify(byte[] trama)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            return asciiString.StartsWith("(") && asciiString.Contains("BR00");
        }
        catch { return false; }
    }
}

/// <summary>
/// Detector TT8850 UDP - equivalente a Detectores/UDP/TT8850Detector.js
/// </summary>
public class TT8850Detector : BaseDetector
{
    public override string DeviceType => DeviceTypes.TT8850;

    public override bool Identify(byte[] trama)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            return asciiString.Contains("TT8850") || asciiString.StartsWith("$");
        }
        catch { return false; }
    }
}
