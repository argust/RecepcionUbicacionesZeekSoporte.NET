# ============================================================================
# Script para simular envío de tramas GPS al servidor RecepcionUbicaciones
# Uso: .\send-test-trama.ps1 -Protocol UDP -Trama "ST300STT;..."
# ============================================================================

param(
    [Parameter(Mandatory=$false)]
    [ValidateSet("UDP", "TCP")]
    [string]$Protocol = "UDP",
    
    [Parameter(Mandatory=$false)]
    [string]$ServerIP = "127.0.0.1",
    
    [Parameter(Mandatory=$false)]
    [int]$UdpPort = 2018,
    
    [Parameter(Mandatory=$false)]
    [int]$TcpPort = 2019,
    
    [Parameter(Mandatory=$false)]
    [string]$Trama = "",
    
    [Parameter(Mandatory=$false)]
    [ValidateSet("Suntech", "Queclink", "Custom")]
    [string]$DeviceType = "Suntech",
    
    [Parameter(Mandatory=$false)]
    [switch]$UseTestTrama,
    
    [Parameter(Mandatory=$false)]
    [int]$RepeatCount = 1,
    
    [Parameter(Mandatory=$false)]
    [int]$DelayMs = 1000
)

# ============================================================================
# TRAMAS DE PRUEBA PREDEFINIDAS
# ============================================================================
$TestTramas = @{
    # Suntech ST300 - Reporte de ubicación periódico (STT)
    "ST300_STT" = "ST300STT;205550008;02;350;20231215;12:30:45;0ABCD;19.432608;-99.133209;45.5;180.0;8;1;125000;12.5;00000000;1;1;0;4.2;1"
    
    # Suntech ST300 - Emergencia (EMG)
    "ST300_EMG" = "ST300EMG;205550008;02;350;20231215;12:35:00;0ABCD;19.432608;-99.133209;0.0;180.0;10;1;125100;12.4;00000000;1;0;4.1;1"
    
    # Suntech SA200 - Tracker personal
    "SA200_STT" = "SA200STT;860123456789012;000;20231215;12:45:30;00001;+19.432608;-099.133209;050.5;180.0;9;1;0;12.5;00"
    
    # Suntech ST600 - Tracker vehicular avanzado
    "ST600_STT" = "ST600STT;205560001;02;350;20231215;13:00:00;0ABCD;19.430000;-99.130000;55.0;270.0;7;1;200000;13.0;00000000;1;2;0;4.0;1"
    
    # Queclink GV300
    "GV300_FRI" = "+RESP:GTFRI,GV300,135790246811220,,0,0,1,1,4.3,92,70,121.354335,31.222073,20231215123045,0460,0000,18d8,6141,00,0.1,0:0:0.0,0.0,12.3,0,0,0,,,20231215123050,0001$"
    
    # Queclink GL300 - Tracker personal
    "GL300_FRI" = "+RESP:GTFRI,GL300,135790246811223,,1,1,1,4.0,55,180,-99.133209,19.432608,20231215150000,0334,0020,1234,5678,,100,0.0,0.0,0.0,90,0,,,,20231215150005,0001$"
}

# ============================================================================
# FUNCIONES
# ============================================================================

function Send-UdpTrama {
    param(
        [string]$ServerIP,
        [int]$Port,
        [string]$Message
    )
    
    try {
        $udpClient = New-Object System.Net.Sockets.UdpClient
        $bytes = [System.Text.Encoding]::ASCII.GetBytes($Message)
        
        Write-Host "`n[UDP] Enviando a ${ServerIP}:${Port}" -ForegroundColor Cyan
        Write-Host "[UDP] Trama: $Message" -ForegroundColor Gray
        Write-Host "[UDP] Bytes: $($bytes.Length)" -ForegroundColor Gray
        
        $bytesSent = $udpClient.Send($bytes, $bytes.Length, $ServerIP, $Port)
        
        Write-Host "[UDP] ✓ Enviados $bytesSent bytes correctamente" -ForegroundColor Green
        
        # Intentar recibir ACK (con timeout)
        $udpClient.Client.ReceiveTimeout = 3000
        try {
            $remoteEP = New-Object System.Net.IPEndPoint([System.Net.IPAddress]::Any, 0)
            $receiveBytes = $udpClient.Receive([ref]$remoteEP)
            $response = [System.Text.Encoding]::ASCII.GetString($receiveBytes)
            Write-Host "[UDP] ← ACK recibido: $response" -ForegroundColor Yellow
        }
        catch {
            Write-Host "[UDP] (Sin ACK - timeout)" -ForegroundColor DarkGray
        }
        
        $udpClient.Close()
        return $true
    }
    catch {
        Write-Host "[UDP] ✗ Error: $($_.Exception.Message)" -ForegroundColor Red
        return $false
    }
}

