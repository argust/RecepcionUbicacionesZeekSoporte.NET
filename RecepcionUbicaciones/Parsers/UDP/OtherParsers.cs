namespace RecepcionUbicaciones.Parsers.UDP;

using RecepcionUbicaciones.Models;
using RecepcionUbicaciones.ParserTools;

/// <summary>
/// Parser Teltonika UDP - equivalente a Parsers/UDP/TeltonikaUDP.js
/// </summary>
public class TeltonikaUdpParser : BaseParser
{
    public override string DeviceType => DeviceTypes.TeltonikaUDP;

    public override ParseResult? Parse(byte[] trama, string ip, int puerto)
    {
        try
        {
            var hexString = ToHexString(trama);
            var report = CreateBaseReport("", "Teltonika");
            
            // Formato UDP Teltonika
            // Length (2 bytes) + Packet ID (2 bytes) + Packet Type (1 byte) + AVL Packet ID (1 byte) + IMEI Length (2 bytes) + IMEI + Codec ID + ...
            
            int index = 0;
            
            // Length
            index += 4;
            
            // Packet ID
            index += 4;
            
            // Packet Type
            index += 2;
            
            // AVL Packet ID
            index += 2;
            
            // IMEI Length
            var imeiLength = Convert.ToInt32(hexString.Substring(index, 4), 16);
            index += 4;
            
            // IMEI
            report.GPS_ID = Funciones.HexToASCII(hexString.Substring(index, imeiLength * 2));
            index += imeiLength * 2;
            
            // Codec ID
            var codecId = hexString.Substring(index, 2);
            index += 2;
            
            // Number of Data
            var numberOfData = Convert.ToInt32(hexString.Substring(index, 2), 16);
            index += 2;
            
            if (numberOfData > 0)
            {
                // Parse first AVL record
                // Timestamp (8 bytes)
                var timestampHex = hexString.Substring(index, 16);
                var timestamp = Convert.ToInt64(timestampHex, 16);
                report.GPS_FechaHora = DateTimeOffset.FromUnixTimeMilliseconds(timestamp).UtcDateTime;
                index += 16;
                
                // Priority (1 byte)
                index += 2;
                
                // Longitude (4 bytes)
                var lonHex = hexString.Substring(index, 8);
                report.GPS_Longitud = Convert.ToInt32(lonHex, 16) / 10000000.0;
                index += 8;
                
                // Latitude (4 bytes)
                var latHex = hexString.Substring(index, 8);
                report.GPS_Latitud = Convert.ToInt32(latHex, 16) / 10000000.0;
                index += 8;
                
                // Altitude (2 bytes)
                var altHex = hexString.Substring(index, 4);
                report.GPS_Altitud = Convert.ToInt32(altHex, 16);
                index += 4;
                
                // Angle (2 bytes)
                var angleHex = hexString.Substring(index, 4);
                report.GPS_Rumbo = Convert.ToInt32(angleHex, 16);
                index += 4;
                
                // Satellites (1 byte)
                report.GPS_Satelites = Convert.ToInt32(hexString.Substring(index, 2), 16);
                index += 2;
                
                // Speed (2 bytes)
                var speedHex = hexString.Substring(index, 4);
                report.GPS_Velocidad = Convert.ToInt32(speedHex, 16);
                index += 4;
            }
            
            report.GPS_Tipo = "Teltonika";
            report.GPS_Estado = report.GPS_Satelites > 3 ? "Fix" : "No Fix";
            report.TramaHex = hexString;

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

/// <summary>
/// Parser Ruptela UDP - equivalente a Parsers/UDP/RuptelaUDP.js
/// </summary>
public class RuptelaUdpParser : BaseParser
{
    public override string DeviceType => DeviceTypes.RuptelaUDP;

    public override ParseResult? Parse(byte[] trama, string ip, int puerto)
    {
        try
        {
            var hexString = ToHexString(trama);
            var report = CreateBaseReport("", "Ruptela");
            
            // Formato Ruptela
            int index = 0;
            
            // Packet Length (2 bytes)
            index += 4;
            
            // IMEI (8 bytes - 16 hex chars)
            report.GPS_ID = hexString.Substring(index, 16);
            index += 16;
            
            // Command Type (1 byte)
            index += 2;
            
            // Number of records (1 byte)
            var numberOfRecords = Convert.ToInt32(hexString.Substring(index, 2), 16);
            index += 2;
            
            if (numberOfRecords > 0)
            {
                // Timestamp (4 bytes)
                var timestampHex = hexString.Substring(index, 8);
                var timestamp = Convert.ToInt64(timestampHex, 16);
                report.GPS_FechaHora = DateTimeOffset.FromUnixTimeSeconds(timestamp).UtcDateTime;
                index += 8;
                
                // Longitude (4 bytes - signed)
                var lonHex = hexString.Substring(index, 8);
                var lonRaw = Convert.ToInt32(lonHex, 16);
                report.GPS_Longitud = lonRaw / 10000000.0;
                index += 8;
                
                // Latitude (4 bytes - signed)
                var latHex = hexString.Substring(index, 8);
                var latRaw = Convert.ToInt32(latHex, 16);
                report.GPS_Latitud = latRaw / 10000000.0;
                index += 8;
                
                // Altitude (2 bytes)
                var altHex = hexString.Substring(index, 4);
                report.GPS_Altitud = Convert.ToInt32(altHex, 16);
                index += 4;
                
                // Angle (2 bytes)
                var angleHex = hexString.Substring(index, 4);
                report.GPS_Rumbo = Convert.ToInt32(angleHex, 16);
                index += 4;
                
                // Satellites (1 byte)
                report.GPS_Satelites = Convert.ToInt32(hexString.Substring(index, 2), 16);
                index += 2;
                
                // Speed (2 bytes)
                var speedHex = hexString.Substring(index, 4);
                report.GPS_Velocidad = Convert.ToInt32(speedHex, 16);
                index += 4;
            }
            
            report.GPS_Tipo = "Ruptela";
            report.GPS_Estado = report.GPS_Satelites > 3 ? "Fix" : "No Fix";
            report.TramaHex = hexString;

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

/// <summary>
/// Parser Xirgo UDP - equivalente a Parsers/UDP/XirgoUDP.js
/// </summary>
public class XirgoUdpParser : BaseParser
{
    public override string DeviceType => DeviceTypes.Xirgo;

    public override ParseResult? Parse(byte[] trama, string ip, int puerto)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            var report = CreateBaseReport("", "Xirgo");
            
            // Formato: $$IMEI,date,time,lat,lon,speed,heading,event,...
            var parts = asciiString.Split(',');
            
            if (parts.Length < 8)
            {
                return new ParseResult { Success = false, Error = "Trama incompleta" };
            }
            
            // IMEI (remove $$)
            report.GPS_ID = parts[0].Replace("$$", "");
            
            // Date
            var dateStr = parts[1];
            var timeStr = parts[2];
            
            // Latitude
            if (double.TryParse(parts[3], System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var lat))
            {
                report.GPS_Latitud = lat;
            }
            
            // Longitude
            if (double.TryParse(parts[4], System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var lon))
            {
                report.GPS_Longitud = lon;
            }
            
            // Speed
            if (double.TryParse(parts[5], System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var speed))
            {
                report.GPS_Velocidad = speed;
            }
            
            // Heading
            if (double.TryParse(parts[6], System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var heading))
            {
                report.GPS_Rumbo = heading;
            }
            
            report.GPS_Tipo = "Xirgo";
            report.GPS_Estado = "Fix";
            report.TramaHex = ToHexString(trama);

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

/// <summary>
/// Parser Xirgo 2100 Series UDP
/// </summary>
public class Xirgo2100UdpParser : XirgoUdpParser
{
    public override string DeviceType => DeviceTypes.Xirgo2100;
}

/// <summary>
/// Parser TopFly UDP - equivalente a Parsers/UDP/TopFlyUDP.js
/// </summary>
public class TopFlyUdpParser : BaseParser
{
    public override string DeviceType => DeviceTypes.TopFly;

    public override ParseResult? Parse(byte[] trama, string ip, int puerto)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            var report = CreateBaseReport("", "TopFly");
            
            // Formato: (IMEI BR00 date time A lat lon speed heading)
            // Remover paréntesis
            asciiString = asciiString.Trim('(', ')');
            var parts = asciiString.Split(' ');
            
            if (parts.Length < 8)
            {
                return new ParseResult { Success = false, Error = "Trama incompleta" };
            }
            
            report.GPS_ID = parts[0];
            report.GPS_Tipo = "TopFly";
            report.TramaHex = ToHexString(trama);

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

/// <summary>
/// Parser TT8850 UDP
/// </summary>
public class TT8850UdpParser : BaseParser
{
    public override string DeviceType => DeviceTypes.TT8850;

    public override ParseResult? Parse(byte[] trama, string ip, int puerto)
    {
        try
        {
            var report = CreateBaseReport("", "TT8850");
            report.TramaHex = ToHexString(trama);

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
