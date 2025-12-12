namespace RecepcionUbicaciones.Parsers.API;

using RecepcionUbicaciones.Models;
using RecepcionUbicaciones.ParserTools;
using System.Xml.Linq;
using System.Text.Json;

/// <summary>
/// Parser GlobalStar API - equivalente a Parsers/API/GlobalStarParser.js
/// </summary>
public class GlobalStarApiParser : BaseParser
{
    public override string DeviceType => DeviceTypes.GlobalStar;

    public override ParseResult? Parse(byte[] trama, string ip, int puerto)
    {
        try
        {
            var content = ToAsciiString(trama);
            var report = CreateBaseReport("", "GlobalStar");
            
            // Intentar parsear como XML
            if (content.Contains("<stuMessages>") || content.Contains("<esn>"))
            {
                return ParseXml(content, report);
            }
            
            // Intentar parsear como JSON
            if (content.TrimStart().StartsWith("{") || content.TrimStart().StartsWith("["))
            {
                return ParseJson(content, report);
            }
            
            return new ParseResult
            {
                Success = false,
                Error = "Formato no reconocido"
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
    
    private ParseResult ParseXml(string content, GpsReport report)
    {
        try
        {
            var doc = XDocument.Parse(content);
            
            // Buscar ESN (ID del dispositivo)
            var esn = doc.Descendants("esn").FirstOrDefault()?.Value;
            if (!string.IsNullOrEmpty(esn))
            {
                report.GPS_ID = esn;
            }
            
            // Buscar coordenadas
            var latitude = doc.Descendants("latitude").FirstOrDefault()?.Value;
            var longitude = doc.Descendants("longitude").FirstOrDefault()?.Value;
            
            if (double.TryParse(latitude, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var lat))
            {
                report.GPS_Latitud = lat;
            }
            
            if (double.TryParse(longitude, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var lon))
            {
                report.GPS_Longitud = lon;
            }
            
            // Buscar timestamp
            var timestamp = doc.Descendants("timeStamp").FirstOrDefault()?.Value;
            if (DateTime.TryParse(timestamp, out var dateTime))
            {
                report.GPS_FechaHora = dateTime.ToUniversalTime();
            }
            
            report.GPS_Tipo = "GlobalStar";
            report.GPS_Estado = "Fix";
            report.TramaHex = ToHexString(System.Text.Encoding.UTF8.GetBytes(content));
            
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
                Error = $"Error parseando XML: {ex.Message}"
            };
        }
    }
    
    private ParseResult ParseJson(string content, GpsReport report)
    {
        try
        {
            using var doc = JsonDocument.Parse(content);
            var root = doc.RootElement;
            
            // Buscar propiedades comunes
            if (root.TryGetProperty("esn", out var esn))
            {
                report.GPS_ID = esn.GetString() ?? "";
            }
            else if (root.TryGetProperty("id", out var id))
            {
                report.GPS_ID = id.GetString() ?? "";
            }
            
            if (root.TryGetProperty("latitude", out var lat))
            {
                report.GPS_Latitud = lat.GetDouble();
            }
            
            if (root.TryGetProperty("longitude", out var lon))
            {
                report.GPS_Longitud = lon.GetDouble();
            }
            
            if (root.TryGetProperty("timestamp", out var ts))
            {
                if (DateTime.TryParse(ts.GetString(), out var dateTime))
                {
                    report.GPS_FechaHora = dateTime.ToUniversalTime();
                }
            }
            
            report.GPS_Tipo = "GlobalStar";
            report.GPS_Estado = "Fix";
            report.TramaHex = ToHexString(System.Text.Encoding.UTF8.GetBytes(content));
            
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
                Error = $"Error parseando JSON: {ex.Message}"
            };
        }
    }
}
