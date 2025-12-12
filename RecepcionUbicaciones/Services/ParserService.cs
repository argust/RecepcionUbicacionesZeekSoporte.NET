using RecepcionUbicaciones.Models;
using RecepcionUbicaciones.Parsers;
using RecepcionUbicaciones.Parsers.UDP;
using RecepcionUbicaciones.Parsers.TCP;
using RecepcionUbicaciones.Parsers.API;
using RecepcionUbicaciones.Services.Interfaces;

namespace RecepcionUbicaciones.Services;

/// <summary>
/// Servicio de parsing de tramas GPS
/// Equivalente a ReceptorUbicacion.js (sección de parsers)
/// Organizado por protocolo: UDP, TCP, API
/// </summary>
public class ParserService : IParserService
{
    private readonly ILogger<ParserService> _logger;
    private readonly Dictionary<string, IDeviceParser> _parsers;

    public ParserService(ILogger<ParserService> logger)
    {
        _logger = logger;
        
        // Inicializar parsers organizados por protocolo
        _parsers = new Dictionary<string, IDeviceParser>
        {
            // ============== UDP Parsers ==============
            // CalAmp UDP
            { DeviceTypes.CalAmp, new CalAmpParser() },
            { DeviceTypes.CalAmpEvent, new CalAmpEventParser() },
            { DeviceTypes.CalAmpAppMessage, new CalAmpAppMessageParser() },
            { DeviceTypes.CalAmpAppMessageAcc, new CalAmpAppMessageAccParser() },
            { DeviceTypes.CalAmpSerialAcc, new CalAmpSerialAccParser() },
            
            // Suntech UDP
            { DeviceTypes.SA200, new SA200UdpParser() },
            { DeviceTypes.ST300, new ST300UdpParser() },
            { DeviceTypes.ST330, new ST330UdpParser() },
            { DeviceTypes.ST500, new ST500UdpParser() },
            { DeviceTypes.ST600, new ST600UdpParser() },
            { DeviceTypes.ST910, new ST910UdpParser() },
            { DeviceTypes.ST940, new ST940UdpParser() },
            { DeviceTypes.STUniversalUDP, new STUniversalUdpParser() },
            
            // Enfora/Novatel UDP
            { DeviceTypes.Enfora, new EnforaUdpParser() },
            { DeviceTypes.NewEnfora, new NewEnforaUdpParser() },
            { DeviceTypes.Novatel, new NovatelUdpParser() },
            { DeviceTypes.NovatelMT1200, new NovatelMT1200UdpParser() },
            
            // Queclink UDP
            { DeviceTypes.GV300, new GV300UdpParser() },
            { DeviceTypes.GV500, new GV500UdpParser() },
            { DeviceTypes.GV51MG, new GV51MGUdpParser() },
            { DeviceTypes.GL200, new GL200UdpParser() },
            { DeviceTypes.GL300, new GL300UdpParser() },
            { DeviceTypes.GL300W, new GL300WUdpParser() },
            
            // Otros UDP
            { DeviceTypes.TeltonikaUDP, new TeltonikaUdpParser() },
            { DeviceTypes.RuptelaUDP, new RuptelaUdpParser() },
            { DeviceTypes.Xirgo, new XirgoUdpParser() },
            { DeviceTypes.Xirgo2100, new Xirgo2100UdpParser() },
            { DeviceTypes.TopFly, new TopFlyUdpParser() },
            { DeviceTypes.TT8850, new TT8850UdpParser() },
            
            // ============== TCP Parsers ==============
            // CalAmp TCP
            { DeviceTypes.CalAmpEventTCP, new CalAmpEventTcpParser() },
            
            // Suntech TCP
            { DeviceTypes.SA200TCP, new SA200TcpParser() },
            { DeviceTypes.ST300TCP, new ST300TcpParser() },
            { DeviceTypes.ST500TCP, new ST500TcpParser() },
            { DeviceTypes.ST600TCP, new ST600TcpParser() },
            { DeviceTypes.ST940TCP, new ST940TcpParser() },
            { DeviceTypes.STUniversal, new STUniversalTcpParser() },
            
            // Enfora/Novatel TCP
            { DeviceTypes.EnforaTCP, new EnforaTcpParser() },
            { DeviceTypes.NovatelTCP, new NovatelTcpParser() },
            
            // Queclink TCP
            { DeviceTypes.GV300TCP, new GV300TcpParser() },
            { DeviceTypes.GV500TCP, new GV500TcpParser() },
            { DeviceTypes.GV55TCP, new GV55TcpParser() },
            
            // Otros TCP
            { DeviceTypes.Teltonika, new TeltonikaTcpParser() },
            { DeviceTypes.TeltonikaLegacy, new TeltonikaLegacyTcpParser() },
            { DeviceTypes.Ruptela, new RuptelaTcpParser() },
            { DeviceTypes.Concox, new ConcoxTcpParser() },
            { DeviceTypes.Meitrack, new MeitrackTcpParser() },
            { DeviceTypes.CelloTraductor, new CellotraductorTcpParser() },
            { DeviceTypes.Starlink, new StarlinkTcpParser() },
            { DeviceTypes.Huaten, new HuatenTcpParser() },
            { DeviceTypes.Cantrack, new CantrackTcpParser() },
            
            // ============== API Parsers ==============
            { DeviceTypes.GlobalStar, new GlobalStarApiParser() }
        };
    }

    public ParseResult? Parse(byte[] trama, string ip, int puerto, string deviceType)
    {
        if (!_parsers.TryGetValue(deviceType, out var parser))
        {
            _logger.LogWarning("No existe parser para el tipo de dispositivo: {DeviceType}", deviceType);
            return null;
        }

        try
        {
            var result = parser.Parse(trama, ip, puerto);
            if (result?.Json != null)
            {
                result.Json.IP = ip;
                result.Json.Puerto = puerto;
                result.Json.FechaHoraRecepcion = DateTime.UtcNow;
            }
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error parseando trama de {DeviceType}", deviceType);
            return new ParseResult
            {
                Success = false,
                Error = ex.Message
            };
        }
    }
}
