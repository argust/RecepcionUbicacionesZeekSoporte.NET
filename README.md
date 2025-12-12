# 🛰️ RecepcionUbicaciones.NET

Sistema de recepción y procesamiento de ubicaciones GPS en tiempo real, desarrollado en **.NET 8**. Recibe tramas de múltiples dispositivos GPS vía **UDP**, **TCP** y **API**, las parsea, almacena en **MongoDB** y las distribuye en tiempo real mediante **SignalR**.

## 📋 Descripción

Este proyecto es una migración/reescritura de un sistema Node.js a .NET 8, diseñado para:

- **Recibir** tramas GPS de múltiples protocolos (UDP, TCP, API REST)
- **Detectar** automáticamente el tipo de dispositivo GPS
- **Parsear** las tramas y extraer información de ubicación
- **Almacenar** los reportes en MongoDB
- **Distribuir** las ubicaciones en tiempo real vía SignalR (WebSockets)

## 🏗️ Arquitectura

```
┌─────────────────────────────────────────────────────────────────┐
│                    RecepcionUbicaciones.NET                      │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐                       │
│  │   UDP    │  │   TCP    │  │   API    │   ◄── Dispositivos GPS│
│  │ :2018    │  │ :2019    │  │ REST     │                       │
│  └────┬─────┘  └────┬─────┘  └────┬─────┘                       │
│       │             │             │                              │
│       └─────────────┼─────────────┘                              │
│                     ▼                                            │
│            ┌────────────────┐                                    │
│            │ DetectorService│  ◄── Identifica tipo de dispositivo│
│            └───────┬────────┘                                    │
│                    ▼                                             │
│            ┌────────────────┐                                    │
│            │ ParserService  │  ◄── Extrae datos GPS              │
│            └───────┬────────┘                                    │
│                    ▼                                             │
│       ┌────────────┴────────────┐                                │
│       ▼                         ▼                                │
│ ┌──────────────┐      ┌─────────────────┐                       │
│ │ MongoDbService│      │ SignalR Hub     │                       │
│ │   (storage)  │      │ (real-time)     │                       │
│ └──────┬───────┘      └────────┬────────┘                       │
│        ▼                       ▼                                 │
│   ┌─────────┐           ┌───────────┐                           │
│   │ MongoDB │           │  Clientes │                           │
│   └─────────┘           │  Web/App  │                           │
│                         └───────────┘                           │
└─────────────────────────────────────────────────────────────────┘
```

## 📦 Dispositivos Soportados

### Suntech
- SA200, ST300, ST330, ST340
- ST500, ST600, ST650
- ST910, ST940, ST4315

### Queclink
- GV300, GV500, GV55
- GL200, GL300, GL500
- GMT100, GV65

### CalAmp
- LMU Series

### Teltonika
- FMB Series (Codec 8)

### Otros
- Enfora/Novatel
- Concox GT06
- GlobalStar (API)

## 🚀 Instalación

### Requisitos
- .NET 8 SDK
- Docker (para MongoDB)
- Git

### 1. Clonar el repositorio
```bash
git clone https://github.com/TU_USUARIO/RecepcionUbicacionesZeekSoporte.NET.git
cd RecepcionUbicacionesZeekSoporte.NET
```

### 2. Iniciar MongoDB con Docker
```bash
# Crear contenedor MongoDB
docker run -d \
  --name mongodb-gps \
  -p 9658:27017 \
  -v mongodb-gps-data:/data/db \
  mongo:4.4
```

### 3. Configurar la aplicación
Editar `appsettings.json`:
```json
{
  "ServerConfig": {
    "Ports": {
      "UDP": 2018,
      "TCP": 2019,
      "WebSockets": 3000
    },
    "MongoDB": {
      "ConnectionString": "mongodb://localhost:9658",
      "DatabaseName": "superubica",
      "CollectionName": "Reportes"
    }
  }
}
```

### 4. Ejecutar la aplicación
```bash
cd RecepcionUbicaciones
dotnet run
```

## 🧪 Pruebas

### Ejecutar pruebas unitarias
```bash
dotnet test
```

### Enviar trama de prueba (PowerShell)
```powershell
# Prueba rápida UDP
powershell -ExecutionPolicy Bypass -File .\Scripts\quick-test-udp.ps1

# Script completo con opciones
powershell -ExecutionPolicy Bypass -File .\Scripts\send-test-trama.ps1 -Protocol UDP -UseTestTrama -Trama ST300_STT
```

