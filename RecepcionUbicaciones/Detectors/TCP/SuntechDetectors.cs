namespace RecepcionUbicaciones.Detectors.TCP;

using RecepcionUbicaciones.Models;

/// <summary>
/// Detector SA200 TCP - equivalente a Detectores/TCP/SA200TCPDetector.js
/// </summary>
public class SA200TCPDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.SA200TCP;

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
/// Detector ST300 TCP - equivalente a Detectores/TCP/ST300TCPDetector.js
/// </summary>
public class ST300TCPDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.ST300TCP;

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
/// Detector ST500 TCP - equivalente a Detectores/TCP/ST500TCPDetector.js
/// </summary>
public class ST500TCPDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.ST500TCP;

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
/// Detector ST600 TCP - equivalente a Detectores/TCP/ST600TCPDetector.js
/// </summary>
public class ST600TCPDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.ST600TCP;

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
/// Detector ST940 TCP - equivalente a Detectores/TCP/ST940TCPDetector.js
/// </summary>
public class ST940TCPDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.ST940TCP;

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
/// Detector STUniversal TCP - equivalente a Detectores/TCP/STUniversalDetector.js
/// </summary>
public class STUniversalDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.STUniversal;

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
