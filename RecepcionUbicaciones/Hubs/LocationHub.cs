using Microsoft.AspNetCore.SignalR;
using RecepcionUbicaciones.Models;

namespace RecepcionUbicaciones.Hubs;

/// <summary>
/// Hub de SignalR para comunicación en tiempo real de ubicaciones GPS
/// Equivalente a la funcionalidad de Socket.io del proyecto original
/// </summary>
public class LocationHub : Hub
{
    private readonly ILogger<LocationHub> _logger;

    public LocationHub(ILogger<LocationHub> logger)
    {
        _logger = logger;
    }

    public override async Task OnConnectedAsync()
    {
        _logger.LogInformation("Cliente conectado: {ConnectionId}", Context.ConnectionId);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        _logger.LogInformation("Cliente desconectado: {ConnectionId}", Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }

    /// <summary>
    /// Envía una ubicación a todos los clientes conectados
    /// </summary>
    public async Task BroadcastLocation(GpsReport report)
    {
        await Clients.All.SendAsync("LocationReceived", report);
    }

    /// <summary>
    /// Permite que un cliente se una a un grupo específico (por ejemplo, por empresa)
    /// </summary>
    public async Task JoinGroup(string groupName)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        _logger.LogInformation("Cliente {ConnectionId} se unió al grupo {GroupName}", Context.ConnectionId, groupName);
    }

    /// <summary>
    /// Permite que un cliente abandone un grupo
    /// </summary>
    public async Task LeaveGroup(string groupName)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
        _logger.LogInformation("Cliente {ConnectionId} abandonó el grupo {GroupName}", Context.ConnectionId, groupName);
    }

    /// <summary>
    /// Envía una ubicación a un grupo específico
    /// </summary>
    public async Task SendToGroup(string groupName, GpsReport report)
    {
        await Clients.Group(groupName).SendAsync("LocationReceived", report);
    }
}

/// <summary>
/// Interfaz para inyectar el hub en otros servicios
/// </summary>
public interface ILocationHubService
{
    Task BroadcastLocationAsync(GpsReport report);
    Task SendToGroupAsync(string groupName, GpsReport report);
}

/// <summary>
/// Servicio para enviar mensajes a través del hub desde otros servicios
/// </summary>
public class LocationHubService : ILocationHubService
{
    private readonly IHubContext<LocationHub> _hubContext;
    private readonly ILogger<LocationHubService> _logger;

    public LocationHubService(IHubContext<LocationHub> hubContext, ILogger<LocationHubService> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    public async Task BroadcastLocationAsync(GpsReport report)
    {
        try
        {
            await _hubContext.Clients.All.SendAsync("LocationReceived", report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al enviar ubicación por broadcast");
        }
    }

    public async Task SendToGroupAsync(string groupName, GpsReport report)
    {
        try
        {
            await _hubContext.Clients.Group(groupName).SendAsync("LocationReceived", report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al enviar ubicación al grupo {GroupName}", groupName);
        }
    }
}