function Send-TcpTrama {
    param(
        [string]$ServerIP,
        [int]$Port,
        [string]$Message
    )
    
    try {
        $tcpClient = New-Object System.Net.Sockets.TcpClient
        
        Write-Host "`n[TCP] Conectando a ${ServerIP}:${Port}..." -ForegroundColor Cyan
        $tcpClient.Connect($ServerIP, $Port)
        
        $stream = $tcpClient.GetStream()
        $bytes = [System.Text.Encoding]::ASCII.GetBytes($Message)
        
        Write-Host "[TCP] Trama: $Message" -ForegroundColor Gray
        Write-Host "[TCP] Bytes: $($bytes.Length)" -ForegroundColor Gray
        
        $stream.Write($bytes, 0, $bytes.Length)
        
        Write-Host "[TCP] ✓ Enviados $($bytes.Length) bytes correctamente" -ForegroundColor Green
        
        # Intentar recibir respuesta
        $stream.ReadTimeout = 3000
        try {
            $buffer = New-Object byte[] 1024
            $bytesRead = $stream.Read($buffer, 0, $buffer.Length)
            if ($bytesRead -gt 0) {
                $response = [System.Text.Encoding]::ASCII.GetString($buffer, 0, $bytesRead)
                Write-Host "[TCP] ← Respuesta: $response" -ForegroundColor Yellow
            }
        }
        catch {
            Write-Host "[TCP] (Sin respuesta - timeout)" -ForegroundColor DarkGray
        }
        
        $stream.Close()
        $tcpClient.Close()
        return $true
    }
    catch {
        Write-Host "[TCP] ✗ Error: $($_.Exception.Message)" -ForegroundColor Red
        return $false
    }
}

function Show-AvailableTramas {
    Write-Host "`n============================================" -ForegroundColor Cyan
    Write-Host "  TRAMAS DE PRUEBA DISPONIBLES" -ForegroundColor Cyan
    Write-Host "============================================" -ForegroundColor Cyan
    
    foreach ($key in $TestTramas.Keys | Sort-Object) {
        Write-Host "`n[$key]" -ForegroundColor Yellow
        Write-Host "  $($TestTramas[$key])" -ForegroundColor Gray
    }
    
    Write-Host "`n============================================" -ForegroundColor Cyan
}

function Generate-DynamicTrama {
    param(
        [string]$DeviceType,
        [string]$DeviceId = "TEST$(Get-Random -Maximum 99999999)"
    )
    
    $now = Get-Date
    $dateStr = $now.ToString("yyyyMMdd")
    $timeStr = $now.ToString("HH:mm:ss")
    
    # Coordenadas aleatorias en México
    $lat = [math]::Round((Get-Random -Minimum 18.0 -Maximum 32.0), 6)
    $lon = [math]::Round((Get-Random -Minimum -117.0 -Maximum -87.0), 6)
    $speed = Get-Random -Minimum 0 -Maximum 120
    $heading = Get-Random -Minimum 0 -Maximum 360
    $sats = Get-Random -Minimum 4 -Maximum 12
    
    switch ($DeviceType) {
        "Suntech" {
            return "ST300STT;$DeviceId;02;350;$dateStr;$timeStr;0ABCD;$lat;$lon;$speed;$heading;$sats;1;$(Get-Random -Maximum 999999);12.5;00000000;1;1;0;4.2;1"
        }
        "Queclink" {
            $gpsTime = $now.ToString("yyyyMMddHHmmss")
            return "+RESP:GTFRI,GV300,$DeviceId,,0,0,1,1,4.3,$speed,$heading,$lon,$lat,$gpsTime,0460,0000,18d8,6141,00,0.1,0:0:0.0,0.0,12.3,0,0,0,,,$gpsTime,0001`$"
        }
        default {
            return "ST300STT;$DeviceId;02;350;$dateStr;$timeStr;0ABCD;$lat;$lon;$speed;$heading;$sats;1;0;12.5;00000000;1;1;0;4.2;1"
        }
    }
}

