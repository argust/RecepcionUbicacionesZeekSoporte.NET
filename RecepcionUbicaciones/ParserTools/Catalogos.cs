namespace RecepcionUbicaciones.ParserTools;

/// <summary>
/// Catálogo de eventos ZeekGPS
/// Equivalente al mapEventoZeekGPS en Funciones.js
/// </summary>
public static class EventosZeekGPS
{
    private static readonly Dictionary<int, string> _eventos = new()
    {
        { 0, "" },
        { 1, "" },
        { 2, "Boton de panico" },
        { 3, "Motor encendido" },
        { 4, "Motor apagado" },
        { 5, "Puerta abierta" },
        { 6, "Puerta cerrada" },
        { 7, "Valvula abierta" },
        { 8, "Valvula cerrada" },
        { 9, "Exceso de velocidad (plataforma)" },
        { 10, "Bateria externa baja" },
        { 11, "Requiere comunicacion" },
        { 12, "Bateria desconectada" },
        { 13, "Bateria reconectada" },
        { 14, "Arrastre de vehiculo" },
        { 15, "Idle alerta" },
        { 16, "Conexion de caja" },
        { 17, "Desconexion de caja" },
        { 18, "Descarga" },
        { 19, "Cofre abierto" },
        { 20, "Cofre cerrado" },
        { 21, "Entregado" },
        { 22, "No entregado" },
        { 23, "Bateria interna baja" },
        { 24, "Equipo conectado a red GPRS" },
        { 25, "No hay señal GPS" },
        { 26, "Conexion GPS" },
        { 27, "Aviso" },
        { 28, "Power up equipo" },
        { 29, "Tiempo distancia actualizada" },
        { 30, "Ahorro de energia" },
        { 31, "No hay conexion GPRS" },
        { 32, "Reinicio de equipo" },
        { 33, "Deteccion de interferencia" },
        { 34, "Tamper ON" },
        { 35, "Tamper OFF" },
        { 36, "Mezclando" },
        { 37, "Descarga" },
        { 38, "Solicitud de script a PULS" },
        { 39, "Descargando script de PULS" },
        { 40, "Descarga completa de script" },
        { 41, "Entrada analogica 1 EXP Enfora" },
        { 42, "Entrada analogica 2 EXP Enfora" },
        { 43, "Puerta lateral abierta" },
        { 44, "Puerta lateral cerrada" },
        { 45, "Llegada" },
        { 46, "Salida" },
        { 47, "Conexion de bateria interna" },
        { 48, "Desconexion de bateria interna" },
        { 49, "Conexion GPRS ok" },
        { 50, "Temperatura normal" },
        { 63, "Disponible" },
        { 64, "Ocupado" },
        { 70, "Inicio de ralenti" },
        { 71, "Fin de ralenti" },
        { 72, "Desconexion de antena GPS" },
        { 73, "Conexion de antena GPS" },
        { 74, "Actualizacion de firmware completa" },
        { 78, "Vehículo perturbado" },
        { 84, "Batería cargada" },
        { 88, "Dispositivo conectado a cargador" },
        { 89, "Dispositivo desconectado de cargador" },
        { 90, "Comunicacion sensor temperatura OK" },
        { 91, "Falla comunicacion sensor temperatura" },
        { 101, "Termo encendido" },
        { 102, "Termo apagado" },
        { 103, "Puerta principal abierta" },
        { 104, "Puerta principal cerrada" },
        { 105, "Carga combustible" },
        { 106, "Descarga combustible" },
        { 107, "Trasvase" },
        { 108, "Conexion de sensor 1" },
        { 109, "Desconexion de sensor 1" },
        { 110, "Conexion de sensor 2" },
        { 111, "Desconexion de sensor 2" },
        { 117, "Not fixed" },
        { 120, "Servicio" },
        { 130, "Inicio de exceso de velocidad" },
        { 131, "Fin de exceso de velocidad" },
        { 133, "Aceleracion intensa" },
        { 134, "Frenado intenso" },
        { 136, "Giro brusco" },
        { 137, "Curva con velocidad alta" },
        { 139, "Impacto" },
        { 140, "Colision" },
        { 150, "Entrada 1 activada" },
        { 151, "Entrada 1 desactivada" },
        { 152, "Entrada 2 activada" },
        { 153, "Entrada 2 desactivada" },
        { 154, "Entrada 3 activada" },
        { 155, "Entrada 3 desactivada" },
        { 200, "Entrada de geocerca" },
        { 201, "Salida de geocerca" },
        { 214, "Sensor de luz activo" },
        { 215, "Sensor de luz inactivo" },
        { 235, "Alta temperatura detectada" },
        { 236, "Alta temperatura restablecida" },
        { 237, "Baja temperatura detectada" },
        { 238, "Baja temperatura restablecida" },
        { 255, "Trama presion llantas" }
    };

