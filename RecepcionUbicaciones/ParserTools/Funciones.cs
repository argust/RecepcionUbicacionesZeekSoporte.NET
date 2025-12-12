namespace RecepcionUbicaciones.ParserTools;

/// <summary>
/// Funciones utilitarias para el parsing de tramas GPS
/// Equivalente a ParserTools/Funciones.js
/// </summary>
public static class Funciones
{
    /// <summary>
    /// Obtiene el nivel de recepción basado en RSSI
    /// </summary>
    public static string ObtenerNivelRecepcion(int rssiValue)
    {
        int rssi = Math.Abs(rssiValue);

        return rssi switch
        {
            >= 91 => "Deficiente",
            >= 80 => "Malo",
            >= 69 => "Regular",
            >= 31 => "Muy bueno",
            _ => "Excelente"
        };
    }

    /// <summary>
    /// Convierte CSQ a dBm
    /// </summary>
    public static int CSQTodBm(int csq)
    {
        return -113 + (2 * csq);
    }

    /// <summary>
    /// Convierte voltaje a porcentaje de batería
    /// </summary>
    public static int VoltageToPercentage(double volt)
    {
        return volt switch
        {
            >= 4.2 => 100,
            >= 4.1 and < 4.2 => 85,
            >= 4.0 and < 4.1 => 70,
            >= 3.9 and < 4.0 => 60,
            >= 3.8 and < 3.9 => 50,
            >= 3.7 and < 3.8 => 40,
            >= 3.6 and < 3.7 => 30,
            >= 3.5 and < 3.6 => 20,
            >= 3.4 and < 3.5 => 10,
            >= 3.3 and < 3.4 => 5,
            _ => 0
        };
    }

    /// <summary>
    /// Obtiene el estado de Fix GPS basado en número de satélites
    /// </summary>
    public static string ObtenerGPSFixVirtual(int numeroSatelites)
    {
        return numeroSatelites > 3 ? "Fix" : "Not Fixed";
    }

    /// <summary>
    /// Convierte Little Endian a Big Endian
    /// </summary>
    public static string LittleEndianToBigEndian(string hexString)
    {
        var bytes = Enumerable.Range(0, hexString.Length / 2)
            .Select(i => hexString.Substring(i * 2, 2))
            .Reverse();
        return string.Concat(bytes);
    }

    /// <summary>
    /// Convierte string hexadecimal a array de bytes como strings hex
    /// </summary>
    public static string[] HexStringToHexArray(string hexString)
    {
        if (hexString.Length % 2 != 0)
            return Array.Empty<string>();

        return Enumerable.Range(0, hexString.Length / 2)
            .Select(i => hexString.Substring(i * 2, 2))
            .ToArray();
    }

    /// <summary>
    /// Obtiene una porción del array de hex
    /// </summary>
    public static string[] HexArrayPortion(string[] array, int start, int count, bool isLittleEndian)
    {
        var portion = array.Skip(start).Take(count).ToArray();
        return isLittleEndian ? portion.Reverse().ToArray() : portion;
    }

    /// <summary>
    /// Convierte array de bytes a entero de 32 bits
    /// </summary>
    public static int ByteArrayToInt32(string[] array, int start, int length, bool isSigned, bool isLittleEndian)
    {
        var hex = HexArrayPortion(array, start, length, isLittleEndian);
        return ByteArrayToInt(hex, 0, length, isSigned);
    }

    /// <summary>
    /// Convierte array de bytes a entero
    /// </summary>
    public static int ByteArrayToInt(string[] bytes, int start, int length, bool isSigned)
    {
        var hexString = string.Concat(bytes.Skip(start).Take(length));
        var value = Convert.ToInt32(hexString, 16);

        if (isSigned)
        {
            var binary = HexNumberToBinary(hexString, length * 8);
            if (binary.StartsWith('1'))
            {
                var complementTwo = new string('F', length * 2);
                return -(Convert.ToInt32(complementTwo, 16) - value);
            }
        }

        return value;
    }

    /// <summary>
    /// Convierte número hexadecimal a binario
    /// </summary>
    public static string HexNumberToBinary(string hexNumber, int bits = 0)
    {
        if (bits == 0)
            bits = (hexNumber.Length / 2) * 8;

        var value = Convert.ToInt64(hexNumber, 16);
        return Convert.ToString(value, 2).PadLeft(bits, '0');
    }

    /// <summary>
    /// Convierte hexadecimal a ASCII
    /// </summary>
    public static string HexToASCII(string hexString)
    {
        var bytes = Enumerable.Range(0, hexString.Length / 2)
            .Select(i => Convert.ToByte(hexString.Substring(i * 2, 2), 16))
            .ToArray();
        return System.Text.Encoding.ASCII.GetString(bytes);
    }

    /// <summary>
    /// Rellena con ceros a la izquierda
    /// </summary>
    public static string ZeroFill(int number, int width)
    {
        return number.ToString().PadLeft(width, '0');
    }

    /// <summary>
    /// Convierte bytes a string hexadecimal
    /// </summary>
    public static string BytesToHexString(byte[] bytes)
    {
        return BitConverter.ToString(bytes).Replace("-", "").ToUpper();
    }

    /// <summary>
    /// Convierte string hexadecimal a bytes
    /// </summary>
    public static byte[] HexStringToBytes(string hexString)
    {
        return Enumerable.Range(0, hexString.Length / 2)
            .Select(i => Convert.ToByte(hexString.Substring(i * 2, 2), 16))
            .ToArray();
    }
}
