namespace RecepcionUbicaciones.Configuration;

/// <summary>
/// Configuración del servidor - equivalente a ServerConfig.js
/// </summary>
public class ServerConfig
{
    public string IP { get; set; } = "192.168.1.122";
    public PortsConfig Ports { get; set; } = new();
    public MongoDbConfig MongoDB { get; set; } = new();
    public int ReportsPerInsertion { get; set; } = 100;
}

public class PortsConfig
{
    public int UDP { get; set; } = 2018;
    public int TCP { get; set; } = 2019;
    public int WebSockets { get; set; } = 3000;
}

public class MongoDbConfig
{
    public string ConnectionString { get; set; } = "mongodb://localhost:9658";
    public string DatabaseName { get; set; } = "superubica";
    public string CollectionName { get; set; } = "Reportes";
}
