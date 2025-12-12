namespace RecepcionUbicaciones.Detectors.UDP;

using RecepcionUbicaciones.Models;

/// <summary>
/// Detector CalAmp UDP - equivalente a Detectores/UDP/CalAmpDetector.js
/// </summary>
public class CalAmpDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.CalAmp;

    public override bool Identify(byte[] trama)
    {
        var hexString = ToHexString(trama);
        return hexString.StartsWith("8305") && 
               hexString.Length > 22 && 
               hexString.Substring(20, 2) == "0A";
    }
}

/// <summary>
/// Detector CalAmp Event UDP - equivalente a Detectores/UDP/CalAmpEventDetector.js
/// </summary>
public class CalAmpEventDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.CalAmpEvent;

    public override bool Identify(byte[] trama)
    {
        var hexString = ToHexString(trama);
        return hexString.StartsWith("8305") && 
               hexString.Length > 22 && 
               hexString.Substring(20, 2) == "02";
    }
}

/// <summary>
/// Detector CalAmp App Message UDP - equivalente a Detectores/UDP/CalAmpAppMessageDetector.js
/// </summary>
public class CalAmpAppMessageDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.CalAmpAppMessage;

    public override bool Identify(byte[] trama)
    {
        var hexString = ToHexString(trama);
        return hexString.StartsWith("8301") || hexString.StartsWith("8302");
    }
}

/// <summary>
/// Detector CalAmp App Message Acc UDP - equivalente a Detectores/UDP/CalAmpAppMessageAccDetector.js
/// </summary>
public class CalAmpAppMessageAccDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.CalAmpAppMessageAcc;

    public override bool Identify(byte[] trama)
    {
        var hexString = ToHexString(trama);
        return hexString.StartsWith("8303") || hexString.StartsWith("8304");
    }
}

/// <summary>
/// Detector CalAmp Serial Acc UDP - equivalente a Detectores/UDP/CalAmpSerialAccDetector.js
/// </summary>
public class CalAmpSerialAccDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.CalAmpSerialAcc;

    public override bool Identify(byte[] trama)
    {
        var hexString = ToHexString(trama);
        return hexString.StartsWith("8306");
    }
}
