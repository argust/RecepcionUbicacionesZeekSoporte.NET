namespace RecepcionUbicaciones.Detectors.UDP;

using RecepcionUbicaciones.Models;

/// <summary>
/// Detector SA200 UDP - equivalente a Detectores/UDP/SA200Detector.js
/// </summary>
public class SA200Detector : BaseDetector
{
    public override string DeviceType => DeviceTypes.SA200;

    public override bool Identify(byte[] trama)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            return asciiString.StartsWith("SA200");
        }
        catch { return false; }
    }
}

/// <summary>
/// Detector ST300 UDP - equivalente a Detectores/UDP/ST300Detector.js
/// </summary>
public class ST300Detector : BaseDetector
{
    public override string DeviceType => DeviceTypes.ST300;

    public override bool Identify(byte[] trama)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            return asciiString.StartsWith("ST300");
        }
        catch { return false; }
    }
}

/// <summary>
/// Detector ST330 UDP - equivalente a Detectores/UDP/ST330Detector.js
/// </summary>
public class ST330Detector : BaseDetector
{
    public override string DeviceType => DeviceTypes.ST330;

    public override bool Identify(byte[] trama)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            return asciiString.StartsWith("ST330");
        }
        catch { return false; }
    }
}

/// <summary>
/// Detector ST500 UDP - equivalente a Detectores/UDP/ST500Detector.js
/// </summary>
public class ST500Detector : BaseDetector
{
    public override string DeviceType => DeviceTypes.ST500;

    public override bool Identify(byte[] trama)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            return asciiString.StartsWith("ST500");
        }
        catch { return false; }
    }
}

/// <summary>
/// Detector ST600 UDP - equivalente a Detectores/UDP/ST600Detector.js
/// </summary>
public class ST600Detector : BaseDetector
{
    public override string DeviceType => DeviceTypes.ST600;

    public override bool Identify(byte[] trama)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            return asciiString.StartsWith("ST600");
        }
        catch { return false; }
    }
}

/// <summary>
/// Detector ST910 UDP - equivalente a Detectores/UDP/ST910Detector.js
/// </summary>
public class ST910Detector : BaseDetector
{
    public override string DeviceType => DeviceTypes.ST910;

    public override bool Identify(byte[] trama)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            return asciiString.StartsWith("ST910");
        }
        catch { return false; }
    }
}

/// <summary>
/// Detector ST940 UDP - equivalente a Detectores/UDP/ST940Detector.js
/// </summary>
public class ST940Detector : BaseDetector
{
    public override string DeviceType => DeviceTypes.ST940;

    public override bool Identify(byte[] trama)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            return asciiString.StartsWith("ST940");
        }
        catch { return false; }
    }
}

/// <summary>
/// Detector ST300CAN UDP - equivalente a Detectores/UDP/ST300CANDetector.js
/// </summary>
public class ST300CANDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.ST300CAN;

    public override bool Identify(byte[] trama)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            return asciiString.StartsWith("ST300") && asciiString.Contains("CAN");
        }
        catch { return false; }
    }
}

/// <summary>
/// Detector STUniversal UDP - equivalente a Detectores/UDP/STUniversalDetector.js
/// </summary>
public class STUniversalDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.STUniversalUDP;

    public override bool Identify(byte[] trama)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            return asciiString.StartsWith("ST3") ||
                   asciiString.StartsWith("ST4") ||
                   asciiString.StartsWith("ST5") ||
                   asciiString.StartsWith("ST6") ||
                   asciiString.StartsWith("ST9") ||
                   asciiString.StartsWith("SA2");
        }
        catch { return false; }
    }
}
