using API.Interface;
using API.Model;
using API.SocketHandler;

using Application.Users;

using Domain.Interface;
using Domain.Services;
using Infrastructure.Data;
using Infrastructure.EfRepository;

using MediatR;

using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<DbContextPGAEK>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblies(
        typeof(RegistrationUserCommand).Assembly,
        typeof(EfUserRepository).Assembly);
});

builder.Services.AddScoped<IEmailService, SmtpEmailService>();
builder.Services.AddScoped<ChatSocketHandler>();
builder.Services.AddScoped<UserSocketHandler>();
builder.Services.AddScoped<MessageSocketHandler>();
builder.Services.AddScoped<InteractionListSocketHandler>();
builder.Services.AddScoped<SocketRouter>();
builder.Services.AddScoped<ISocketHandler,UserSocketHandler>();
builder.Services.AddScoped<ISocketHandler, ChatSocketHandler>();
builder.Services.AddScoped<ISocketHandler, MessageSocketHandler>();
builder.Services.AddScoped<ISocketHandler, InteractionListSocketHandler>();
builder.Services.AddScoped<WebSocketHandler>();

builder.Services.AddScoped<IUserRepository, EfUserRepository>();
builder.Services.AddScoped<IChatRepository, EfChatRepository>();
builder.Services.AddScoped<IMessageRepository, EfMessageRepository>();
builder.Services.AddScoped<IInteractionListRepository, EfInteractionList>();


builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

builder.Services.AddOpenApi();

var app = builder.Build();

app.UseCors("AllowAll");

app.UseWebSockets();

app.Map("/ws", async context =>
{
    if (context.WebSockets.IsWebSocketRequest)
    {
        Console.WriteLine($"✅ WebSocket запрос от {context.Connection.RemoteIpAddress}");

        using var scope = app.Services.CreateScope();
        var wsHandler = scope.ServiceProvider.GetRequiredService<WebSocketHandler>();
        await wsHandler.HandleAsync(context);
    }
    else
    {
        context.Response.StatusCode = 400;
        await context.Response.WriteAsync("Expected WebSocket request");
    }
});

app.MapGet("/", () => "WebSocket сервер работает! Подключитесь к ws://localhost:5282/ws");
app.MapGet("/health", () => "Server is running");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

Console.WriteLine($"🚀 Сервер запущен на порту 5282");
Console.WriteLine($"📡 WebSocket доступен по адресу: ws://localhost:5282/ws");

app.Run();