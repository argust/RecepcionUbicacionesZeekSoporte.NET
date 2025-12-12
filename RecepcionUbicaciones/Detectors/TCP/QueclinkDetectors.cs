namespace RecepcionUbicaciones.Detectors.TCP;

using RecepcionUbicaciones.Models;

/// <summary>
/// Detector GV300 TCP - equivalente a Detectores/TCP/GV300TCPDetector.js
/// </summary>
public class GV300TCPDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.GV300TCP;

    public override bool Identify(byte[] trama)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            return (asciiString.Contains("+RESP:") || asciiString.Contains("+BUFF:")) && 
                   asciiString.Contains("GV300");
        }
        catch { return false; }
    }
}

/// <summary>
/// Detector GV500 TCP - equivalente a Detectores/TCP/GV500TCPDetector.js
/// </summary>
public class GV500TCPDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.GV500TCP;

    public override bool Identify(byte[] trama)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            return (asciiString.Contains("+RESP:") || asciiString.Contains("+BUFF:")) && 
                   asciiString.Contains("GV500");
        }
        catch { return false; }
    }
}

/// <summary>
/// Detector GV55 TCP - equivalente a Detectores/TCP/GV55Detector.js
/// </summary>
public class GV55Detector : BaseDetector
{
    public override string DeviceType => DeviceTypes.GV55TCP;

    public override bool Identify(byte[] trama)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            return (asciiString.Contains("+RESP:") || asciiString.Contains("+BUFF:")) && 
                   (asciiString.Contains("GV55") || asciiString.Contains("GV65"));
        }
        catch { return false; }
    }
}
