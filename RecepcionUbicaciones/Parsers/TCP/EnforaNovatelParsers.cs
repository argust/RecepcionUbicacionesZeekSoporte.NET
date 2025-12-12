namespace RecepcionUbicaciones.Parsers.TCP;

using RecepcionUbicaciones.Models;
using RecepcionUbicaciones.ParserTools;

/// <summary>
/// Parser Enfora TCP - equivalente a Parsers/TCP/EnforaTCP.js
/// </summary>
public class EnforaTcpParser : BaseParser
{
    public override string DeviceType => DeviceTypes.EnforaTCP;

    public override ParseResult? Parse(byte[] trama, string ip, int puerto)
    {
        var udpParser = new UDP.EnforaUdpParser();
        return udpParser.Parse(trama, ip, puerto);
    }
}

/// <summary>
/// Parser Novatel TCP - equivalente a Parsers/TCP/NovatelTCP.js
/// </summary>
public class NovatelTcpParser : BaseParser
{
    public override string DeviceType => DeviceTypes.NovatelTCP;

    public override ParseResult? Parse(byte[] trama, string ip, int puerto)
    {
        var udpParser = new UDP.NovatelUdpParser();
        return udpParser.Parse(trama, ip, puerto);
    }
}
