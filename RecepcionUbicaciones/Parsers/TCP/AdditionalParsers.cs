namespace RecepcionUbicaciones.Parsers.TCP;

using RecepcionUbicaciones.Models;
using RecepcionUbicaciones.ParserTools;

/// <summary>
/// Parser Starlink TCP - equivalente a Parsers/TCP/StarlinkTCP.js
/// </summary>
public class StarlinkTcpParser : BaseParser
{
    public override string DeviceType => DeviceTypes.Starlink;

    public override ParseResult? Parse(byte[] trama, string ip, int puerto)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            var report = CreateBaseReport("", "Starlink");
            
            // Parse formato Starlink
            var parts = asciiString.Split(',');
            
            if (parts.Length < 5)
            {
                return new ParseResult { Success = false, Error = "Trama incompleta" };
            }
            
            report.GPS_ID = parts[0].Replace("$SL", "").Trim();
            report.GPS_Tipo = "Starlink";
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
/// Parser Huaten TCP - equivalente a Parsers/TCP/HuatenTCP.js
/// </summary>
public class HuatenTcpParser : BaseParser
{
    public override string DeviceType => DeviceTypes.Huaten;

    public override ParseResult? Parse(byte[] trama, string ip, int puerto)
    {
        try
        {
            var hexString = ToHexString(trama);
            var report = CreateBaseReport("", "Huaten");
            
            // Formato Huaten: 2929 o 2424 + data
            int index = 4; // Skip header
            
            // IMEI
            if (hexString.Length >= index + 16)
            {
                report.GPS_ID = hexString.Substring(index, 16);
                index += 16;
            }
            
            report.GPS_Tipo = "Huaten";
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
/// Parser Cantrack TCP - equivalente a Parsers/TCP/CantrackTCP.js
/// </summary>
public class CantrackTcpParser : BaseParser
{
    public override string DeviceType => DeviceTypes.Cantrack;

    public override ParseResult? Parse(byte[] trama, string ip, int puerto)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            var report = CreateBaseReport("", "Cantrack");
            
            // Formato: #IMEI,Command,data,...
            var parts = asciiString.Split(',');
            
            if (parts.Length < 5)
            {
                return new ParseResult { Success = false, Error = "Trama incompleta" };
            }
            
            report.GPS_ID = parts[0].Replace("#", "").Trim();
            report.GPS_Tipo = "Cantrack";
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
