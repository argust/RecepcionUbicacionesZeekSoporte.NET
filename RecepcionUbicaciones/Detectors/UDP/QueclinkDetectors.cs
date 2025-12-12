namespace RecepcionUbicaciones.Detectors.UDP;

using RecepcionUbicaciones.Models;

/// <summary>
/// Detector GV300 UDP - equivalente a Detectores/UDP/GV300Detector.js
/// Formato: +RESP:GTFRI,GV300,version,...  o  +RESP:GTFRI,version,imei,GV300,...
/// Nota: El detector original busca en tramaSplit[3], pero las tramas modernas
/// pueden tener el modelo en diferentes posiciones. Soportamos ambos formatos.
/// </summary>
public class GV300Detector : BaseDetector
{
    public override string DeviceType => DeviceTypes.GV300;

    public override bool Identify(byte[] trama)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            
            // El original verifica: startsWith("+RESP") || startsWith("+BUFF") || startsWith("+ACK")
            if (!asciiString.StartsWith("+RESP") && !asciiString.StartsWith("+BUFF") && !asciiString.StartsWith("+ACK"))
                return false;
            
            var parts = asciiString.Split(',');
            
            // Buscar "GV300" en la posición 1 (formato moderno) o posición 3 (formato original)
            if (parts.Length > 1 && parts[1].Trim().ToUpper() == "GV300")
                return true;
            if (parts.Length > 3 && parts[3].Trim().ToUpper() == "GV300")
                return true;
                
            return false;
        }
        catch { return false; }
    }
}

/// <summary>
/// Detector GV500 UDP - equivalente a Detectores/UDP/GV500Detector.js
/// </summary>
public class GV500Detector : BaseDetector
{
    public override string DeviceType => DeviceTypes.GV500;

    public override bool Identify(byte[] trama)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            
            if (!asciiString.StartsWith("+RESP") && !asciiString.StartsWith("+BUFF") && !asciiString.StartsWith("+ACK"))
                return false;
            
            var parts = asciiString.Split(',');
            // Buscar en posición 1 (formato moderno) o posición 3 (formato original)
            if (parts.Length > 1 && parts[1].Trim().ToUpper() == "GV500")
                return true;
            if (parts.Length > 3 && parts[3].Trim().ToUpper() == "GV500")
                return true;
                
            return false;
        }
        catch { return false; }
    }
}

/// <summary>
/// Detector GV51MG UDP - equivalente a Detectores/UDP/GV51MGDetector.js
/// </summary>
public class GV51MGDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.GV51MG;

    public override bool Identify(byte[] trama)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            
            if (!asciiString.StartsWith("+RESP") && !asciiString.StartsWith("+BUFF") && !asciiString.StartsWith("+ACK"))
                return false;
            
            var parts = asciiString.Split(',');
            // Buscar en posición 1 (formato moderno) o posición 3 (formato original)
            if (parts.Length > 1 && parts[1].Trim().ToUpper() == "GV51MG")
                return true;
            if (parts.Length > 3 && parts[3].Trim().ToUpper() == "GV51MG")
                return true;
                
            return false;
        }
        catch { return false; }
    }
}

/// <summary>
/// Detector GL200 UDP - equivalente a Detectores/UDP/GL200Detector.js
/// </summary>
public class GL200Detector : BaseDetector
{
    public override string DeviceType => DeviceTypes.GL200;

    public override bool Identify(byte[] trama)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            
            if (!asciiString.StartsWith("+RESP") && !asciiString.StartsWith("+BUFF") && !asciiString.StartsWith("+ACK"))
                return false;
            
            var parts = asciiString.Split(',');
            // Buscar en posición 1 (formato moderno) o posición 3 (formato original)
            if (parts.Length > 1 && parts[1].Trim().ToUpper() == "GL200")
                return true;
            if (parts.Length > 3 && parts[3].Trim().ToUpper() == "GL200")
                return true;
                
            return false;
        }
        catch { return false; }
    }
}

/// <summary>
/// Detector GL300 UDP - equivalente a Detectores/UDP/GL300Detector.js
/// </summary>
public class GL300Detector : BaseDetector
{
    public override string DeviceType => DeviceTypes.GL300;

    public override bool Identify(byte[] trama)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            
            if (!asciiString.StartsWith("+RESP") && !asciiString.StartsWith("+BUFF") && !asciiString.StartsWith("+ACK"))
                return false;
            
            var parts = asciiString.Split(',');
            // Buscar en posición 1 (formato moderno) o posición 3 (formato original)
            // GL300 pero no GL300W
            if (parts.Length > 1 && parts[1].Trim().ToUpper() == "GL300")
                return true;
            if (parts.Length > 3 && parts[3].Trim().ToUpper() == "GL300")
                return true;
                
            return false;
        }
        catch { return false; }
    }
}

/// <summary>
/// Detector GL300W UDP - equivalente a Detectores/UDP/GL300WDetector.js
/// </summary>
public class GL300WDetector : BaseDetector
{
    public override string DeviceType => DeviceTypes.GL300W;

    public override bool Identify(byte[] trama)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            return (asciiString.Contains("+RESP:") || asciiString.Contains("+BUFF:")) && 
                   asciiString.Contains("GL300W");
        }
        catch { return false; }
    }
}
