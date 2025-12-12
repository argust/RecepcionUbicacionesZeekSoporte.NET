namespace RecepcionUbicaciones.Detectors.API;

using RecepcionUbicaciones.Models;

/// <summary>
/// Detector GlobalStar API - equivalente a Detectores/API/GlobalStarDetector.js
/// </summary>
public class GlobalStarDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.GlobalStar;

    public override bool Identify(byte[] trama)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            // GlobalStar envía datos en formato XML o JSON
            return asciiString.Contains("GlobalStar") || 
                   asciiString.Contains("<stuMessages>") ||
                   asciiString.Contains("esn");
        }
        catch { return false; }
    }
}
