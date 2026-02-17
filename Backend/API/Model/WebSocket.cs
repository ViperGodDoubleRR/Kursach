using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

using API.Model;

namespace API.Model
{
    public class WebSocketHandler
    {
        private readonly IServiceProvider _serviceProvider;

        public WebSocketHandler(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task HandleAsync(HttpContext context)
        {
            if (!context.WebSockets.IsWebSocketRequest)
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("Expected WebSocket request");
                return;
            }

            Console.WriteLine($"🔄 Принято WebSocket соединение");

            using var socket = await context.WebSockets.AcceptWebSocketAsync();
            Console.WriteLine($"✅ WebSocket соединение установлено");

            await ReceiveLoop(socket, context);
        }

        private async Task ReceiveLoop(WebSocket socket, HttpContext context)
        {
            var buffer = new byte[4096];
            var messageBuffer = new StringBuilder();

            try
            {
                while (socket.State == WebSocketState.Open)
                {
                    var result = await socket.ReceiveAsync(
                        new ArraySegment<byte>(buffer),
                        CancellationToken.None);

                    if (result.MessageType == WebSocketMessageType.Close)
                    {
                        Console.WriteLine($"🔌 Клиент закрыл соединение");
                        await socket.CloseAsync(
                            WebSocketCloseStatus.NormalClosure,
                            "Closed by client",
                            CancellationToken.None);
                        break;
                    }

                    if (result.MessageType == WebSocketMessageType.Text)
                    {
                        string messagePart = Encoding.UTF8.GetString(buffer, 0, result.Count);
                        messageBuffer.Append(messagePart);

                        // Если сообщение полностью получено (EndOfMessage = true)
                        if (result.EndOfMessage)
                        {
                            string fullMessage = messageBuffer.ToString();
                            Console.WriteLine($"📥 Получено сообщение: {fullMessage}");

                            await ProcessMessage(socket, fullMessage);

                            // Очищаем буфер для следующего сообщения
                            messageBuffer.Clear();
                        }
                    }
                }
            }
            catch (WebSocketException wsEx)
            {
                Console.WriteLine($"❌ WebSocket ошибка: {wsEx.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Общая ошибка: {ex.Message}");
            }
            finally
            {
                Console.WriteLine($"🔌 WebSocket соединение закрыто");
            }
        }

        private async Task ProcessMessage(WebSocket socket, string message)
        {
            try
            {
                var wsMessage = JsonSerializer.Deserialize<WebSocketMessage>(message);

                if (wsMessage == null || string.IsNullOrWhiteSpace(wsMessage.Entity))
                {
                    await SendError(socket, "Invalid message format");
                    return;
                }

                Console.WriteLine($"🔄 Маршрутизация: Entity='{wsMessage.Entity}', Action='{wsMessage.Action}'");

                using var scope = _serviceProvider.CreateScope();
                var router = scope.ServiceProvider.GetRequiredService<SocketRouter>();

                var responseObj = await router.RouteAsync(wsMessage);

                string responseJson;

                var jsonOptions = new JsonSerializerOptions
                {
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };

                if (responseObj is string strResponse)
                {
                    responseJson = strResponse;
                }
                else
                {
                    responseJson = JsonSerializer.Serialize(responseObj, jsonOptions);
                }

                Console.WriteLine($"📤 Отправляю ответ: {responseJson}");

                var responseBytes = Encoding.UTF8.GetBytes(responseJson);
                await socket.SendAsync(
                    new ArraySegment<byte>(responseBytes),
                    WebSocketMessageType.Text,
                    true,
                    CancellationToken.None
                );
            }
            catch (JsonException jsonEx)
            {
                Console.WriteLine($"❌ Ошибка JSON: {jsonEx.Message}");
                await SendError(socket, "Invalid JSON format");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Ошибка обработки: {ex.Message}");
                await SendError(socket, $"Error: {ex.Message}");
            }
        }

        private async Task SendError(WebSocket socket, string error)
        {
            try
            {
                var jsonOptions = new JsonSerializerOptions
                {
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };

                var errorResponse = JsonSerializer.Serialize(new { error }, jsonOptions);
                var bytes = Encoding.UTF8.GetBytes(errorResponse);

                await socket.SendAsync(
                    new ArraySegment<byte>(bytes),
                    WebSocketMessageType.Text,
                    true,
                    CancellationToken.None
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Не удалось отправить ошибку: {ex.Message}");
            }
        }
    }
}