namespace RecepcionUbicaciones.Parsers.TCP;

using RecepcionUbicaciones.Models;
using RecepcionUbicaciones.ParserTools;

/// <summary>
/// Parser Teltonika TCP - equivalente a Parsers/TCP/TeltonikaTCP.js
/// </summary>
public class TeltonikaTcpParser : BaseParser
{
    public override string DeviceType => DeviceTypes.Teltonika;

    public override ParseResult? Parse(byte[] trama, string ip, int puerto)
    {
        try
        {
            var hexString = ToHexString(trama);
            
            // Verificar si es handshake IMEI
            if (hexString.StartsWith("000F"))
            {
                // Es handshake, extraer IMEI y responder con ACK
                var imeiLength = Convert.ToInt32(hexString.Substring(0, 4), 16);
                var imeiHex = hexString.Substring(4, imeiLength * 2);
                var imei = Funciones.HexToASCII(imeiHex);
                
                return new ParseResult
                {
                    Success = true,
                    Response = new byte[] { 0x01 } // ACK
                };
            }
            
            var report = CreateBaseReport("", "Teltonika");
            
            // Formato TCP Teltonika: 00000000 + Length(4) + Codec(1) + NumData(1) + AVL Data + NumData(1) + CRC(4)
            int index = 0;
            
            // Preamble (4 bytes de ceros)
            index += 8;
            
            // Data Length (4 bytes)
            var dataLength = Convert.ToInt32(hexString.Substring(index, 8), 16);
            index += 8;
            
            // Codec ID (1 byte)
            var codecId = hexString.Substring(index, 2);
            index += 2;
            
            // Number of Data (1 byte)
            var numberOfData = Convert.ToInt32(hexString.Substring(index, 2), 16);
            index += 2;
            
            var reports = new List<GpsReport>();
            
            for (int i = 0; i < numberOfData && index < hexString.Length - 8; i++)
            {
                var avlReport = CreateBaseReport("", "Teltonika");
                
                // Timestamp (8 bytes)
                if (index + 16 > hexString.Length) break;
                var timestampHex = hexString.Substring(index, 16);
                var timestamp = Convert.ToInt64(timestampHex, 16);
                avlReport.GPS_FechaHora = DateTimeOffset.FromUnixTimeMilliseconds(timestamp).UtcDateTime;
                index += 16;
                
                // Priority (1 byte)
                index += 2;
                
                // Longitude (4 bytes)
                if (index + 8 > hexString.Length) break;
                var lonHex = hexString.Substring(index, 8);
                var lonRaw = unchecked((int)Convert.ToUInt32(lonHex, 16));
                avlReport.GPS_Longitud = lonRaw / 10000000.0;
                index += 8;
                
                // Latitude (4 bytes)
                if (index + 8 > hexString.Length) break;
                var latHex = hexString.Substring(index, 8);
                var latRaw = unchecked((int)Convert.ToUInt32(latHex, 16));
                avlReport.GPS_Latitud = latRaw / 10000000.0;
                index += 8;
                
                // Altitude (2 bytes)
                if (index + 4 > hexString.Length) break;
                var altHex = hexString.Substring(index, 4);
                avlReport.GPS_Altitud = Convert.ToInt32(altHex, 16);
                index += 4;
                
                // Angle (2 bytes)
                if (index + 4 > hexString.Length) break;
                var angleHex = hexString.Substring(index, 4);
                avlReport.GPS_Rumbo = Convert.ToInt32(angleHex, 16);
                index += 4;
                
                // Satellites (1 byte)
                if (index + 2 > hexString.Length) break;
                avlReport.GPS_Satelites = Convert.ToInt32(hexString.Substring(index, 2), 16);
                index += 2;
                
                // Speed (2 bytes)
                if (index + 4 > hexString.Length) break;
                var speedHex = hexString.Substring(index, 4);
                avlReport.GPS_Velocidad = Convert.ToInt32(speedHex, 16);
                index += 4;
                
                // IO Events (variable length - skip for basic parsing)
                // Event IO ID (1 or 2 bytes depending on codec)
                if (codecId == "08")
                {
                    index += 2; // 1 byte event IO ID
                    // Total IO elements (1 byte)
                    if (index + 2 > hexString.Length) break;
                    var totalIO = Convert.ToInt32(hexString.Substring(index, 2), 16);
                    index += 2;
                    
                    // Skip IO elements (simplified)
                    // 1-byte values
                    if (index + 2 > hexString.Length) break;
                    var io1Count = Convert.ToInt32(hexString.Substring(index, 2), 16);
                    index += 2;
                    index += io1Count * 4; // ID(1) + Value(1) for each
                    
                    // 2-byte values
                    if (index + 2 > hexString.Length) break;
                    var io2Count = Convert.ToInt32(hexString.Substring(index, 2), 16);
                    index += 2;
                    index += io2Count * 6; // ID(1) + Value(2) for each
                    
                    // 4-byte values
                    if (index + 2 > hexString.Length) break;
                    var io4Count = Convert.ToInt32(hexString.Substring(index, 2), 16);
                    index += 2;
                    index += io4Count * 10; // ID(1) + Value(4) for each
                    
                    // 8-byte values
                    if (index + 2 > hexString.Length) break;
                    var io8Count = Convert.ToInt32(hexString.Substring(index, 2), 16);
                    index += 2;
                    index += io8Count * 18; // ID(1) + Value(8) for each
                }
                
                avlReport.GPS_Tipo = "Teltonika";
                avlReport.GPS_Estado = avlReport.GPS_Satelites > 3 ? "Fix" : "No Fix";
                avlReport.TramaHex = hexString;
                
                reports.Add(avlReport);
            }
            
            // Construir respuesta ACK
            var ackResponse = new byte[] { 0x00, 0x00, 0x00, (byte)numberOfData };
            
            if (reports.Count == 1)
            {
                return new ParseResult
                {
                    Json = reports[0],
                    Success = true,
                    Response = ackResponse
                };
            }
            else if (reports.Count > 1)
            {
                return new ParseResult
                {
                    MultipleReports = new MultipleReportsResult
                    {
                        Multiple = true,
                        Ubicaciones = reports
                    },
                    Success = true,
                    Response = ackResponse
                };
            }
            
            return new ParseResult
            {
                Success = false,
                Error = "No se pudieron parsear reportes"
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
/// Parser Teltonika Legacy TCP - equivalente a Parsers/TCP/TeltonikaTCP_Legacy.js
/// </summary>
public class TeltonikaLegacyTcpParser : TeltonikaTcpParser
{
    public override string DeviceType => DeviceTypes.TeltonikaLegacy;
}
