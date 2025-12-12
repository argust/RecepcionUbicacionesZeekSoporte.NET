namespace RecepcionUbicaciones.Detectors.TCP;

using RecepcionUbicaciones.Models;

/// <summary>
/// Detector CalAmp Event TCP - equivalente a Detectores/TCP/CalAmpEventTCPDetector.js
/// </summary>
public class CalAmpEventTCPDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.CalAmpEventTCP;

    public override bool Identify(byte[] trama)
    {
        var hexString = ToHexString(trama);
        return hexString.StartsWith("8305") && 
               hexString.Length > 22 && 
               hexString.Substring(20, 2) == "02";
    }
}
