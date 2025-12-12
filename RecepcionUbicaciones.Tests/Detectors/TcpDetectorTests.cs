using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using RecepcionUbicaciones.Models;
using RecepcionUbicaciones.Services;
using Xunit;

namespace RecepcionUbicaciones.Tests.Detectors;

/// <summary>
/// Tests para el servicio de detección de dispositivos TCP
/// </summary>
public class TcpDetectorTests
{
    private readonly DetectorService _detectorService;

    public TcpDetectorTests()
    {
        var logger = NullLogger<DetectorService>.Instance;
        _detectorService = new DetectorService(logger);
    }

    #region Suntech TCP Tests

    [Fact]
    public void Detect_ST600TCP_ReturnsCorrectDeviceType()
    {
        // Arrange
        var trama = System.Text.Encoding.ASCII.GetBytes(TestTramas.Suntech.ST600_STT);

        // Act
        var result = _detectorService.Detect(trama, "TCP");

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Detected);
        Assert.Equal(DeviceTypes.ST600TCP, result.DeviceType);
        Assert.Equal("TCP", result.Protocol);
    }

    #endregion

    #region Teltonika TCP Tests

    [Fact]
    public void Detect_TeltonikaIMEI_ReturnsCorrectDeviceType()
    {
        // Arrange - El formato de IMEI Teltonika empieza con 00 0F (longitud) seguido del IMEI en ASCII
        var tramaHex = TestTramas.Teltonika.Teltonika_IMEI;
        var trama = HexStringToByteArray(tramaHex);

        // Act
        var result = _detectorService.Detect(trama, "TCP");

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Detected);
        Assert.Equal(DeviceTypes.Teltonika, result.DeviceType);
    }

    #endregion

    #region Concox TCP Tests

    [Fact]
    public void Detect_ConcoxLogin_ReturnsCorrectDeviceType()
    {
        // Arrange - Concox GT06 comienza con 0x78 0x78
        var tramaHex = TestTramas.Concox.Concox_Login_Hex;
        var trama = HexStringToByteArray(tramaHex);

        // Act
        var result = _detectorService.Detect(trama, "TCP");

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Detected);
        Assert.Equal(DeviceTypes.Concox, result.DeviceType);
    }

    #endregion

    #region Helper Methods

    private static byte[] HexStringToByteArray(string hex)
    {
        if (string.IsNullOrEmpty(hex))
            return Array.Empty<byte>();
            
        int length = hex.Length;
        byte[] bytes = new byte[length / 2];
        for (int i = 0; i < length; i += 2)
        {
            bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
        }
        return bytes;
    }

    #endregion
}
