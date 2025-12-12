namespace RecepcionUbicaciones.Parsers.TCP;

using RecepcionUbicaciones.Models;
using RecepcionUbicaciones.ParserTools;

/// <summary>
/// Parser base para dispositivos Suntech TCP
/// Equivalente a Parsers/TCP/SA200TCP.js, ST300TCP.js, etc.
/// </summary>
public class SuntechTcpParser : BaseParser
{
    private readonly string _deviceType;

    public override string DeviceType => _deviceType;

    public SuntechTcpParser(string deviceType)
    {
        _deviceType = deviceType;
    }

    public override ParseResult? Parse(byte[] trama, string ip, int puerto)
    {
        // Los parsers TCP Suntech usan la misma lógica que UDP
        var udpParser = new UDP.SuntechUdpParser(_deviceType);
        return udpParser.Parse(trama, ip, puerto);
    }
}

// Parsers específicos para cada modelo Suntech TCP
public class SA200TcpParser : SuntechTcpParser
{
    public SA200TcpParser() : base(DeviceTypes.SA200TCP) { }
}

public class ST300TcpParser : SuntechTcpParser
{
    public ST300TcpParser() : base(DeviceTypes.ST300TCP) { }
}

public class ST500TcpParser : SuntechTcpParser
{
    public ST500TcpParser() : base(DeviceTypes.ST500TCP) { }
}

public class ST600TcpParser : SuntechTcpParser
{
    public ST600TcpParser() : base(DeviceTypes.ST600TCP) { }
}

public class ST940TcpParser : SuntechTcpParser
{
    public ST940TcpParser() : base(DeviceTypes.ST940TCP) { }
}

public class STUniversalTcpParser : SuntechTcpParser
{
    public STUniversalTcpParser() : base(DeviceTypes.STUniversal) { }
}
