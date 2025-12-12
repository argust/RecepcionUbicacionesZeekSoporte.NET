#!/bin/bash
# ============================================================================
# Script para simular envío de tramas GPS al servidor RecepcionUbicaciones
# Uso: ./send-test-trama.sh [udp|tcp] [trama]
# ============================================================================

# Configuración por defecto
PROTOCOL="${1:-udp}"
SERVER_IP="${SERVER_IP:-127.0.0.1}"
UDP_PORT="${UDP_PORT:-2018}"
TCP_PORT="${TCP_PORT:-2019}"

# Colores
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
CYAN='\033[0;36m'
GRAY='\033[0;90m'
NC='\033[0m' # No Color

# ============================================================================
# TRAMAS DE PRUEBA
# ============================================================================

# Suntech ST300 - Reporte de ubicación
ST300_STT="ST300STT;205550008;02;350;20231215;12:30:45;0ABCD;19.432608;-99.133209;45.5;180.0;8;1;125000;12.5;00000000;1;1;0;4.2;1"

# Suntech ST300 - Emergencia
ST300_EMG="ST300EMG;205550008;02;350;20231215;12:35:00;0ABCD;19.432608;-99.133209;0.0;180.0;10;1;125100;12.4;00000000;1;0;4.1;1"

# Suntech SA200
SA200_STT="SA200STT;860123456789012;000;20231215;12:45:30;00001;+19.432608;-099.133209;050.5;180.0;9;1;0;12.5;00"

# Suntech ST600
ST600_STT="ST600STT;205560001;02;350;20231215;13:00:00;0ABCD;19.430000;-99.130000;55.0;270.0;7;1;200000;13.0;00000000;1;2;0;4.0;1"

# Queclink GV300
GV300_FRI='+RESP:GTFRI,GV300,135790246811220,,0,0,1,1,4.3,92,70,121.354335,31.222073,20231215123045,0460,0000,18d8,6141,00,0.1,0:0:0.0,0.0,12.3,0,0,0,,,20231215123050,0001$'

# ============================================================================
# FUNCIONES
# ============================================================================

generate_dynamic_trama() {
    local device_id="TEST$RANDOM"
    local date_str=$(date +%Y%m%d)
    local time_str=$(date +%H:%M:%S)
    local lat=$(awk -v min=18.0 -v max=32.0 'BEGIN{srand(); printf "%.6f", min+rand()*(max-min)}')
    local lon=$(awk -v min=-117.0 -v max=-87.0 'BEGIN{srand(); printf "%.6f", min+rand()*(max-min)}')
    local speed=$((RANDOM % 120))
    local heading=$((RANDOM % 360))
    local sats=$((RANDOM % 8 + 4))
    
    echo "ST300STT;${device_id};02;350;${date_str};${time_str};0ABCD;${lat};${lon};${speed};${heading};${sats};1;0;12.5;00000000;1;1;0;4.2;1"
}

send_udp() {
    local message="$1"
    local port="${UDP_PORT}"
    
    echo -e "${CYAN}[UDP] Enviando a ${SERVER_IP}:${port}${NC}"
    echo -e "${GRAY}[UDP] Trama: ${message}${NC}"
    
    # Usar netcat para enviar UDP
    if command -v nc &> /dev/null; then
        echo -n "$message" | nc -u -w1 "$SERVER_IP" "$port"
        echo -e "${GREEN}[UDP] ✓ Trama enviada${NC}"
    elif command -v ncat &> /dev/null; then
        echo -n "$message" | ncat -u -w1 "$SERVER_IP" "$port"
        echo -e "${GREEN}[UDP] ✓ Trama enviada${NC}"
    else
        # Alternativa con /dev/udp (bash)
        echo -n "$message" > /dev/udp/$SERVER_IP/$port 2>/dev/null
        if [ $? -eq 0 ]; then
            echo -e "${GREEN}[UDP] ✓ Trama enviada${NC}"
        else
            echo -e "${RED}[UDP] ✗ Error: Instala netcat (nc) o ncat${NC}"
            return 1
        fi
    fi
}

