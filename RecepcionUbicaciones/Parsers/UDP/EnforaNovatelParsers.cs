namespace RecepcionUbicaciones.Parsers.UDP;

using RecepcionUbicaciones.Models;
using RecepcionUbicaciones.ParserTools;

/// <summary>
/// Parser Enfora UDP - equivalente a Parsers/UDP/EnforaUDP.js
/// </summary>
public class EnforaUdpParser : BaseParser
{
    public override string DeviceType => DeviceTypes.Enfora;

    public override ParseResult? Parse(byte[] trama, string ip, int puerto)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            var report = CreateBaseReport("", "Enfora");
            
            // Parse NMEA GPRMC format
            // $GPRMC,123519,A,4807.038,N,01131.000,E,022.4,084.4,230394,003.1,W*6A
            if (asciiString.Contains("$GPRMC"))
            {
                var startIndex = asciiString.IndexOf("$GPRMC");
                var endIndex = asciiString.IndexOf('*', startIndex);
                if (endIndex == -1) endIndex = asciiString.Length;
                
                var gprmcString = asciiString.Substring(startIndex, endIndex - startIndex);
                var parts = gprmcString.Split(',');
                
                if (parts.Length >= 10)
                {
                    // Time (HHMMSS)
                    var time = parts[1];
                    
                    // Status (A=Active, V=Void)
                    report.GPS_Estado = parts[2] == "A" ? "Fix" : "No Fix";
                    
                    // Latitude
                    if (double.TryParse(parts[3], System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out var latRaw))
                    {
                        var latDeg = Math.Floor(latRaw / 100);
                        var latMin = latRaw - (latDeg * 100);
                        report.GPS_Latitud = latDeg + (latMin / 60);
                        if (parts[4] == "S") report.GPS_Latitud *= -1;
                    }
                    
                    // Longitude
                    if (double.TryParse(parts[5], System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out var lonRaw))
                    {
                        var lonDeg = Math.Floor(lonRaw / 100);
                        var lonMin = lonRaw - (lonDeg * 100);
                        report.GPS_Longitud = lonDeg + (lonMin / 60);
                        if (parts[6] == "W") report.GPS_Longitud *= -1;
                    }
                    
                    // Speed (knots to km/h)
                    if (double.TryParse(parts[7], System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out var speedKnots))
                    {
                        report.GPS_Velocidad = speedKnots * 1.852;
                    }
                    
                    // Heading
                    if (double.TryParse(parts[8], System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out var heading))
                    {
                        report.GPS_Rumbo = heading;
                    }
                    
                    // Date (DDMMYY)
                    var date = parts[9];
                    if (time.Length >= 6 && date.Length >= 6)
                    {
                        var day = int.Parse(date.Substring(0, 2));
                        var month = int.Parse(date.Substring(2, 2));
                        var year = 2000 + int.Parse(date.Substring(4, 2));
                        var hour = int.Parse(time.Substring(0, 2));
                        var minute = int.Parse(time.Substring(2, 2));
                        var second = int.Parse(time.Substring(4, 2));
                        report.GPS_FechaHora = new DateTime(year, month, day, hour, minute, second, DateTimeKind.Utc);
                    }
                }
            }
            
            // Buscar ID del dispositivo en la trama
            // El ID generalmente está antes del $GPRMC
            var idEndIndex = asciiString.IndexOf("$GPRMC");
            if (idEndIndex > 0)
            {
                var idPart = asciiString.Substring(0, idEndIndex).Trim();
                report.GPS_ID = idPart.Replace(",", "").Trim();
            }
            
            report.GPS_Tipo = "Enfora";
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
/// Parser NewEnfora UDP - equivalente a Parsers/UDP/NewEnforaUDP.js
/// </summary>
public class NewEnforaUdpParser : EnforaUdpParser
{
    public override string DeviceType => DeviceTypes.NewEnfora;
}

/// <summary>
/// Parser Novatel UDP - equivalente a Parsers/UDP/NovatelUDP.js
/// </summary>
public class NovatelUdpParser : EnforaUdpParser
{
    public override string DeviceType => DeviceTypes.Novatel;
}

/// <summary>
/// Parser NovatelMT1200 UDP - equivalente a Parsers/UDP/NovatelMT1200UDP.js
/// </summary>
public class NovatelMT1200UdpParser : EnforaUdpParser
{
    public override string DeviceType => DeviceTypes.NovatelMT1200;
}
