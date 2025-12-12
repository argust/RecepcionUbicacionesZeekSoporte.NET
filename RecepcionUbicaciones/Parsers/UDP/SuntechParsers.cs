namespace RecepcionUbicaciones.Parsers.UDP;

using RecepcionUbicaciones.Models;
using RecepcionUbicaciones.ParserTools;

/// <summary>
/// Parser base para dispositivos Suntech UDP
/// Equivalente a Parsers/UDP/SA200UDP.js, ST300UDP.js, etc.
/// </summary>
public class SuntechUdpParser : BaseParser
{
    private readonly string _deviceType;

    public override string DeviceType => _deviceType;

    public SuntechUdpParser(string deviceType)
    {
        _deviceType = deviceType;
    }

    public override ParseResult? Parse(byte[] trama, string ip, int puerto)
    {
        try
        {
            if (trama == null || trama.Length == 0)
            {
                return new ParseResult { Success = false, Error = "Trama vacía o nula" };
            }
            
            var asciiString = ToAsciiString(trama);
            var parts = asciiString.Split(';');
            
            if (parts.Length < 10)
            {
                return new ParseResult { Success = false, Error = "Trama incompleta" };
            }

            var report = CreateBaseReport("", _deviceType);
            report.GPS_Marca = "Suntech";
            report.ProtocoloComunicacion = "UDP";
            report.IP = ip;
            report.Puerto = puerto;
            report.FechaHoraRecepcion = DateTime.UtcNow;
            
            // Formato típico Suntech: ST300STT;123456789012345;01;010;20231211;12:30:00;...
            int index = 0;
            
            // Header (ST300STT, SA200STT, etc.)
            var header = parts[index++];
            report.GPS_TipoDeTrama = header;
            report.GPS_Tipo = header.Length >= 5 ? header.Substring(0, 5) : header;
            
            // Device ID - Se agrega "st" al final como en el original
            report.GPS_ID = parts[index++] + "st";
            
            // Modelo (Software Version)
            var modelo = parts[index++];
            report.GPS_Modelo = GetModeloSuntech(modelo);
            
            // Report Count (Firmware)
            index++;
            
            // Date (YYYYMMDD)
            var dateStr = parts[index++];
            
            // Time (HH:MM:SS)
            var timeStr = parts[index++];
            
            // Parse DateTime
            if (dateStr.Length >= 8 && timeStr.Length >= 8)
            {
                try
                {
                    var year = int.Parse(dateStr.Substring(0, 4));
                    var month = int.Parse(dateStr.Substring(4, 2));
                    var day = int.Parse(dateStr.Substring(6, 2));
                    var timeParts = timeStr.Split(':');
                    var hour = int.Parse(timeParts[0]);
                    var minute = int.Parse(timeParts[1]);
                    var second = int.Parse(timeParts[2]);
                    report.GPS_FechaHora = new DateTime(year, month, day, hour, minute, second, DateTimeKind.Utc);
                }
                catch { /* Ignorar errores de fecha */ }
            }
            
            // Cell ID (skip) - RadiobaseID
            index++;
            
            // Latitude
            if (index < parts.Length && double.TryParse(parts[index++], System.Globalization.NumberStyles.Any, 
                System.Globalization.CultureInfo.InvariantCulture, out var lat))
            {
                report.GPS_Latitud = lat;
            }
            
            // Longitude
            if (index < parts.Length && double.TryParse(parts[index++], System.Globalization.NumberStyles.Any, 
                System.Globalization.CultureInfo.InvariantCulture, out var lon))
            {
                report.GPS_Longitud = lon;
            }
            
            // Speed
            if (index < parts.Length && double.TryParse(parts[index++], 
                System.Globalization.NumberStyles.Any, 
                System.Globalization.CultureInfo.InvariantCulture, out var speed))
            {
                report.GPS_Velocidad = speed;
            }
            
            // Heading/Orientación
            if (index < parts.Length && double.TryParse(parts[index++], 
                System.Globalization.NumberStyles.Any, 
                System.Globalization.CultureInfo.InvariantCulture, out var heading))
            {
                report.GPS_Rumbo = heading;
                report.GPS_Orientacion = heading;
            }
            
            // Satellites
            if (index < parts.Length && int.TryParse(parts[index++], out var sats))
            {
                report.GPS_Satelites = sats;
            }
            
            // Fix Status
            if (index < parts.Length)
            {
                report.GPS_Estado = parts[index++] == "1" ? "Fix" : "No Fix";
            }
            
            // Odómetro
            if (index < parts.Length && double.TryParse(parts[index++], out var odometro))
            {
                report.GPS_Odometro = odometro;
            }
            
            // Voltaje batería vehículo
            if (index < parts.Length && double.TryParse(parts[index++], 
                System.Globalization.NumberStyles.Any, 
                System.Globalization.CultureInfo.InvariantCulture, out var voltaje))
            {
                report.GPS_VoltajeBateriaExterna = voltaje;
            }
            
            report.TramaHex = ToHexString(trama);
            report.GPS_NivelRecepcion = Funciones.ObtenerNivelRecepcion(report.GPS_RSSI);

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
    
    /// <summary>
    /// Obtiene el modelo Suntech a partir del código
    /// Equivalente a funcionesST.ModeloST()
    /// </summary>
    private static string GetModeloSuntech(string codigo)
    {
        return codigo switch
        {
            "01" or "1" => "ST300A",
            "02" or "2" => "ST300B",
            "03" or "3" => "ST300C",
            "04" or "4" => "ST300D",
            "05" or "5" => "ST300K",
            "06" or "6" => "ST300V",
            "10" => "ST300R",
            "11" => "ST300RA",
            "12" => "ST300RB",
            _ => $"ST300-{codigo}"
        };
    }
}

// Parsers específicos para cada modelo Suntech UDP
public class SA200UdpParser : SuntechUdpParser
{
    public SA200UdpParser() : base(DeviceTypes.SA200) { }
}

public class ST300UdpParser : SuntechUdpParser
{
    public ST300UdpParser() : base(DeviceTypes.ST300) { }
}

public class ST330UdpParser : SuntechUdpParser
{
    public ST330UdpParser() : base(DeviceTypes.ST330) { }
}

public class ST500UdpParser : SuntechUdpParser
{
    public ST500UdpParser() : base(DeviceTypes.ST500) { }
}

public class ST600UdpParser : SuntechUdpParser
{
    public ST600UdpParser() : base(DeviceTypes.ST600) { }
}

public class ST910UdpParser : SuntechUdpParser
{
    public ST910UdpParser() : base(DeviceTypes.ST910) { }
}

public class ST940UdpParser : SuntechUdpParser
{
    public ST940UdpParser() : base(DeviceTypes.ST940) { }
}

public class STUniversalUdpParser : SuntechUdpParser
{
    public STUniversalUdpParser() : base(DeviceTypes.STUniversalUDP) { }
}
