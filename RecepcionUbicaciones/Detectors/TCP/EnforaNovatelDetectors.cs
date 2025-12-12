namespace RecepcionUbicaciones.Detectors.TCP;

using RecepcionUbicaciones.Models;

/// <summary>
/// Detector Enfora TCP - equivalente a Detectores/TCP/EnforaTCPDetector.js
/// </summary>
public class EnforaTCPDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.EnforaTCP;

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
/// Detector Novatel TCP - equivalente a Detectores/TCP/NovatelTCPDetector.js
/// </summary>
public class NovatelTCPDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.NovatelTCP;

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