send_tcp() {
    local message="$1"
    local port="${TCP_PORT}"
    
    echo -e "${CYAN}[TCP] Conectando a ${SERVER_IP}:${port}${NC}"
    echo -e "${GRAY}[TCP] Trama: ${message}${NC}"
    
    if command -v nc &> /dev/null; then
        echo -n "$message" | nc -w2 "$SERVER_IP" "$port"
        echo -e "${GREEN}[TCP] ✓ Trama enviada${NC}"
    elif command -v ncat &> /dev/null; then
        echo -n "$message" | ncat -w2 "$SERVER_IP" "$port"
        echo -e "${GREEN}[TCP] ✓ Trama enviada${NC}"
    else
        echo -e "${RED}[TCP] ✗ Error: Instala netcat (nc) o ncat${NC}"
        return 1
    fi
}

show_help() {
    echo -e "${CYAN}============================================${NC}"
    echo -e "${CYAN}  SIMULADOR DE TRAMAS GPS${NC}"
    echo -e "${CYAN}  RecepcionUbicaciones.NET${NC}"
    echo -e "${CYAN}============================================${NC}"
    echo ""
    echo "Uso: $0 [protocolo] [tipo_trama|trama_custom]"
    echo ""
    echo "Protocolos: udp, tcp"
    echo ""
    echo "Tipos de trama predefinidos:"
    echo "  st300_stt  - Suntech ST300 Status"
    echo "  st300_emg  - Suntech ST300 Emergency"
    echo "  sa200_stt  - Suntech SA200 Status"
    echo "  st600_stt  - Suntech ST600 Status"
    echo "  gv300_fri  - Queclink GV300"
    echo "  dynamic    - Generar trama con datos aleatorios"
    echo ""
    echo "Ejemplos:"
    echo "  $0 udp st300_stt"
    echo "  $0 tcp dynamic"
    echo "  $0 udp \"ST300STT;123456;02;...\""
    echo ""
    echo "Variables de entorno:"
    echo "  SERVER_IP  - IP del servidor (default: 127.0.0.1)"
    echo "  UDP_PORT   - Puerto UDP (default: 2018)"
    echo "  TCP_PORT   - Puerto TCP (default: 2019)"
}

# ============================================================================
# MAIN
# ============================================================================

if [ "$1" == "-h" ] || [ "$1" == "--help" ]; then
    show_help
    exit 0
fi

# Determinar trama a enviar
TRAMA_TYPE="${2:-dynamic}"
TRAMA=""

case "${TRAMA_TYPE,,}" in
    st300_stt)
        TRAMA="$ST300_STT"
        echo -e "${YELLOW}Usando trama: ST300_STT${NC}"
        ;;
    st300_emg)
        TRAMA="$ST300_EMG"
        echo -e "${YELLOW}Usando trama: ST300_EMG${NC}"
        ;;
    sa200_stt)
        TRAMA="$SA200_STT"
        echo -e "${YELLOW}Usando trama: SA200_STT${NC}"
        ;;
    st600_stt)
        TRAMA="$ST600_STT"
        echo -e "${YELLOW}Usando trama: ST600_STT${NC}"
        ;;
    gv300_fri)
        TRAMA="$GV300_FRI"
        echo -e "${YELLOW}Usando trama: GV300_FRI${NC}"
        ;;
    dynamic)
        TRAMA=$(generate_dynamic_trama)
        echo -e "${YELLOW}Generando trama dinámica${NC}"
        ;;
    *)
        # Asumir que es una trama personalizada
        TRAMA="$TRAMA_TYPE"
        echo -e "${YELLOW}Usando trama personalizada${NC}"
        ;;
esac

echo ""

# Enviar según protocolo
case "${PROTOCOL,,}" in
    udp)
        send_udp "$TRAMA"
        ;;
    tcp)
        send_tcp "$TRAMA"
        ;;
    *)
        echo -e "${RED}Protocolo no válido: $PROTOCOL${NC}"
        echo "Use: udp o tcp"
        exit 1
        ;;
esac

echo ""
echo -e "${YELLOW}Para verificar en MongoDB:${NC}"
echo -e "${GRAY}docker exec mongodb-gps mongo superubica --eval \"db.Reportes.find().sort({FechaHoraRecepcion:-1}).limit(5).pretty()\"${NC}"
