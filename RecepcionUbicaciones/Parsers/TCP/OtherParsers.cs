namespace RecepcionUbicaciones.Parsers.TCP;

using RecepcionUbicaciones.Models;
using RecepcionUbicaciones.ParserTools;

/// <summary>
/// Parser Ruptela TCP - equivalente a Parsers/TCP/RuptelaTCP.js
/// </summary>
public class RuptelaTcpParser : BaseParser
{
    public override string DeviceType => DeviceTypes.Ruptela;

    public override ParseResult? Parse(byte[] trama, string ip, int puerto)
    {
        var udpParser = new UDP.RuptelaUdpParser();
        return udpParser.Parse(trama, ip, puerto);
    }
}

/// <summary>
/// Parser Concox TCP - equivalente a Parsers/TCP/ConcoxTCP.js
/// </summary>
public class ConcoxTcpParser : BaseParser
{
    public override string DeviceType => DeviceTypes.Concox;

    public override ParseResult? Parse(byte[] trama, string ip, int puerto)
    {
        try
        {
            var hexString = ToHexString(trama);
            var report = CreateBaseReport("", "Concox");
            
            // Formato Concox: 7878 + Length + Protocol + Data + Serial + CRC + 0D0A
            // o 7979 + Length(2 bytes) + Protocol + Data + Serial + CRC + 0D0A
            
            int index = 0;
            bool isLongPacket = hexString.StartsWith("7979");
            
            // Start bit
            index += 4;
            
            // Packet length
            if (isLongPacket)
            {
                index += 4;
            }
            else
            {
                index += 2;
            }
            
            // Protocol number
            var protocolNumber = hexString.Substring(index, 2);
            index += 2;
            
            // Handle based on protocol
            switch (protocolNumber)
            {
                case "01": // Login packet
                    // IMEI (8 bytes)
                    report.GPS_ID = hexString.Substring(index, 16);
                    // Respond with login ACK
                    return new ParseResult
                    {
                        Json = report,
                        Success = true,
                        Response = BuildConcoxResponse(protocolNumber, hexString)
                    };
                    
                case "12": // Location data
                case "22": // Location data (alarm)
                    // Date/Time (6 bytes)
                    var year = 2000 + Convert.ToInt32(hexString.Substring(index, 2), 16);
                    index += 2;
                    var month = Convert.ToInt32(hexString.Substring(index, 2), 16);
                    index += 2;
                    var day = Convert.ToInt32(hexString.Substring(index, 2), 16);
                    index += 2;
                    var hour = Convert.ToInt32(hexString.Substring(index, 2), 16);
                    index += 2;
                    var minute = Convert.ToInt32(hexString.Substring(index, 2), 16);
                    index += 2;
                    var second = Convert.ToInt32(hexString.Substring(index, 2), 16);
                    index += 2;
                    
                    report.GPS_FechaHora = new DateTime(year, month, day, hour, minute, second, DateTimeKind.Utc);
                    
                    // GPS Info Length + Satellites
                    var gpsInfo = hexString.Substring(index, 2);
                    report.GPS_Satelites = Convert.ToInt32(gpsInfo, 16) & 0x0F;
                    index += 2;
                    
                    // Latitude (4 bytes)
                    var latHex = hexString.Substring(index, 8);
                    report.GPS_Latitud = Convert.ToInt32(latHex, 16) / 1800000.0;
                    index += 8;
                    
                    // Longitude (4 bytes)
                    var lonHex = hexString.Substring(index, 8);
                    report.GPS_Longitud = Convert.ToInt32(lonHex, 16) / 1800000.0;
                    index += 8;
                    
                    // Speed (1 byte)
                    report.GPS_Velocidad = Convert.ToInt32(hexString.Substring(index, 2), 16);
                    index += 2;
                    
                    // Course + Status (2 bytes)
                    var courseStatus = Convert.ToInt32(hexString.Substring(index, 4), 16);
                    report.GPS_Rumbo = courseStatus & 0x03FF;
                    
                    // Determine hemisphere from bits
                    var latSouth = (courseStatus & 0x0400) != 0;
                    var lonWest = (courseStatus & 0x0800) != 0;
                    if (latSouth) report.GPS_Latitud *= -1;
                    if (lonWest) report.GPS_Longitud *= -1;
                    
                    report.GPS_Estado = report.GPS_Satelites > 3 ? "Fix" : "No Fix";
                    break;
                    
                case "13": // Status packet
                case "23": // Heartbeat
                    // Just acknowledge
                    return new ParseResult
                    {
                        Success = true,
                        Response = BuildConcoxResponse(protocolNumber, hexString)
                    };
            }
            
            report.GPS_Tipo = "Concox";
            report.TramaHex = hexString;

            return new ParseResult
            {
                Json = report,
                Success = true,
                Response = BuildConcoxResponse(protocolNumber, hexString)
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
    
    private static byte[] BuildConcoxResponse(string protocolNumber, string originalHex)
    {
        // Respuesta básica Concox: 7878 05 [Protocol] [Serial] [CRC] 0D0A
        var serial = originalHex.Length >= 8 ? originalHex.Substring(originalHex.Length - 12, 4) : "0001";
        var response = $"787805{protocolNumber}{serial}";
        
        // Calcular CRC (simplificado)
        var crc = CalculateCRC(response.Substring(4));
        response += crc.ToString("X4") + "0D0A";
        
        return Funciones.HexStringToBytes(response);
    }
    
    private static ushort CalculateCRC(string data)
    {
        ushort crc = 0xFFFF;
        var bytes = Funciones.HexStringToBytes(data);
        
        foreach (var b in bytes)
        {
            crc ^= b;
            for (int i = 0; i < 8; i++)
            {
                if ((crc & 1) != 0)
                    crc = (ushort)((crc >> 1) ^ 0xA001);
                else
                    crc >>= 1;
            }
        }
        return crc;
    }
}

/// <summary>
/// Parser Meitrack TCP - equivalente a Parsers/TCP/MeitrackTCP.js
/// </summary>
public class MeitrackTcpParser : BaseParser
{
    public override string DeviceType => DeviceTypes.Meitrack;

    public override ParseResult? Parse(byte[] trama, string ip, int puerto)
    {
        try
        {
            var asciiString = ToAsciiString(trama);
            var report = CreateBaseReport("", "Meitrack");
            
            // Formato: $$<DataLength><IMEI>,<Command>,<EventCode>,<Lat>,<Lon>,...*<Checksum>\r\n
            if (!asciiString.StartsWith("$$"))
            {
                return new ParseResult { Success = false, Error = "Formato inválido" };
            }
            
            // Remover $$ y checksum
            var dataStart = asciiString.IndexOf(',');
            var dataEnd = asciiString.LastIndexOf('*');
            if (dataStart == -1 || dataEnd == -1)
            {
                return new ParseResult { Success = false, Error = "Formato inválido" };
            }
            
            var data = asciiString.Substring(dataStart + 1, dataEnd - dataStart - 1);
            var parts = data.Split(',');
            
            if (parts.Length < 10)
            {
                return new ParseResult { Success = false, Error = "Trama incompleta" };
            }
            
            int index = 0;
            
            // IMEI
            report.GPS_ID = parts[index++].Trim();
            
            // Command
            var command = parts[index++];
            
            // Event Code
            if (int.TryParse(parts[index++], out var eventCode))
            {
                report.GPS_CodigoEvento = eventCode;
            }
            
            // Latitude
            if (double.TryParse(parts[index++], System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var lat))
            {
                report.GPS_Latitud = lat;
            }
            
            // Longitude
            if (double.TryParse(parts[index++], System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var lon))
            {
                report.GPS_Longitud = lon;
            }
            
            // DateTime (YYMMDDHHMMSS)
            var dateTime = parts[index++];
            if (dateTime.Length >= 12)
            {
                var year = 2000 + int.Parse(dateTime.Substring(0, 2));
                var month = int.Parse(dateTime.Substring(2, 2));
                var day = int.Parse(dateTime.Substring(4, 2));
                var hour = int.Parse(dateTime.Substring(6, 2));
                var minute = int.Parse(dateTime.Substring(8, 2));
                var second = int.Parse(dateTime.Substring(10, 2));
                report.GPS_FechaHora = new DateTime(year, month, day, hour, minute, second, DateTimeKind.Utc);
            }
            
            // Fix Status
            report.GPS_Estado = parts[index++] == "A" ? "Fix" : "No Fix";
            
            // Satellites
            if (int.TryParse(parts[index++], out var sats))
            {
                report.GPS_Satelites = sats;
            }
            
            // GSM Signal
            if (int.TryParse(parts[index++], out var rssi))
            {
                report.GPS_RSSI = Funciones.CSQTodBm(rssi);
            }
            
            // Speed
            if (index < parts.Length && double.TryParse(parts[index++],
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var speed))
            {
                report.GPS_Velocidad = speed;
            }
            
            // Heading
            if (index < parts.Length && double.TryParse(parts[index++],
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var heading))
            {
                report.GPS_Rumbo = heading;
            }
            
            report.GPS_Tipo = "Meitrack";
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
}

/// <summary>
/// Parser Cellotraductor TCP - equivalente a Parsers/TCP/CellotraductorTCP.js
/// </summary>
public class CellotraductorTcpParser : BaseParser
{
    public override string DeviceType => DeviceTypes.CelloTraductor;

    public override ParseResult? Parse(byte[] trama, string ip, int puerto)
    {
        try
        {
            var hexString = ToHexString(trama);
            var report = CreateBaseReport("", "Cellocator");
            
            // Formato Cellocator binario
            // MC + MCGP Generic + Unit ID + ...
            
            int index = 0;
            
            // Header (4 bytes - "MCGP")
            index += 8;
            
            // Unit ID (4 bytes)
            var unitIdHex = hexString.Substring(index, 8);
            report.GPS_ID = Convert.ToInt32(Funciones.LittleEndianToBigEndian(unitIdHex), 16).ToString();
            index += 8;
            
            // Communication Control (2 bytes)
            index += 4;
            
            // Message Numerator (1 byte)
            index += 2;
            
            // Hardware Version (1 byte)
            index += 2;
            
            // Software Version (1 byte)
            index += 2;
            
            // Protocol Version (1 byte)
            index += 2;
            
            // Status (1 byte)
            index += 2;
            
            // Mode1 (1 byte)
            var mode1 = Convert.ToInt32(hexString.Substring(index, 2), 16);
            report.GPS_Ignicion = (mode1 & 0x20) != 0;
            index += 2;
            
            // Mode2 (1 byte)
            index += 2;
            
            // Current GSM Operator (4 bytes)
            index += 8;
            
            // Transmission Reason (1 byte)
            index += 2;
            
            // Transmission Reason Specific Data (1 byte)
            index += 2;
            
            // Data Validity (2 bytes)
            index += 4;
            
            // Number of Satellites (1 byte)
            report.GPS_Satelites = Convert.ToInt32(hexString.Substring(index, 2), 16);
            index += 2;
            
            // Longitude (4 bytes - signed, little endian)
            var lonHex = Funciones.LittleEndianToBigEndian(hexString.Substring(index, 8));
            var lonRaw = unchecked((int)Convert.ToUInt32(lonHex, 16));
            report.GPS_Longitud = lonRaw / 10000000.0;
            index += 8;
            
            // Latitude (4 bytes - signed, little endian)
            var latHex = Funciones.LittleEndianToBigEndian(hexString.Substring(index, 8));
            var latRaw = unchecked((int)Convert.ToUInt32(latHex, 16));
            report.GPS_Latitud = latRaw / 10000000.0;
            index += 8;
            
            // Altitude (4 bytes - little endian)
            var altHex = Funciones.LittleEndianToBigEndian(hexString.Substring(index, 8));
            report.GPS_Altitud = Convert.ToInt32(altHex, 16) / 100.0;
            index += 8;
            
            // Ground Speed (4 bytes - little endian)
            var speedHex = Funciones.LittleEndianToBigEndian(hexString.Substring(index, 8));
            report.GPS_Velocidad = Convert.ToInt32(speedHex, 16) / 100.0 * 3.6; // cm/s to km/h
            index += 8;
            
            // Heading (2 bytes - little endian)
            var headingHex = Funciones.LittleEndianToBigEndian(hexString.Substring(index, 4));
            report.GPS_Rumbo = Convert.ToInt32(headingHex, 16) / 100.0;
            index += 4;
            
            report.GPS_Tipo = "Cellocator";
            report.GPS_Estado = report.GPS_Satelites > 3 ? "Fix" : "No Fix";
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
