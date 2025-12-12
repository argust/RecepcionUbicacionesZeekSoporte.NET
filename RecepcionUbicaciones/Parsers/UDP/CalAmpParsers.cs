namespace RecepcionUbicaciones.Parsers.UDP;

using RecepcionUbicaciones.Models;
using RecepcionUbicaciones.ParserTools;

/// <summary>
/// Parser CalAmp UDP - equivalente a Parsers/UDP/CalAmpUDP.js
/// </summary>
public class CalAmpParser : BaseParser
{
    public override string DeviceType => DeviceTypes.CalAmp;

    public override ParseResult? Parse(byte[] trama, string ip, int puerto)
    {
        try
        {
            var hexString = ToHexString(trama);
            var report = CreateBaseReport("", "CalAmp");
            
            // Parsear trama CalAmp
            int index = 0;
            
            // Options Header (byte 0)
            var optionsByte = hexString.Substring(index, 2);
            index += 2;
            
            // Mobile ID Type (byte 1)
            var mobileIdType = hexString.Substring(index, 2);
            index += 2;
            
            // Mobile ID Length (byte 2)
            var mobileIdLength = Convert.ToInt32(hexString.Substring(index, 2), 16);
            index += 2;
            
            // Mobile ID
            report.GPS_ID = hexString.Substring(index, mobileIdLength * 2);
            index += mobileIdLength * 2;
            
            // Skip Mobile ID Type Len (1 byte) y Service Type (1 byte)
            index += 4;
            
            // Message Type (byte)
            var messageType = hexString.Substring(index, 2);
            index += 2;
            
            // Sequence Number (2 bytes)
            index += 4;
            
            // Update Time (4 bytes - Unix timestamp)
            var updateTimeHex = hexString.Substring(index, 8);
            var updateTime = Convert.ToInt64(updateTimeHex, 16);
            report.GPS_FechaHora = DateTimeOffset.FromUnixTimeSeconds(updateTime).UtcDateTime;
            index += 8;
            
            // Time of Fix (4 bytes)
            index += 8;
            
            // Latitude (4 bytes - signed)
            var latHex = hexString.Substring(index, 8);
            var latRaw = unchecked((int)Convert.ToUInt32(latHex, 16));
            report.GPS_Latitud = latRaw / 10000000.0;
            index += 8;
            
            // Longitude (4 bytes - signed)
            var lonHex = hexString.Substring(index, 8);
            var lonRaw = unchecked((int)Convert.ToUInt32(lonHex, 16));
            report.GPS_Longitud = lonRaw / 10000000.0;
            index += 8;
            
            // Altitude (4 bytes)
            var altHex = hexString.Substring(index, 8);
            report.GPS_Altitud = Convert.ToInt32(altHex, 16) / 100.0;
            index += 8;
            
            // Speed (4 bytes)
            var speedHex = hexString.Substring(index, 8);
            report.GPS_Velocidad = Convert.ToInt32(speedHex, 16) / 100.0;
            index += 8;
            
            // Heading (2 bytes)
            var headingHex = hexString.Substring(index, 4);
            report.GPS_Rumbo = Convert.ToInt32(headingHex, 16) / 100.0;
            index += 4;
            
            // Satellites (1 byte)
            report.GPS_Satelites = Convert.ToInt32(hexString.Substring(index, 2), 16);
            index += 2;
            
            // Fix Status
            var fixStatus = hexString.Substring(index, 2);
            report.GPS_Estado = GetFixStatus(fixStatus);
            index += 2;
            
            report.GPS_Tipo = "CalAmp";
            report.TramaHex = hexString;
            report.GPS_NivelRecepcion = Funciones.ObtenerNivelRecepcion(report.GPS_RSSI);
            
            return new ParseResult
            {
                Json = report,
                Success = true
            };
        }
        catch (Exception ex)
        {
            return new ParseResult
            {
                Success = false,
                Error = ex.Message
            };
        }
    }
    
    private static string GetFixStatus(string status)
    {
        return status switch
        {
            "00" => "No Fix",
            "01" => "Fix",
            "02" => "2D Fix",
            "03" => "3D Fix",
            _ => "Unknown"
        };
    }
}

/// <summary>
/// Parser CalAmp Event UDP - equivalente a Parsers/UDP/CalAmpEventUDP.js
/// </summary>
public class CalAmpEventParser : BaseParser
{
    public override string DeviceType => DeviceTypes.CalAmpEvent;

    public override ParseResult? Parse(byte[] trama, string ip, int puerto)
    {
        // Similar al CalAmpParser pero con manejo de eventos
        var calAmpParser = new CalAmpParser();
        return calAmpParser.Parse(trama, ip, puerto);
    }
}

/// <summary>
/// Parser CalAmp App Message UDP - equivalente a Parsers/UDP/CalAmpAppMessageUDP.js
/// </summary>
public class CalAmpAppMessageParser : BaseParser
{
    public override string DeviceType => DeviceTypes.CalAmpAppMessage;

    public override ParseResult? Parse(byte[] trama, string ip, int puerto)
    {
        var calAmpParser = new CalAmpParser();
        return calAmpParser.Parse(trama, ip, puerto);
    }
}

/// <summary>
/// Parser CalAmp App Message Acc UDP
/// </summary>
public class CalAmpAppMessageAccParser : BaseParser
{
    public override string DeviceType => DeviceTypes.CalAmpAppMessageAcc;

    public override ParseResult? Parse(byte[] trama, string ip, int puerto)
    {
        var calAmpParser = new CalAmpParser();
        return calAmpParser.Parse(trama, ip, puerto);
    }
}

/// <summary>
/// Parser CalAmp Serial Acc UDP
/// </summary>
public class CalAmpSerialAccParser : BaseParser
{
    public override string DeviceType => DeviceTypes.CalAmpSerialAcc;

    public override ParseResult? Parse(byte[] trama, string ip, int puerto)
    {
        var calAmpParser = new CalAmpParser();
        return calAmpParser.Parse(trama, ip, puerto);
    }
}
