using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using RecepcionUbicaciones.Models;
using RecepcionUbicaciones.Services;
using Xunit;

namespace RecepcionUbicaciones.Tests.Detectors;

/// <summary>
/// Tests para el servicio de detección de dispositivos UDP
/// </summary>
public class UdpDetectorTests
{
    private readonly DetectorService _detectorService;

    public UdpDetectorTests()
    {
        var logger = NullLogger<DetectorService>.Instance;
        _detectorService = new DetectorService(logger);
    }

    #region Suntech UDP Tests

    [Fact]
    public void Detect_ST300STT_ReturnsCorrectDeviceType()
    {
        // Arrange
        var trama = System.Text.Encoding.ASCII.GetBytes(TestTramas.Suntech.ST300_STT);

        // Act
        var result = _detectorService.Detect(trama, "UDP");

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Detected);
        Assert.Equal(DeviceTypes.ST300, result.DeviceType);
        Assert.Equal("UDP", result.Protocol);
    }

    [Fact]
    public void Detect_ST300EMG_ReturnsCorrectDeviceType()
    {
        // Arrange
        var trama = System.Text.Encoding.ASCII.GetBytes(TestTramas.Suntech.ST300_EMG);

        // Act
        var result = _detectorService.Detect(trama, "UDP");

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Detected);
        Assert.Equal(DeviceTypes.ST300, result.DeviceType);
    }

    [Fact]
    public void Detect_ST300ALT_ReturnsCorrectDeviceType()
    {
        // Arrange
        var trama = System.Text.Encoding.ASCII.GetBytes(TestTramas.Suntech.ST300_ALT);

        // Act
        var result = _detectorService.Detect(trama, "UDP");

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Detected);
        Assert.Equal(DeviceTypes.ST300, result.DeviceType);
    }

    [Fact]
    public void Detect_SA200_ReturnsCorrectDeviceType()
    {
        // Arrange
        var trama = System.Text.Encoding.ASCII.GetBytes(TestTramas.Suntech.SA200_STT);

        // Act
        var result = _detectorService.Detect(trama, "UDP");

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Detected);
        Assert.Equal(DeviceTypes.SA200, result.DeviceType);
    }

    #endregion

    #region Queclink UDP Tests

    [Fact]
    public void Detect_GV300_ReturnsCorrectDeviceType()
    {
        // Arrange - Trama Queclink comienza con +RESP:
        var trama = System.Text.Encoding.ASCII.GetBytes(TestTramas.Queclink.GV300_FRI);

        // Act
        var result = _detectorService.Detect(trama, "UDP");

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Detected);
        Assert.Equal(DeviceTypes.GV300, result.DeviceType);
    }

    [Fact]
    public void Detect_GL300_ReturnsCorrectDeviceType()
    {
        // Arrange
        var trama = System.Text.Encoding.ASCII.GetBytes(TestTramas.Queclink.GL300_FRI);

        // Act
        var result = _detectorService.Detect(trama, "UDP");

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Detected);
        Assert.Equal(DeviceTypes.GL300, result.DeviceType);
    }

    #endregion

    #region Invalid Trama Tests

    [Fact]
    public void Detect_EmptyTrama_ReturnsNull()
    {
        // Arrange
        var trama = System.Text.Encoding.ASCII.GetBytes(TestTramas.Invalid.Empty);

        // Act
        var result = _detectorService.Detect(trama, "UDP");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void Detect_NullTrama_HandlesGracefully()
    {
        // Act & Assert - No debe lanzar excepción
        try
        {
            var result = _detectorService.Detect(null!, "UDP");
            // Si no lanza excepción, debe retornar null
            Assert.Null(result);
        }
        catch (ArgumentNullException)
        {
            // También es válido lanzar ArgumentNullException
            Assert.True(true);
        }
    }

    [Fact]
    public void Detect_RandomData_ReturnsNull()
    {
        // Arrange - Datos que no corresponden a ningún protocolo conocido
        var trama = System.Text.Encoding.ASCII.GetBytes(TestTramas.Invalid.Random);

        // Act
        var result = _detectorService.Detect(trama, "UDP");

        // Assert - Ningún detector debería reconocer estos datos
        Assert.Null(result);
    }

    #endregion
}
