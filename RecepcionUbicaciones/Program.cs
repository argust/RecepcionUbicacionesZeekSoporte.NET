using RecepcionUbicaciones.Configuration;
using RecepcionUbicaciones.Hubs;
using RecepcionUbicaciones.Services;
using RecepcionUbicaciones.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Configuración
builder.Services.Configure<ServerConfig>(builder.Configuration.GetSection("ServerConfig"));

// Servicios
builder.Services.AddSignalR();
builder.Services.AddSingleton<IMongoDbService, MongoDbService>();
builder.Services.AddSingleton<IDetectorService, DetectorService>();
builder.Services.AddSingleton<IParserService, ParserService>();

// Hub service para broadcast desde otros servicios
builder.Services.AddSingleton<ILocationHubService, LocationHubService>();

// Servicios de escucha UDP/TCP
//builder.Services.AddHostedService<UdpListenerService>();
//builder.Services.AddHostedService<TcpListenerService>();
builder.Services.AddHostedService<QueueListenerService>();

// Controllers (opcional para API REST)
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// Middleware
app.UseRouting();

// SignalR Hub (reemplazo de Socket.io)
app.MapHub<LocationHub>("/locationHub");

// Controllers
app.MapControllers();

app.Run();;
