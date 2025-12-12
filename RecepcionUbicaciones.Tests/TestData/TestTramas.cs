namespace RecepcionUbicaciones.Tests;

/// <summary>
/// Datos de prueba con tramas reales de diferentes dispositivos GPS
/// </summary>
public static class TestTramas
{
    /// <summary>
    /// Tramas de dispositivos Suntech
    /// </summary>
    public static class Suntech
    {
        /// <summary>
        /// Trama ST300STT (Status Tracking) - Reporte de ubicación periódico
        /// Formato: ST300STT;DeviceID;Model;SW;Date;Time;Cell;Lat;Lon;Speed;Course;Sats;Fix;Odometer;Voltage;Inputs;ReportType;SeqNum;Horometer;IntVoltage;RealTime
        /// </summary>
        public static readonly string ST300_STT = "ST300STT;205550008;02;350;20231215;12:30:45;0ABCD;19.432608;-99.133209;45.5;180.0;8;1;125000;12.5;00000000;1;1;0;4.2;1";
        
        /// <summary>
        /// Trama ST300EMG (Emergency) - Evento de emergencia
        /// </summary>
        public static readonly string ST300_EMG = "ST300EMG;205550008;02;350;20231215;12:35:00;0ABCD;19.432608;-99.133209;0.0;180.0;10;1;125100;12.4;00000000;1;0;4.1;1";
        
        /// <summary>
        /// Trama ST300ALT (Alert) - Evento de alerta
        /// </summary>
        public static readonly string ST300_ALT = "ST300ALT;205550009;02;350;20231215;14:00:00;0ABCD;19.435000;-99.140000;60.0;90.0;9;1;126000;12.6;00000001;1;0;4.2;1";
        
        /// <summary>
        /// Trama SA200 UDP
        /// </summary>
        public static readonly string SA200_STT = "SA200STT;860123456789012;000;20231215;12:45:30;00001;+19.432608;-099.133209;050.5;180.0;9;1;0;12.5;00";

        /// <summary>
        /// Trama ST600 TCP
        /// </summary>
        public static readonly string ST600_STT = "ST600STT;205560001;02;350;20231215;13:00:00;0ABCD;19.430000;-99.130000;55.0;270.0;7;1;200000;13.0;00000000;1;2;0;4.0;1";
    }

    /// <summary>
    /// Tramas de dispositivos Queclink
    /// </summary>
    public static class Queclink
    {
        /// <summary>
        /// Trama GV300 - Reporte de ubicación
        /// +RESP:GTFRI,deviceType,protocolVersion,uniqueId,deviceName,reportId,reportType,number,accuracy,speed,azimuth,altitude,longitude,latitude,gpsUtc,mcc,mnc,lac,cellId,ta,odometer,hourMeter,backupBatt,ext1Voltage,deviceStatus,reportNumber,eventCode,deviceSerial,sendTime$
        /// </summary>
        public static readonly string GV300_FRI = "+RESP:GTFRI,GV300,135790246811220,,0,0,1,1,4.3,92,70,121.354335,31.222073,20231215123045,0460,0000,18d8,6141,00,0.1,0:0:0.0,0.0,12.3,0,0,0,,,20231215123050,0001$";
        
        /// <summary>
        /// Trama GV500
        /// </summary>
        public static readonly string GV500_FRI = "+RESP:GTFRI,GV500,135790246811221,,0,0,1,1,3.5,85,120,121.354400,31.222100,20231215140000,0460,0000,18d8,6142,00,0.2,0:0:0.0,0.0,12.5,0,0,,,20231215140005,0002$";

        /// <summary>
        /// Trama GL300 - Tracker personal
        /// </summary>
        public static readonly string GL300_FRI = "+RESP:GTFRI,GL300,135790246811223,,1,1,1,4.0,55,180,-99.133209,19.432608,20231215150000,0334,0020,1234,5678,,100,0.0,0.0,0.0,90,0,,,,20231215150005,0001$";
    }

    /// <summary>
    /// Tramas de dispositivos CalAmp
    /// </summary>
    public static class CalAmp
    {
        /// <summary>
        /// Trama CalAmp LMU (Little Message Unit) en bytes hexadecimales
        /// Estructura: OptionsHeader + MessageType + ServiceType + Mobile ID + Time + Latitude + Longitude + etc.
        /// </summary>
        public static readonly string CalAmp_LMU_Hex = "830501010101020001010000000000000000000000000000";
        
        /// <summary>
        /// Trama CalAmp con evento
        /// </summary>
        public static readonly string CalAmpEvent_Hex = "83050102010102000101000000E5D8A6C001400E59FFDB0F80";
    }

    /// <summary>
    /// Tramas de dispositivos Teltonika
    /// </summary>
    public static class Teltonika
    {
        /// <summary>
        /// Trama Teltonika FMXXXX en formato hexadecimal (Codec 8)
        /// Preamble(4) + DataLength(4) + Codec(1) + NumData1(1) + AVLData + NumData2(1) + CRC(4)
        /// </summary>
        public static readonly string Teltonika_Codec8_Hex = "000000000000003608010000016B40D8EA30010000000000000000000000000000000105021503010101425E0F01F10000601A014E0000000000000000010000C7CF";
        
        /// <summary>
        /// IMEI de Teltonika (para handshake inicial)
        /// </summary>
        public static readonly string Teltonika_IMEI = "000F333536333037303432343431303133";
    }

    /// <summary>
    /// Tramas de dispositivos Concox
    /// </summary>
    public static class Concox
    {
        /// <summary>
        /// Trama Concox GT06 - Login packet en hexadecimal
        /// Start(2) + PacketLength(1) + Protocol(1) + Data + Serial(2) + ErrorCheck(2) + StopBits(2)
        /// </summary>
        public static readonly string Concox_Login_Hex = "78780D01035889905100011A260E0D0A";
        
        /// <summary>
        /// Trama Concox GT06 - Location packet
        /// </summary>
        public static readonly string Concox_Location_Hex = "78781F12170C1D0B0716C6027AC8F00C4657E60014000901CC00287D001FB8000D0A";
    }

    /// <summary>
    /// Tramas inválidas para pruebas negativas
    /// </summary>
    public static class Invalid
    {
        /// <summary>
        /// Trama vacía
        /// </summary>
        public static readonly string Empty = "";
        
        /// <summary>
        /// Trama con datos aleatorios
        /// </summary>
        public static readonly string Random = "ABC123XYZ!@#$%^&*()";
        
        /// <summary>
        /// Trama incompleta
        /// </summary>
        public static readonly string Incomplete = "ST300STT;205550008;02";
        
        /// <summary>
        /// Trama con formato corrupto
        /// </summary>
        public static readonly string Corrupted = "ST300STT;;;;;;;;;;;;;;;";
    }
}
