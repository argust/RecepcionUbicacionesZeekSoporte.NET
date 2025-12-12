using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using RecepcionUbicaciones.Models;
using RecepcionUbicaciones.Services;
using Xunit;

namespace RecepcionUbicaciones.Tests.Parsers;

/// <summary>
/// Tests para los parsers UDP de Suntech
/// Nota: Estos tests están preparados para cuando los parsers estén completamente implementados.
/// Los tests marcados con [Fact(Skip = "...")] están pendientes de implementación del parser.
/// </summary>
public class SuntechUdpParserTests
{
    private readonly ParserService _parserService;

    public SuntechUdpParserTests()
    {
        var logger = NullLogger<ParserService>.Instance;
        _parserService = new ParserService(logger);
    }

    #region ST300 Parser Tests - Básicos

    [Fact]
    public void Parse_ST300STT_ValidTrama_ReturnsResult()
    {
        // Arrange
        var trama = System.Text.Encoding.ASCII.GetBytes(TestTramas.Suntech.ST300_STT);
        var ip = "192.168.1.100";
        var puerto = 2018;

        // Act
        var result = _parserService.Parse(trama, ip, puerto, DeviceTypes.ST300);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.NotNull(result.Json);
        
        // Verificar que se parsean campos básicos
        Assert.False(string.IsNullOrEmpty(result.Json.GPS_ID));
        Assert.Equal(ip, result.Json.IP);
        Assert.Equal(puerto, result.Json.Puerto);
    }

    [Fact]
    public void Parse_ST300STT_ValidTrama_ParsesCoordinates()
    {
        // Arrange
        var trama = System.Text.Encoding.ASCII.GetBytes(TestTramas.Suntech.ST300_STT);

        // Act
        var result = _parserService.Parse(trama, "192.168.1.100", 2018, DeviceTypes.ST300);

        // Assert
        Assert.NotNull(result?.Json);
        // Verificar que hay coordenadas (el parser las extrae del índice 7 y 8)
        Assert.True(result.Json.GPS_Latitud != 0 || result.Json.GPS_Longitud != 0, 
            "Las coordenadas no deben ser ambas cero");
    }

    [Fact]
    public void Parse_ST300STT_ValidTrama_ParsesDateTime()
    {
        // Arrange
        var trama = System.Text.Encoding.ASCII.GetBytes(TestTramas.Suntech.ST300_STT);

        // Act
        var result = _parserService.Parse(trama, "192.168.1.100", 2018, DeviceTypes.ST300);

        // Assert
        Assert.NotNull(result?.Json);
        Assert.True(result.Json.GPS_FechaHora != default, "La fecha debe estar parseada");
    }

    #endregion

    #region SA200 Parser Tests

    [Fact]
    public void Parse_SA200_ValidTrama_ReturnsResult()
    {
        // Arrange
        var trama = System.Text.Encoding.ASCII.GetBytes(TestTramas.Suntech.SA200_STT);

        // Act
        var result = _parserService.Parse(trama, "192.168.1.100", 2018, DeviceTypes.SA200);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.NotNull(result.Json);
    }

    #endregion

    #region Error Handling Tests

    [Fact]
    public void Parse_NullTrama_HandlesGracefully()
    {
        // Act
        var result = _parserService.Parse(null!, "192.168.1.100", 2018, DeviceTypes.ST300);

        // Assert - Debe manejar el error sin lanzar excepción
        // Puede retornar null o un resultado con Success=false
        if (result != null)
        {
            Assert.False(result.Success);
        }
    }

    [Fact]
    public void Parse_UnknownDeviceType_ReturnsNull()
    {
        // Arrange
        var trama = System.Text.Encoding.ASCII.GetBytes(TestTramas.Suntech.ST300_STT);

        // Act
        var result = _parserService.Parse(trama, "192.168.1.100", 2018, "UnknownDevice");

        // Assert - Para un tipo de dispositivo desconocido, debe retornar null
        Assert.Null(result);
    }

    #endregion

    #region Tests de implementación completa

    [Fact]
    public void Parse_ST300EMG_ValidTrama_ReturnsEmergencyEvent()
    {
        // El parser debe soportar GPS_TipoDeTrama con el header de la trama
        var trama = System.Text.Encoding.ASCII.GetBytes(TestTramas.Suntech.ST300_EMG);
        var result = _parserService.Parse(trama, "192.168.1.100", 2018, DeviceTypes.ST300);
        Assert.NotNull(result?.Json);
        Assert.Contains("EMG", result.Json.GPS_TipoDeTrama);
    }

    [Fact]
    public void Parse_ST300_AppendsStSuffix()
    {
        // El parser original agrega "st" al final del GPS_ID
        var trama = System.Text.Encoding.ASCII.GetBytes(TestTramas.Suntech.ST300_STT);
        var result = _parserService.Parse(trama, "192.168.1.100", 2018, DeviceTypes.ST300);
        Assert.NotNull(result?.Json);
        Assert.EndsWith("st", result.Json.GPS_ID);
    }

    [Fact]
    public void Parse_ST300_SetsGpsMarca()
    {
        var trama = System.Text.Encoding.ASCII.GetBytes(TestTramas.Suntech.ST300_STT);
        var result = _parserService.Parse(trama, "192.168.1.100", 2018, DeviceTypes.ST300);
        Assert.Equal("Suntech", result?.Json?.GPS_Marca);
    }

    #endregion
}
