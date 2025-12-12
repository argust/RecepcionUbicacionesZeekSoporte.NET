namespace RecepcionUbicaciones.Models;

/// <summary>
/// Información del dispositivo detectado
/// </summary>
public class DetectedDevice
{
    /// <summary>
    /// Tipo de dispositivo detectado
    /// </summary>
    public string DeviceType { get; set; } = string.Empty;

    /// <summary>
    /// Indica si la detección fue exitosa
    /// </summary>
    public bool Detected { get; set; }

    /// <summary>
    /// Protocolo de comunicación (UDP, TCP, API)
    /// </summary>
    public string Protocol { get; set; } = string.Empty;

    /// <summary>
    /// Indica si el dispositivo requiere enviar ACK
    /// </summary>
    public bool RequiresAck { get; set; }

    /// <summary>
    /// Datos del ACK a enviar al dispositivo
    /// </summary>
    public byte[]? AckData { get; set; }

    /// <summary>
    /// IMEI o identificador del dispositivo (si se puede extraer de la trama)
    /// </summary>
    public string? DeviceId { get; set; }
}

/// <summary>
/// Tipos de dispositivos soportados
/// </summary>
public static class DeviceTypes
{
    // UDP Devices
    public const string SA200 = "SA200";
    public const string ST300 = "ST300";
    public const string ST330 = "ST330";
    public const string ST500 = "ST500";
    public const string ST600 = "ST600";
    public const string ST910 = "ST910";
    public const string ST940 = "ST940";
    public const string STUniversalUDP = "STUniversalUDP";
    public const string Enfora = "Enfora";
    public const string NewEnfora = "NewEnfora";
    public const string Novatel = "Novatel";
    public const string NovatelMT1200 = "NovatelMT1200";
    public const string CalAmp = "CalAmp";
    public const string CalAmpEvent = "CalAmpEvent";
    public const string CalAmpAppMessage = "CalAmpAppMessage";
    public const string CalAmpAppMessageAcc = "CalAmpAppMessageAcc";
    public const string CalAmpSerialAcc = "CalAmpSerialAcc";
    public const string GV300 = "GV300";
    public const string GV500 = "GV500";
    public const string GV51MG = "GV51MG";
    public const string GL200 = "GL200";
    public const string GL300 = "GL300";
    public const string GL300W = "GL300W";
    public const string TT8850 = "TT8850";
    public const string RuptelaUDP = "RuptelaUDP";
    public const string TeltonikaUDP = "TeltonikaUDP";
    public const string Xirgo = "Xirgo";
    public const string Xirgo2100 = "Xirgo2100";
    public const string TopFly = "TopFly";
    public const string ST300CAN = "ST300CAN";

    // TCP Devices
    public const string SA200TCP = "SA200TCP";
    public const string ST300TCP = "ST300TCP";
    public const string ST500TCP = "ST500TCP";
    public const string ST600TCP = "ST600TCP";
    public const string ST940TCP = "ST940TCP";
    public const string STUniversal = "STUniversal";
    public const string EnforaTCP = "EnforaTCP";
    public const string NovatelTCP = "NovatelTCP";
    public const string CalAmpEventTCP = "CalAmpEventTCP";
    public const string GV300TCP = "GV300TCP";
    public const string GV500TCP = "GV500TCP";
    public const string GV55TCP = "GV55TCP";
    public const string Ruptela = "Ruptela";
    public const string Teltonika = "Teltonika";
    public const string TeltonikaLegacy = "TeltonikaLegacy";
    public const string Concox = "Concox";
    public const string Meitrack = "Meitrack";
    public const string CelloTraductor = "CelloTraductor";
    public const string Starlink = "Starlink";
    public const string Huaten = "Huaten";
    public const string Cantrack = "Cantrack";

    // API Devices
    public const string GlobalStar = "GlobalStar";
}
