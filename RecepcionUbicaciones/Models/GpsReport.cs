using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace RecepcionUbicaciones.Models;

/// <summary>
/// Modelo de reporte GPS - estructura del JSON que se genera en los parsers
/// </summary>
public class GpsReport
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    /// <summary>
    /// Identificador del dispositivo GPS (IMEI, ESN, etc.)
    /// </summary>
    public string GPS_ID { get; set; } = string.Empty;

    /// <summary>
    /// Tipo de dispositivo GPS
    /// </summary>
    public string GPS_Tipo { get; set; } = string.Empty;

    /// <summary>
    /// Marca del dispositivo GPS
    /// </summary>
    public string GPS_Marca { get; set; } = string.Empty;

    /// <summary>
    /// Modelo del dispositivo GPS
    /// </summary>
    public string GPS_Modelo { get; set; } = string.Empty;

    /// <summary>
    /// Tipo de trama (STT, EMG, ALT, EVT, etc.)
    /// </summary>
    public string GPS_TipoDeTrama { get; set; } = string.Empty;

    /// <summary>
    /// Protocolo de comunicación (UDP, TCP, API)
    /// </summary>
    public string ProtocoloComunicacion { get; set; } = string.Empty;

    /// <summary>
    /// Fecha y hora del reporte GPS
    /// </summary>
    public DateTime GPS_FechaHora { get; set; }

    /// <summary>
    /// Latitud en grados decimales
    /// </summary>
    public double GPS_Latitud { get; set; }

    /// <summary>
    /// Longitud en grados decimales
    /// </summary>
    public double GPS_Longitud { get; set; }

    /// <summary>
    /// Velocidad en km/h
    /// </summary>
    public double GPS_Velocidad { get; set; }

    /// <summary>
    /// Rumbo/Orientación en grados (0-360)
    /// </summary>
    public double GPS_Rumbo { get; set; }

    /// <summary>
    /// Orientación en grados (alias de GPS_Rumbo para compatibilidad)
    /// </summary>
    public double GPS_Orientacion { get; set; }

    /// <summary>
    /// Altitud en metros
    /// </summary>
    public double GPS_Altitud { get; set; }

    /// <summary>
    /// Estado de la ignición
    /// </summary>
    public bool GPS_Ignicion { get; set; }

    /// <summary>
    /// Estado del GPS (Fix, No Fix, etc.)
    /// </summary>
    public string GPS_Estado { get; set; } = string.Empty;

    /// <summary>
    /// Número de satélites
    /// </summary>
    public int GPS_Satelites { get; set; }

    /// <summary>
    /// Evento del reporte
    /// </summary>
    public string GPS_Evento { get; set; } = string.Empty;

    /// <summary>
    /// Código del evento
    /// </summary>
    public int GPS_CodigoEvento { get; set; }

    /// <summary>
    /// Código de evento ZeekGPS
    /// </summary>
    public int GPS_EventoZeekGPS { get; set; }

    /// <summary>
    /// Descripción del evento ZeekGPS
    /// </summary>
    public string GPS_EventoZeekGPSDescripcion { get; set; } = string.Empty;

    /// <summary>
    /// Voltaje de batería externa
    /// </summary>
    public double GPS_VoltajeBateriaExterna { get; set; }

    /// <summary>
    /// Voltaje de batería interna
    /// </summary>
    public double GPS_VoltajeBateriaInterna { get; set; }

    /// <summary>
    /// Nivel de señal RSSI
    /// </summary>
    public int GPS_RSSI { get; set; }

    /// <summary>
    /// Descripción del nivel de recepción
    /// </summary>
    public string GPS_NivelRecepcion { get; set; } = string.Empty;

    /// <summary>
    /// Horómetro del vehículo
    /// </summary>
    public double GPS_Horometro { get; set; }

    /// <summary>
    /// Odómetro del vehículo
    /// </summary>
    public double GPS_Odometro { get; set; }

    /// <summary>
    /// HDOP (Dilución de precisión horizontal)
    /// </summary>
    public double GPS_HDOP { get; set; }

    /// <summary>
    /// IP de origen del reporte
    /// </summary>
    public string IP { get; set; } = string.Empty;

    /// <summary>
    /// Puerto de origen del reporte
    /// </summary>
    public int Puerto { get; set; }

    /// <summary>
    /// Fecha y hora de recepción del reporte
    /// </summary>
    public DateTime FechaHoraRecepcion { get; set; }

    /// <summary>
    /// Trama original en hexadecimal
    /// </summary>
    public string TramaHex { get; set; } = string.Empty;

    /// <summary>
    /// Entrada digital 1
    /// </summary>
    public bool GPS_EntradaDigital1 { get; set; }

    /// <summary>
    /// Entrada digital 2
    /// </summary>
    public bool GPS_EntradaDigital2 { get; set; }

    /// <summary>
    /// Entrada digital 3
    /// </summary>
    public bool GPS_EntradaDigital3 { get; set; }

    /// <summary>
    /// Entrada digital 4
    /// </summary>
    public bool GPS_EntradaDigital4 { get; set; }

    /// <summary>
    /// Salida digital 1
    /// </summary>
    public bool GPS_SalidaDigital1 { get; set; }

    /// <summary>
    /// Salida digital 2
    /// </summary>
    public bool GPS_SalidaDigital2 { get; set; }

    /// <summary>
    /// Entrada analógica 1
    /// </summary>
    public double GPS_EntradaAnalogica1 { get; set; }

    /// <summary>
    /// Entrada analógica 2
    /// </summary>
    public double GPS_EntradaAnalogica2 { get; set; }

    /// <summary>
    /// Nivel de combustible
    /// </summary>
    public double GPS_NivelCombustible { get; set; }

    /// <summary>
    /// Temperatura
    /// </summary>
    public double GPS_Temperatura { get; set; }

    /// <summary>
    /// Datos adicionales específicos del dispositivo
    /// </summary>
    [BsonExtraElements]
    public BsonDocument? AdditionalData { get; set; }
}

/// <summary>
/// Resultado de múltiples reportes
/// </summary>
public class MultipleReportsResult
{
    public bool Multiple { get; set; } = true;
    public List<GpsReport> Ubicaciones { get; set; } = new();
}

/// <summary>
/// Resultado del parsing
/// </summary>
public class ParseResult
{
    public GpsReport? Json { get; set; }
    public MultipleReportsResult? MultipleReports { get; set; }
    public byte[]? Response { get; set; }
    public bool Success { get; set; }
    public string? Error { get; set; }
}
