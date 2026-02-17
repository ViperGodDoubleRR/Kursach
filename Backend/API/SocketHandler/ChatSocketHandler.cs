//{====================================================================}
//{ Модуль ChatSocketHandler.cs}
//{ гр.П41 }
//{ Разработчик: Куприянович А.П }
//{ Модифицирован: 05.12.2025 }
//{ --------------------------------------------------------------------}
//{модуль ля работы с чатами и обмена сообщениями в реальном времени
//{ ********************************************************************}  

using System.Text.Json;
using System.Threading.Tasks;
using API.Interface;
using API.Model;
using Application.Chat;
using Application.User;
using Contracts.DTO;
using MediatR;
namespace API.SocketHandler
{
    public class ChatSocketHandler : ISocketHandler
    {
        private readonly IMediator _mediator;

        public ChatSocketHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public string Entity => "chat";

        public async Task<object?> HandleActionAsync(WebSocketMessage message)
        {
            return message.Action?.ToLower() switch
            {
                "create-chat-direct" => await CreateChatDirect(message),
                "get-chat-all" => await GetChatAll(message),
                "delete-chat" => await DeleteChat(message),
                "export-chats" => await ExportChats(message),
                _ => new { error = $"Unknown action: {message.Action}" }
            };
        }

        private async Task<object?> CreateChatDirect(WebSocketMessage message)
        {
            try
            {
                var commandData = JsonSerializer.Deserialize<CreateChatDirect>(
                    message.Data.GetRawText()
                );

                if (commandData == null || commandData.Id.Count < 2)
                {
                    return new
                    {
                        success = false,
                        message = "Для создания чата требуется минимум два пользователя"
                    };
                }

                var command = new CreateChatDirectCommand(commandData);
                var chatId = await _mediator.Send(command); 

                if (chatId > 0)
                {
                    return new
                    {
                        success = true,
                        message = chatId 
                    };
                }

                return new
                {
                    success = false,
                    message = "Не удалось создать чат"
                };
            }
            catch (JsonException)
            {
                return new
                {
                    success = false,
                    message = "Invalid JSON format"
                };
            }
        }
        private async Task<object?> GetChatAll(WebSocketMessage message)
        {
            try
            {
                var commandData = JsonSerializer.Deserialize<int>(
                message.Data.GetRawText());
                var command = new GetChatAllCommand(commandData);
                var chats = await _mediator.Send(command);

                if (chats !=null)
                {
                    return new
                    {
                        success = true,
                        message = chats
                    };
                }

                return new
                {
                    success = false,
                    message = "Не выгрузились чаты"
                };
            }
            catch (JsonException)
            {
                return new
                {
                    success = false,
                    message = "Invalid JSON format"
                };
            }
        }
        private async Task<object?> ExportChats(WebSocketMessage message)
        {
            try
            {
                var commandData = JsonSerializer.Deserialize<int>(
                message.Data.GetRawText());
                var command = new ExportChatsCommand(commandData);
                var chats = await _mediator.Send(command);

                if (chats !=null)
                {
                    return new
                    {
                        success = true,
                        message = chats
                    };
                }

                return new
                {
                    success = false,
                    message = "Чаты пустые"
                };
            }
            catch (JsonException)
            {
                return new
                {
                    success = false,
                    message = "Invalid JSON format"
                };
            }
        }
        private async Task<object?> DeleteChat(WebSocketMessage message)
        {
            try
            {
                var commandData = JsonSerializer.Deserialize<int>(
                message.Data.GetRawText());
                if (commandData <=0)
                    return new
                    {
                        success = false,
                        message = "Неправильные данные с фронта"
                    };

                var command = new DeleteChatCommand(commandData);
                var Isvalid = await _mediator.Send(command);

                if (Isvalid)
                {
                    return new
                    {
                        success = true,
                        message = "Чат успешно удален"
                    };
                }

                return new
                {
                    success = false,
                    message = "Чат не удалился в бд"
                };
            }
            catch (JsonException)
            {
                return new
                {
                    success = false,
                    message = "Invalid JSON format"
                };
            }
        }
    }
}