# ============================================================================
# MAIN
# ============================================================================

Write-Host @"
============================================
  SIMULADOR DE TRAMAS GPS
  RecepcionUbicaciones.NET
============================================
"@ -ForegroundColor Magenta

# Mostrar tramas disponibles si se solicita ayuda
if ($UseTestTrama -and [string]::IsNullOrEmpty($Trama)) {
    Show-AvailableTramas
    Write-Host "`nUso: .\send-test-trama.ps1 -UseTestTrama -Trama ST300_STT" -ForegroundColor White
    exit
}

# Determinar la trama a enviar
$tramaToSend = ""

if ($UseTestTrama -and -not [string]::IsNullOrEmpty($Trama)) {
    if ($TestTramas.ContainsKey($Trama)) {
        $tramaToSend = $TestTramas[$Trama]
        Write-Host "`nUsando trama de prueba: $Trama" -ForegroundColor Yellow
    }
    else {
        Write-Host "`n✗ Trama '$Trama' no encontrada. Use -UseTestTrama para ver las disponibles." -ForegroundColor Red
        exit 1
    }
}
elseif (-not [string]::IsNullOrEmpty($Trama)) {
    $tramaToSend = $Trama
    Write-Host "`nUsando trama personalizada" -ForegroundColor Yellow
}
else {
    # Generar trama dinámica con fecha/hora actual
    $tramaToSend = Generate-DynamicTrama -DeviceType $DeviceType
    Write-Host "`nGenerando trama dinámica ($DeviceType)" -ForegroundColor Yellow
}

Write-Host "`nConfiguración:" -ForegroundColor Cyan
Write-Host "  Protocolo: $Protocol" -ForegroundColor White
Write-Host "  Servidor:  $ServerIP" -ForegroundColor White
Write-Host "  Puerto:    $(if ($Protocol -eq 'UDP') { $UdpPort } else { $TcpPort })" -ForegroundColor White
Write-Host "  Repeticiones: $RepeatCount" -ForegroundColor White

# Enviar la(s) trama(s)
$successCount = 0
$failCount = 0

for ($i = 1; $i -le $RepeatCount; $i++) {
    if ($RepeatCount -gt 1) {
        Write-Host "`n--- Envío $i de $RepeatCount ---" -ForegroundColor DarkCyan
        
        # Regenerar trama con datos diferentes si es dinámica
        if ([string]::IsNullOrEmpty($Trama) -and -not $UseTestTrama) {
            $tramaToSend = Generate-DynamicTrama -DeviceType $DeviceType
        }
    }
    
    $result = $false
    if ($Protocol -eq "UDP") {
        $result = Send-UdpTrama -ServerIP $ServerIP -Port $UdpPort -Message $tramaToSend
    }
    else {
        $result = Send-TcpTrama -ServerIP $ServerIP -Port $TcpPort -Message $tramaToSend
    }
    
    if ($result) { $successCount++ } else { $failCount++ }
    
    if ($i -lt $RepeatCount) {
        Start-Sleep -Milliseconds $DelayMs
    }
}

Write-Host "`n============================================" -ForegroundColor Cyan
Write-Host "  RESUMEN" -ForegroundColor Cyan
Write-Host "============================================" -ForegroundColor Cyan
Write-Host "  Exitosos: $successCount" -ForegroundColor Green
Write-Host "  Fallidos: $failCount" -ForegroundColor $(if ($failCount -gt 0) { "Red" } else { "Gray" })
Write-Host "============================================" -ForegroundColor Cyan

# Verificar en MongoDB
Write-Host "`n¿Verificar en MongoDB? Ejecuta:" -ForegroundColor Yellow
Write-Host 'docker exec mongodb-gps mongo superubica --eval "db.Reportes.find().sort({FechaHoraRecepcion:-1}).limit(5).pretty()"' -ForegroundColor Gray