    /// <summary>
    /// Obtiene la descripción de un evento ZeekGPS
    /// </summary>
    public static string ObtenerDescripcion(int codigoEvento)
    {
        return _eventos.TryGetValue(codigoEvento, out var descripcion) 
            ? descripcion 
            : "Evento desconocido";
    }

    /// <summary>
    /// Obtiene todos los eventos disponibles
    /// </summary>
    public static IReadOnlyDictionary<int, string> ObtenerTodos() => _eventos;
}

/// <summary>
/// Catálogo de carriers móviles
/// </summary>
public static class Carriers
{
    private static readonly Dictionary<string, string> _carriers = new()
    {
        { "334020", "Telcel" },
        { "33420", "Telcel" },
        { "33402", "Telcel" },
        { "33404", "IUSACELL" },
        { "33450", "IUSACELL" },
        { "334050", "IUSACELL" },
        { "334040", "IUSACELL" },
        { "334010", "AT&T México" },
        { "33401", "AT&T México" },
        { "33405", "AT&T México" },
        { "33409", "AT&T México" },
        { "334090", "AT&T México" },
        { "334030", "Movistar" },
        { "33403", "Movistar" },
        { "3343", "Movistar" },
        { "310150", "AT&T" },
        { "310680", "AT&T" },
        { "310070", "AT&T" },
        { "310410", "AT&T" },
        { "310380", "AT&T" },
        { "310170", "AT&T" },
        { "310980", "AT&T" },
        { "311271", "Verizon Wireless" },
        { "311287", "Verizon Wireless" },
        { "311276", "Verizon Wireless" },
        { "311481", "Verizon Wireless" },
        { "310013", "Verizon Wireless" },
        { "311281", "Verizon Wireless" },
        { "311486", "Verizon Wireless" },
        { "311270", "Verizon Wireless" },
        { "311286", "Verizon Wireless" },
        { "311275", "Verizon Wireless" },
        { "311480", "Verizon Wireless" },
        { "310012", "Verizon Wireless" },
        { "311280", "Verizon Wireless" },
        { "311485", "Verizon Wireless" },
        { "311110", "Verizon Wireless" },
        { "311285", "Verizon Wireless" },
        { "311274", "Verizon Wireless" },
        { "311390", "Verizon Wireless" },
        { "310010", "Verizon Wireless" },
        { "311279", "Verizon Wireless" },
        { "311484", "Verizon Wireless" },
        { "310910", "Verizon Wireless" },
        { "311284", "Verizon Wireless" },
        { "311489", "Verizon Wireless" },
        { "311273", "Verizon Wireless" },
        { "311289", "Verizon Wireless" },
        { "310004", "Verizon Wireless" },
        { "311278", "Verizon Wireless" },
        { "311483", "Verizon Wireless" },
        { "310890", "Verizon Wireless" },
        { "311283", "Verizon Wireless" },
        { "311488", "Verizon Wireless" },
        { "311272", "Verizon Wireless" },
        { "311288", "Verizon Wireless" },
        { "311277", "Verizon Wireless" },
        { "311482", "Verizon Wireless" },
        { "310590", "Verizon Wireless" },
        { "311282", "Verizon Wireless" },
        { "311487", "Verizon Wireless" },
        { "310260", "T-Mobile" },
        { "310200", "T-Mobile" },
        { "310250", "T-Mobile" },
        { "310160", "T-Mobile" },
        { "310240", "T-Mobile" },
        { "310660", "T-Mobile" },
        { "310230", "T-Mobile" },
        { "31031", "T-Mobile" },
        { "310220", "T-Mobile" },
        { "310270", "T-Mobile" },
        { "310210", "T-Mobile" },
        { "310300", "T-Mobile" },
        { "310280", "T-Mobile" },
        { "310330", "T-Mobile" },
        { "310800", "T-Mobile" },
        { "310310", "T-Mobile" }
    };

    /// <summary>
    /// Obtiene el nombre del carrier basado en el código MCC/MNC
    /// </summary>
    public static string ObtenerCarrier(string codigo)
    {
        return _carriers.TryGetValue(codigo, out var carrier) ? carrier : "Desconocido";
    }
}
