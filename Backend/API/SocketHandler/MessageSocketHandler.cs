//{====================================================================}
//{ Модуль MessageSocketHandler.cs}
//{ гр.П41 }
//{ Разработчик: Куприянович А.П }
//{ Модифицирован: 05.12.2025 }
//{ --------------------------------------------------------------------}
//{модуль отвечающий за отправку, получение
//и сохранение сообщений в базе данных}
//{ ********************************************************************}  
using System.Text.Json;

using API.Interface;
using API.Model;

using Application.Chat;
using Application.Message;
using Application.User;

using Contracts.DTO;

using MediatR;

namespace API.SocketHandler
{
    public class MessageSocketHandler : ISocketHandler
    {
        private readonly IMediator _mediator;

        public MessageSocketHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public string Entity => "message";

        public async Task<object?> HandleActionAsync(WebSocketMessage message)
        {
            return message.Action?.ToLower() switch
            {
                "create-message" => await CreateMessage(message),
                "get-message-chat" => await GetMessageChat(message),
                "clear-message-chat" => await ClearMessage(message),
                "delete-message-chat" => await DeleteMessage(message),
                "change-message-chat" => await ChangeMessage(message),
                _ => new { error = $"Unknown action: {message.Action}" }
            };
        }

        private async Task<object?> CreateMessage(WebSocketMessage message)
        {
            try
            {
                var commandData = JsonSerializer.Deserialize<CreateMessage>(
                    message.Data.GetRawText()
                );

                if (commandData == null || string.IsNullOrEmpty(commandData.Text)||
                   commandData.ChatId <= 0 || commandData.UserId <= 0)
                {
                    return new
                    {
                        success = false,
                        message = "Неправильные данные с фронта"
                    };
                }

                var command = new CreateMessageCommand(commandData);
                var isvalid = await _mediator.Send(command); 

                if ((bool)isvalid)
                {
                    return new
                    {
                        success = true,
                        message = "Сообщение успешно создано"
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
        private async Task<object?> GetMessageChat(WebSocketMessage message)
        {
            try
            {
               var commandData = JsonSerializer.Deserialize<int>(
               message.Data.GetRawText());
               var command = new GetMessageChatCommand(commandData);
               var messagesChats = await _mediator.Send(command);

                if (messagesChats.MessageChats.Any())
                {
                    return new
                    {
                        success = true,
                        message = messagesChats
                    };
                }

                return new
                {
                    success = false,
                    message = "Сообщения не найдены"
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
        private async Task<object?> ClearMessage(WebSocketMessage message)
        {
            try
            {
                var commandData = JsonSerializer.Deserialize<int>(
                message.Data.GetRawText());
                if(commandData<=0)
                {
                    return new
                    {
                        success = false,
                        message = "Неправильные данные для очистки сообщений в чате"
                    };
                }
                var command = new ClearMessageCommand(commandData);
                var IsVaild = await _mediator.Send(command);

                if (IsVaild)
                {
                    return new
                    {
                        success = true,
                        message = "Сообщение в чате успешна отчистились"
                    };
                }

                return new
                {
                    success = false,
                    message = "Сообщения не были удалены"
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
        private async Task<object?> DeleteMessage(WebSocketMessage message)
        {
            try
            {
                var commandData = JsonSerializer.Deserialize<int>(
                message.Data.GetRawText());
                if (commandData<=0)
                {
                    return new
                    {
                        success = false,
                        message = "Неправильные данные для удаления сообщения в чате"
                    };
                }
                var command = new DeleteMessageCommand(commandData);
                var IsVaild = await _mediator.Send(command);

                if (IsVaild)
                {
                    return new
                    {
                        success = true,
                        message = "Сообщение в чате успешна удалено"
                    };
                }

                return new
                {
                    success = false,
                    message = "Сообщение не были удалено"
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
        private async Task<object?> ChangeMessage(WebSocketMessage message)
        {
            try
            {
                var commandData = JsonSerializer.Deserialize<ChangeMessage>(
                message.Data.GetRawText());
                if (commandData==null || commandData.MessageId<=0 || string.IsNullOrEmpty(commandData.Text))
                {
                    return new
                    {
                        success = false,
                        message = "Неправильные данные для изменения сообщения в чате"
                    };
                }
                var command = new ChangeMessageCommand(commandData);
                var IsVaild = await _mediator.Send(command);
                if (IsVaild)
                {
                    return new
                    {
                        success = true,
                        message = "Сообщение в чате успешна изменено"
                    };
                }

                return new
                {
                    success = false,
                    message = "Сообщение не были изменено"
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