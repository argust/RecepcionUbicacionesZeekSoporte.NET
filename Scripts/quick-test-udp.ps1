# Script rapido para enviar trama de prueba UDP

$ServerIP = "127.0.0.1"
$Port = 2018

$now = Get-Date
$dateStr = $now.ToString("yyyyMMdd")
$timeStr = $now.ToString("HH:mm:ss")
$deviceId = "TEST" + (Get-Random -Maximum 99999999)
$lat = [math]::Round(19.432608 + (Get-Random -Maximum 100) / 10000, 6)
$lon = [math]::Round(-99.133209 + (Get-Random -Maximum 100) / 10000, 6)
$speed = Get-Random -Minimum 0 -Maximum 80

$trama = "ST300STT;$deviceId;02;350;$dateStr;$timeStr;0ABCD;$lat;$lon;$speed;180;8;1;0;12.5;00000000;1;1;0;4.2;1"

Write-Host ""
Write-Host "=== QUICK UDP TEST ===" -ForegroundColor Cyan
Write-Host "Servidor: $ServerIP`:$Port" -ForegroundColor White
Write-Host "Trama: $trama" -ForegroundColor Gray

try {
    $udpClient = New-Object System.Net.Sockets.UdpClient
    $bytes = [System.Text.Encoding]::ASCII.GetBytes($trama)
    $bytesSent = $udpClient.Send($bytes, $bytes.Length, $ServerIP, $Port)
    $udpClient.Close()
    
    Write-Host ""
    Write-Host "OK - Enviados $bytesSent bytes" -ForegroundColor Green
    Write-Host "Device ID: $deviceId" -ForegroundColor Yellow
}
catch {
    Write-Host ""
    Write-Host "ERROR: $_" -ForegroundColor Red
}

Write-Host ""
Write-Host "Verificar en MongoDB:" -ForegroundColor Cyan
Write-Host "docker exec mongodb-gps mongo superubica --eval db.Reportes.find().sort({FechaHoraRecepcion:-1}).limit(1).pretty()" -ForegroundColor Gray
