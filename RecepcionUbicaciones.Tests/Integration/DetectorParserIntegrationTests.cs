using Microsoft.Extensions.Logging.Abstractions;
using RecepcionUbicaciones.Models;
using RecepcionUbicaciones.Services;
using Xunit;

namespace RecepcionUbicaciones.Tests.Integration;

/// <summary>
/// Tests de integración que prueban el flujo completo de detección + parsing
/// </summary>
public class DetectorParserIntegrationTests
{
    private readonly DetectorService _detectorService;
    private readonly ParserService _parserService;

    public DetectorParserIntegrationTests()
    {
        _detectorService = new DetectorService(NullLogger<DetectorService>.Instance);
        _parserService = new ParserService(NullLogger<ParserService>.Instance);
    }

    #region Suntech Integration Tests

    [Fact]
    public void DetectAndParse_ST300STT_FullFlow()
    {
        // Arrange
        var tramaString = TestTramas.Suntech.ST300_STT;
        var trama = System.Text.Encoding.ASCII.GetBytes(tramaString);
        var ip = "192.168.1.100";
        var puerto = 2018;

        // Act - Detect
        var detected = _detectorService.Detect(trama, "UDP");
        
        // Assert - Detection
        Assert.NotNull(detected);
        Assert.True(detected.Detected);
        Assert.Equal(DeviceTypes.ST300, detected.DeviceType);

        // Act - Parse
        var result = _parserService.Parse(trama, ip, puerto, detected.DeviceType);

        // Assert - Parse
        Assert.NotNull(result);
        Assert.True(result.Success, $"Parse failed: {result.Error}");
        Assert.NotNull(result.Json);
        
        // Verificar datos parseados
        Assert.False(string.IsNullOrEmpty(result.Json.GPS_ID));
        Assert.NotEqual(0, result.Json.GPS_Latitud);
        Assert.NotEqual(0, result.Json.GPS_Longitud);
    }

    [Fact]
    public void DetectAndParse_SA200_FullFlow()
    {
        // Arrange
        var tramaString = TestTramas.Suntech.SA200_STT;
        var trama = System.Text.Encoding.ASCII.GetBytes(tramaString);

        // Act
        var detected = _detectorService.Detect(trama, "UDP");
        
        // Assert Detection
        Assert.NotNull(detected);
        Assert.Equal(DeviceTypes.SA200, detected.DeviceType);

        // Act - Parse
        var result = _parserService.Parse(trama, "192.168.1.100", 2018, detected.DeviceType);

        // Assert Parse
        Assert.NotNull(result);
        Assert.True(result.Success, $"Parse failed: {result.Error}");
    }

    #endregion

    #region Queclink Integration Tests

    [Fact]
    public void DetectAndParse_GV300_FullFlow()
    {
        // Arrange
        var tramaString = TestTramas.Queclink.GV300_FRI;
        var trama = System.Text.Encoding.ASCII.GetBytes(tramaString);

        // Act
        var detected = _detectorService.Detect(trama, "UDP");
        
        // Assert
        Assert.NotNull(detected);
        Assert.Equal(DeviceTypes.GV300, detected.DeviceType);

        // Act - Parse
        var result = _parserService.Parse(trama, "192.168.1.100", 2018, detected.DeviceType);

        // Assert
        Assert.NotNull(result);
    }

    #endregion

    #region Dynamic Trama Generation Tests

    [Theory]
    [InlineData("205550001", 19.4326, -99.1332, 0.0, 0.0)]
    [InlineData("205550002", 20.6597, -103.3496, 60.0, 90.0)]
    [InlineData("205550003", 25.6866, -100.3161, 120.0, 180.0)]
    [InlineData("205550004", -34.6037, -58.3816, 80.0, 270.0)]
    public void DetectAndParse_ST300_DynamicTramas(string deviceId, double lat, double lon, double speed, double course)
    {
        // Arrange
        var tramaString = TestHelpers.GenerateST300STT(deviceId, lat, lon, speed, course);
        var trama = System.Text.Encoding.ASCII.GetBytes(tramaString);

        // Act
        var detected = _detectorService.Detect(trama, "UDP");
        var result = _parserService.Parse(trama, "192.168.1.100", 2018, detected?.DeviceType ?? "");

        // Assert
        Assert.NotNull(detected);
        Assert.Equal(DeviceTypes.ST300, detected.DeviceType);
        Assert.NotNull(result);
        Assert.True(result.Success, $"Parse failed for device {deviceId}: {result.Error}");
    }

    #endregion

    #region Error Handling Integration Tests

    [Fact]
    public void Detect_EmptyTrama_ReturnsNull()
    {
        // Arrange
        var trama = System.Text.Encoding.ASCII.GetBytes("");

        // Act
        var detected = _detectorService.Detect(trama, "UDP");

        // Assert
        Assert.Null(detected);
    }

    [Fact]
    public void DetectAndParse_UnknownTrama_HandlesGracefully()
    {
        // Arrange - Datos aleatorios que no corresponden a ningún protocolo
        var trama = System.Text.Encoding.ASCII.GetBytes(TestTramas.Invalid.Random);

        // Act
        var detected = _detectorService.Detect(trama, "UDP");

        // Assert - Ningún detector debería reconocer datos aleatorios
        Assert.Null(detected);
    }

    [Fact]
    public void DetectAndParse_CorruptedTrama_HandlesGracefully()
    {
        // Arrange - Trama Suntech corrupta
        var trama = System.Text.Encoding.ASCII.GetBytes(TestTramas.Invalid.Corrupted);

        // Act
        var detected = _detectorService.Detect(trama, "UDP");
        
        if (detected != null)
        {
            // Si algún detector reconoce la trama, el parser debe manejar el error
            var result = _parserService.Parse(trama, "192.168.1.100", 2018, detected.DeviceType);
            Assert.NotNull(result);
            // El parser puede fallar con Success=false o retornar datos parciales
        }
        else
        {
            // Si ningún detector reconoce la trama, también es comportamiento válido
            Assert.True(true);
        }
    }

    #endregion
}
