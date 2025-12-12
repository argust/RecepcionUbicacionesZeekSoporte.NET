namespace RecepcionUbicaciones.Parsers.TCP;

using RecepcionUbicaciones.Models;
using RecepcionUbicaciones.ParserTools;

/// <summary>
/// Parser CalAmp Event TCP - equivalente a Parsers/TCP/CalAmpEventTCP.js
/// </summary>
public class CalAmpEventTcpParser : BaseParser
{
    public override string DeviceType => DeviceTypes.CalAmpEventTCP;

    public override ParseResult? Parse(byte[] trama, string ip, int puerto)
    {
        // Utiliza la misma lógica que el parser UDP
        var udpParser = new UDP.CalAmpParser();
        return udpParser.Parse(trama, ip, puerto);
    }
}
