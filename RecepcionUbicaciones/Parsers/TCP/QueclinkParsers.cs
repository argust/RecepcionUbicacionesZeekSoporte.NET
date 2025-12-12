namespace RecepcionUbicaciones.Parsers.TCP;

using RecepcionUbicaciones.Models;
using RecepcionUbicaciones.ParserTools;

/// <summary>
/// Parser GV300 TCP - equivalente a Parsers/TCP/GV300TCP.js
/// </summary>
public class GV300TcpParser : BaseParser
{
    public override string DeviceType => DeviceTypes.GV300TCP;

    public override ParseResult? Parse(byte[] trama, string ip, int puerto)
    {
        var udpParser = new UDP.GV300UdpParser();
        return udpParser.Parse(trama, ip, puerto);
    }
}

/// <summary>
/// Parser GV500 TCP - equivalente a Parsers/TCP/GV500TCP.js
/// </summary>
public class GV500TcpParser : BaseParser
{
    public override string DeviceType => DeviceTypes.GV500TCP;

    public override ParseResult? Parse(byte[] trama, string ip, int puerto)
    {
        var udpParser = new UDP.GV500UdpParser();
        return udpParser.Parse(trama, ip, puerto);
    }
}

/// <summary>
/// Parser GV55 TCP - equivalente a Parsers/TCP/GV55TCP.js
/// </summary>
public class GV55TcpParser : BaseParser
{
    public override string DeviceType => DeviceTypes.GV55TCP;

    public override ParseResult? Parse(byte[] trama, string ip, int puerto)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            var report = CreateBaseReport("", "GV55");
            
            var parts = asciiString.Split(',');
            
            if (parts.Length < 15)
            {
                return new ParseResult { Success = false, Error = "Trama incompleta" };
            }
            
            int index = 0;
            
            // Header
            index++;
            
            // Protocol Version
            report.GPS_Tipo = parts[index++];
            
            // IMEI
            report.GPS_ID = parts[index++];
            
            // Parse similar a Queclink
            // ... resto del parsing
            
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
