namespace RecepcionUbicaciones.Detectors.UDP;

using RecepcionUbicaciones.Models;

/// <summary>
/// Detector Enfora UDP - equivalente a Detectores/UDP/EnforaDetector.js
/// </summary>
public class EnforaDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.Enfora;

    public override bool Identify(byte[] trama)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            return asciiString.StartsWith("$GPRMC") || asciiString.Contains("$GPRMC");
        }
        catch { return false; }
    }
}

/// <summary>
/// Detector NewEnfora UDP - equivalente a Detectores/UDP/NewEnforaDetector.js
/// </summary>
public class NewEnforaDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.NewEnfora;

    public override bool Identify(byte[] trama)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            return asciiString.Contains("$GPRMC") && asciiString.Contains("*");
        }
        catch { return false; }
    }
}

/// <summary>
/// Detector Novatel UDP - equivalente a Detectores/UDP/NovatelDetector.js
/// </summary>
public class NovatelDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.Novatel;

    public override bool Identify(byte[] trama)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            return asciiString.Contains("$GPRMC") && asciiString.Contains(",A,");
        }
        catch { return false; }
    }
}

/// <summary>
/// Detector NovatelMT1200 UDP - equivalente a Detectores/UDP/NovatelMT1200Detector.js
/// </summary>
public class NovatelMT1200Detector : BaseDetector
{
    public override string DeviceType => DeviceTypes.NovatelMT1200;

    public override bool Identify(byte[] trama)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            return asciiString.Contains("MT1200") || asciiString.Contains("$GPRMC");
        }
        catch { return false; }
    }
}