### Verificar en MongoDB
```bash
docker exec mongodb-gps mongo superubica --eval "db.Reportes.find().sort({FechaHoraRecepcion:-1}).limit(5).pretty()"
```

## 📁 Estructura del Proyecto

```
RecepcionUbicaciones.NET/
├── RecepcionUbicaciones/           # Proyecto principal
│   ├── Configuration/              # Configuración del servidor
│   ├── Detectors/                  # Detectores de dispositivos
│   │   ├── API/                    # Detectores para API REST
│   │   ├── TCP/                    # Detectores para protocolo TCP
│   │   └── UDP/                    # Detectores para protocolo UDP
│   ├── Hubs/                       # SignalR Hubs
│   ├── Models/                     # Modelos de datos
│   ├── Parsers/                    # Parseadores de tramas
│   │   ├── API/                    # Parsers API
│   │   ├── TCP/                    # Parsers TCP
│   │   └── UDP/                    # Parsers UDP
│   ├── ParserTools/                # Utilidades para parseo
│   ├── Services/                   # Servicios de la aplicación
│   │   └── Interfaces/             # Interfaces de servicios
│   ├── Program.cs                  # Punto de entrada
│   └── appsettings.json            # Configuración
├── RecepcionUbicaciones.Tests/     # Proyecto de pruebas
│   ├── Detectors/                  # Tests de detectores
│   ├── Parsers/                    # Tests de parsers
│   ├── Integration/                # Tests de integración
│   └── TestData/                   # Datos de prueba
├── Scripts/                        # Scripts de utilidad
│   ├── quick-test-udp.ps1          # Prueba rápida UDP
│   ├── send-test-trama.ps1         # Script completo de pruebas
│   └── send-test-trama.sh          # Script bash para Linux/Mac
└── README.md
```

## 🔌 Puertos por Defecto

| Servicio | Puerto | Descripción |
|----------|--------|-------------|
| UDP | 2018 | Recepción de tramas UDP |
| TCP | 2019 | Recepción de tramas TCP |
| HTTP/SignalR | 5000 | API REST y WebSockets |
| MongoDB | 9658 | Base de datos |

## 📊 Estructura de Datos

Cada reporte GPS se almacena con la siguiente estructura:

```json
{
  "GPS_ID": "205550008st",
  "GPS_Tipo": "ST300",
  "GPS_Marca": "Suntech",
  "GPS_Modelo": "ST300B",
  "GPS_TipoDeTrama": "ST300STT",
  "ProtocoloComunicacion": "UDP",
  "GPS_FechaHora": "2025-12-11T12:30:45Z",
  "GPS_Latitud": 19.432608,
  "GPS_Longitud": -99.133209,
  "GPS_Velocidad": 45.5,
  "GPS_Rumbo": 180.0,
  "GPS_Altitud": 2240,
  "GPS_Ignicion": true,
  "GPS_Estado": "Fix",
  "GPS_Satelites": 8,
  "GPS_VoltajeBateriaExterna": 12.5,
  "GPS_VoltajeBateriaInterna": 4.2,
  "IP": "192.168.1.100",
  "Puerto": 2018,
  "FechaHoraRecepcion": "2025-12-11T12:30:46Z"
}
```

## 🔗 SignalR - Tiempo Real

Conectarse al hub para recibir ubicaciones en tiempo real:

```javascript
// Cliente JavaScript
const connection = new signalR.HubConnectionBuilder()
    .withUrl("http://localhost:5000/locationHub")
    .build();

connection.on("ReceiveLocation", (report) => {
    console.log("Nueva ubicación:", report);
});

connection.start();
```

## 🛠️ Tecnologías Utilizadas

- **.NET 8** - Framework principal
- **ASP.NET Core** - Web API y SignalR
- **MongoDB.Driver** - Conexión a MongoDB
- **SignalR** - Comunicación en tiempo real
- **xUnit** - Framework de pruebas

## 📝 Licencia

Este proyecto es de uso interno para Zeek Soporte.

## 👥 Contribución

Para contribuir al proyecto:
1. Crear una rama feature desde `main`
2. Realizar los cambios
3. Crear Pull Request con descripción detallada
4. Esperar revisión de código

---

**Desarrollado por Zeek GPS** 🛰️
