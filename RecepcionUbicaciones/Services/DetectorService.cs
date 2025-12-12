using RecepcionUbicaciones.Detectors;
using RecepcionUbicaciones.Detectors.UDP;
using RecepcionUbicaciones.Detectors.TCP;
using RecepcionUbicaciones.Detectors.API;
using RecepcionUbicaciones.Models;
using RecepcionUbicaciones.Services.Interfaces;

namespace RecepcionUbicaciones.Services;

/// <summary>
/// Servicio de detección de dispositivos GPS
/// Equivalente a ReceptorUbicacion.js (sección de detectores)
/// Organizado por protocolo: UDP, TCP, API
/// </summary>
public class DetectorService : IDetectorService
{
    private readonly ILogger<DetectorService> _logger;
    private readonly List<IDeviceDetector> _udpDetectors;
    private readonly List<IDeviceDetector> _tcpDetectors;
    private readonly List<IDeviceDetector> _apiDetectors;

    public DetectorService(ILogger<DetectorService> logger)
    {
        _logger = logger;
        
        // Inicializar detectores UDP
        _udpDetectors = new List<IDeviceDetector>
        {
            // CalAmp UDP
            new Detectors.UDP.CalAmpDetector(),
            new Detectors.UDP.CalAmpEventDetector(),
            new Detectors.UDP.CalAmpAppMessageDetector(),
            new Detectors.UDP.CalAmpAppMessageAccDetector(),
            new Detectors.UDP.CalAmpSerialAccDetector(),
            
            // Suntech UDP
            new Detectors.UDP.SA200Detector(),
            new Detectors.UDP.ST300Detector(),
            new Detectors.UDP.ST330Detector(),
            new Detectors.UDP.ST500Detector(),
            new Detectors.UDP.ST600Detector(),
            new Detectors.UDP.ST910Detector(),
            new Detectors.UDP.ST940Detector(),
            new Detectors.UDP.ST300CANDetector(),
            new Detectors.UDP.STUniversalDetector(),
            
            // Enfora/Novatel UDP
            new Detectors.UDP.EnforaDetector(),
            new Detectors.UDP.NewEnforaDetector(),
            new Detectors.UDP.NovatelDetector(),
            new Detectors.UDP.NovatelMT1200Detector(),
            
            // Queclink UDP
            new Detectors.UDP.GV300Detector(),
            new Detectors.UDP.GV500Detector(),
            new Detectors.UDP.GV51MGDetector(),
            new Detectors.UDP.GL200Detector(),
            new Detectors.UDP.GL300Detector(),
            new Detectors.UDP.GL300WDetector(),
            
            // Otros UDP
            new Detectors.UDP.TeltonikaDetector(),
            new Detectors.UDP.RuptelaDetector(),
            new Detectors.UDP.XirgoDetector(),
            new Detectors.UDP.Xirgo2100SeriesDetector(),
            new Detectors.UDP.TopFlyDetector(),
            new Detectors.UDP.TT8850Detector()
        };

        // Inicializar detectores TCP
        _tcpDetectors = new List<IDeviceDetector>
        {
            // CalAmp TCP
            new Detectors.TCP.CalAmpEventTCPDetector(),
            
            // Suntech TCP
            new Detectors.TCP.SA200TCPDetector(),
            new Detectors.TCP.ST300TCPDetector(),
            new Detectors.TCP.ST500TCPDetector(),
            new Detectors.TCP.ST600TCPDetector(),
            new Detectors.TCP.ST940TCPDetector(),
            new Detectors.TCP.STUniversalDetector(),
            
            // Enfora/Novatel TCP
            new Detectors.TCP.EnforaTCPDetector(),
            new Detectors.TCP.NovatelTCPDetector(),
            
            // Queclink TCP
            new Detectors.TCP.GV300TCPDetector(),
            new Detectors.TCP.GV500TCPDetector(),
            new Detectors.TCP.GV55Detector(),
            
            // Otros TCP
            new Detectors.TCP.TeltonikaDetector(),
            new Detectors.TCP.TeltonikaLegacyDetector(),
            new Detectors.TCP.RuptelaDetector(),
            new Detectors.TCP.ConcoxDetector(),
            new Detectors.TCP.MeitrackDetector(),
            new Detectors.TCP.CellotraductorDetector(),
            new Detectors.TCP.StarlinkDetector(),
            new Detectors.TCP.HuatenDetector(),
            new Detectors.TCP.CantrackDetector()
        };
        
        // Inicializar detectores API
        _apiDetectors = new List<IDeviceDetector>
        {
            new Detectors.API.GlobalStarDetector()
        };
    }

    public DetectedDevice? Detect(byte[] trama, string protocol)
    {
        var detectors = protocol.ToUpper() switch
        {
            "UDP" => _udpDetectors,
            "TCP" => _tcpDetectors,
            "API" => _apiDetectors,
            _ => _udpDetectors
        };

        foreach (var detector in detectors)
        {
            try
            {
                if (detector.Identify(trama))
                {
                    return new DetectedDevice
                    {
                        DeviceType = detector.DeviceType,
                        Detected = true,
                        Protocol = protocol
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error en detector {DeviceType}", detector.DeviceType);
            }
        }

        _logger.LogWarning("No se pudo detectar el dispositivo. Trama: {Trama}", 
            BitConverter.ToString(trama).Replace("-", ""));
        return null;
    }
}
