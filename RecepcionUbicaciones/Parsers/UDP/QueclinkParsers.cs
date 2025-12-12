namespace RecepcionUbicaciones.Parsers.UDP;

using RecepcionUbicaciones.Models;
using RecepcionUbicaciones.ParserTools;

/// <summary>
/// Parser base para dispositivos Queclink UDP
/// Equivalente a Parsers/UDP/GV300UDP.js, GL200UDP.js, etc.
/// </summary>
public class QueclinkUdpParser : BaseParser
{
    private readonly string _deviceType;

    public override string DeviceType => _deviceType;

    public QueclinkUdpParser(string deviceType)
    {
        _deviceType = deviceType;
    }

    public override ParseResult? Parse(byte[] trama, string ip, int puerto)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            var report = CreateBaseReport("", _deviceType);
            
            // Formato Queclink: +RESP:GTFRI,GV300,123456789012345,...
            var parts = asciiString.Split(',');
            
            if (parts.Length < 15)
            {
                return new ParseResult { Success = false, Error = "Trama incompleta" };
            }
            
            int index = 0;
            
            // Header (+RESP:GTFRI)
            var header = parts[index++];
            
            // Protocol Version / Device Type
            var deviceModel = parts[index++];
            report.GPS_Tipo = deviceModel;
            
            // Device ID (IMEI)
            report.GPS_ID = parts[index++];
            
            // Device Name (skip)
            index++;
            
            // Report ID (skip)
            index++;
            
            // Report Type (skip)
            index++;
            
            // Number of positions
            index++;
            
            // GPS Accuracy (skip)
            index++;
            
            // Speed
            if (double.TryParse(parts[index++], System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var speed))
            {
                report.GPS_Velocidad = speed;
            }
            
            // Azimuth (Heading)
            if (double.TryParse(parts[index++], System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var heading))
            {
                report.GPS_Rumbo = heading;
            }
            
            // Altitude
            if (double.TryParse(parts[index++], System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var alt))
            {
                report.GPS_Altitud = alt;
            }
            
            // Longitude
            if (double.TryParse(parts[index++], System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var lon))
            {
                report.GPS_Longitud = lon;
            }
            
            // Latitude
            if (double.TryParse(parts[index++], System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var lat))
            {
                report.GPS_Latitud = lat;
            }
            
            // GPS UTC Time (YYYYMMDDHHMMSS)
            var gpsTime = parts[index++];
            if (gpsTime.Length >= 14)
            {
                var year = int.Parse(gpsTime.Substring(0, 4));
                var month = int.Parse(gpsTime.Substring(4, 2));
                var day = int.Parse(gpsTime.Substring(6, 2));
                var hour = int.Parse(gpsTime.Substring(8, 2));
                var minute = int.Parse(gpsTime.Substring(10, 2));
                var second = int.Parse(gpsTime.Substring(12, 2));
                report.GPS_FechaHora = new DateTime(year, month, day, hour, minute, second, DateTimeKind.Utc);
            }
            
            // MCC (skip)
            index++;
            
            // MNC (skip)
            index++;
            
            // LAC (skip)
            index++;
            
            // Cell ID (skip)
            index++;
            
            // Odometer
            if (index < parts.Length && double.TryParse(parts[index++], 
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var odo))
            {
                report.GPS_Odometro = odo;
            }
            
            report.GPS_Estado = report.GPS_Satelites > 3 ? "Fix" : "No Fix";
            report.TramaHex = ToHexString(trama);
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
}

// Parsers específicos para cada modelo Queclink UDP
public class GV300UdpParser : QueclinkUdpParser
{
    public GV300UdpParser() : base(DeviceTypes.GV300) { }
}

public class GV500UdpParser : QueclinkUdpParser
{
    public GV500UdpParser() : base(DeviceTypes.GV500) { }
}

public class GV51MGUdpParser : QueclinkUdpParser
{
    public GV51MGUdpParser() : base(DeviceTypes.GV51MG) { }
}

public class GL200UdpParser : QueclinkUdpParser
{
    public GL200UdpParser() : base(DeviceTypes.GL200) { }
}

public class GL300UdpParser : QueclinkUdpParser
{
    public GL300UdpParser() : base(DeviceTypes.GL300) { }
}

public class GL300WUdpParser : QueclinkUdpParser
{
    public GL300WUdpParser() : base(DeviceTypes.GL300W) { }
}
