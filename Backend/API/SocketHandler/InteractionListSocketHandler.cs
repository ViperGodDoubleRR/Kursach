//{====================================================================}
//{ Модуль InteractionListSocketHandler.cs}
//{ гр.П41 }
//{ Разработчик: Куприянович А.П }
//{ Модифицирован: 05.12.2025 }
//{ --------------------------------------------------------------------}
//{модуль для получения и обновления списков взаимодействий
//пользователя (друзья, чёрный список)
//{ ********************************************************************}  
using System.Text.Json;
using API.Interface;
using API.Model;

using Application.InteractionList;

using Contracts.DTO;

using MediatR;

namespace API.SocketHandler
{
    public class InteractionListSocketHandler : ISocketHandler
    {
        private readonly IMediator _mediator;

        public InteractionListSocketHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public string Entity => "interactionlist";

        public async Task<object?> HandleActionAsync(WebSocketMessage message)
        {
            return message.Action?.ToLower() switch
            {
                "toggle-friend" => await ToggleFriend(message),
                "toggle-blacklist" => await ToggleBlackList(message),
                "get-users-friend" => await GetUsersFriend(message),
                _ => new { error = $"Unknown action: {message.Action}" }
            };
        }

        private async Task<object?> ToggleFriend(WebSocketMessage message)
        {
            try
            {
                var commandData = JsonSerializer.Deserialize<InteractionFriend>(
                    message.Data.GetRawText()
                );

                if (commandData == null || commandData.MyId <= 0 || commandData.OtherId<=0)
                {
                    return new
                    {
                        success = false,
                        message = "Неправильные id для добавление в  список друзей"
                    };
                }

                var command = new ToggleFriendCommand(commandData);
                var response = await _mediator.Send(command);
                return new
                {
                    success = true,
                    message = response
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
        private async Task<object?> ToggleBlackList(WebSocketMessage message)
        {
            try
            {
                var commandData = JsonSerializer.Deserialize<InteractionFriend>(
                    message.Data.GetRawText()
                );

                if (commandData == null || commandData.MyId <= 0 || commandData.OtherId<=0)
                {
                    return new
                    {
                        success = false,
                        message = "Неправильные id для добавление в  список друзей"
                    };
                }

                var command = new ToggleBlackListCommand(commandData);
                var response = await _mediator.Send(command);
                return new
                {
                    success = true,
                    message = response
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
        private async Task<object?> GetUsersFriend(WebSocketMessage message)
        {
            try
            {
                var commandData = JsonSerializer.Deserialize<int>(message.Data.GetRawText());
                if (commandData <=0)
                    return new { success = false, message = "Некорректные данные" };

                var command = new GetUsersFriendCommand(commandData);
                var response = await _mediator.Send(command);

                return response.GetUsersInteractionList.Any()
    ? new
    {
        success = true,
        data = response.GetUsersInteractionList
    }
    : new
    {
        success = true,
        data = Array.Empty<GetUserInteractionList.GetUserInteraction>(),
        message = "У пользователя нет друзей"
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