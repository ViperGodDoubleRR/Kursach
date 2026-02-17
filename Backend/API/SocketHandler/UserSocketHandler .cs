//{====================================================================}
//{ Модуль MessageSocketHandler.cs}
//{ гр.П41 }
//{ Разработчик: Куприянович А.П }
//{ Модифицирован: 05.12.2025 }
//{ --------------------------------------------------------------------}
//{модуль связанный с пользовательскими данными
//{ ********************************************************************}  
using System.Text.Json;

using API.Interface;
using API.Model;

using Application.User;
using Application.Users;
using Contracts.DTO;

using MediatR;

namespace API.SocketHandler
{
    public class UserSocketHandler : ISocketHandler
    {
        private readonly IMediator _mediator;

        public UserSocketHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public string Entity => "user";

        public async Task<object?> HandleActionAsync(WebSocketMessage message)
        {
            return message.Action?.ToLower() switch
            {
                "send-code-newuser" => await SendCodeNewUser(message),
                "verify-code" => await CheckCode(message),
                "registration-user" => await RegistrationUser(message),
                "send-code-reset" => await SendCode(message),
                "delete-user-code" => await DeleteCodeAndUser(message),
                "reset-password" => await ResetPassword(message),
                "check-password" => await CheckPassword(message),
                "get-user" => await GetUser(message),
                "change-user" => await ChangeUser(message),
                "change-email" => await ChangeEmail(message),
                "get-users-all" => await GetUsersAll(message),
                "get-user-email" => await GetUserEmail(message),
                _ => new { error = $"Unknown action: {message.Action}" }
            };
        }

        private async Task<object?> SendCodeNewUser(WebSocketMessage message)
        {
            try
            {
                var commandData = JsonSerializer.Deserialize<Userdto>(message.Data.ToString());

                if (string.IsNullOrWhiteSpace(commandData?.Email))
                {
                    return new { error = "Email is required" };
                }

                var command = new SendCodeNewUserCommand(commandData.Email);
                var code = await _mediator.Send(command);
                return code;
            }
            catch (JsonException)
            {
                return false;
            }
        }

        private async Task<object?> CheckCode(WebSocketMessage message)
        {
            try
            {
                var commandData = JsonSerializer.Deserialize<CheckCode>(message.Data.GetRawText());

                if (commandData == null ||
                    !int.TryParse(commandData.Code, out var code))
                {
                    return new { success = false };
                }

                var command = new CheckCodeCommand(commandData.Email, code);
                var isValid = await _mediator.Send(command);

                return new { success = isValid };
            }
            catch (JsonException)
            {
                return new { success = false };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Ошибка проверки кода: {ex.Message}");
                return new { success = false };
            }
        }
        private async Task<object?> RegistrationUser(WebSocketMessage message)
        {
            try
            {
                var json = message.Data is JsonElement el
                    ? el.GetRawText()
                    : message.Data.ToString();

                var dto = JsonSerializer.Deserialize<RegistrationUserDto>(json);

                if (dto == null ||
                    string.IsNullOrWhiteSpace(dto.Email) ||
                    string.IsNullOrWhiteSpace(dto.Login) ||
                    string.IsNullOrWhiteSpace(dto.Password))
                {
                    return new { success = false, error = "Некорректные данные" };
                }

                var command = new RegistrationUserCommand(dto);
                var result = await _mediator.Send(command);

                return new
                {
                    success = result.Success,
                    message = result.Message,
                    email = dto.Email
                };
            }
            catch (JsonException)
            {
                return new { success = false, error = "Invalid JSON" };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] RegistrationUser: {ex.Message}");
                return new { success = false, error = "Internal server error" };
            }
        }


        private async Task<object?> DeleteCodeAndUser(WebSocketMessage message)
        {
            try
            {
                var commandData = JsonSerializer.Deserialize<EmailResponse>(message.Data.ToString());

                if (commandData == null)
                {
                    return "Нет данных";
                }

                var command = new DeleteUserAndCodeCommand(commandData.Email);
                var code = await _mediator.Send(command);
                return code;
            }
            catch (JsonException)
            {
                return new { error = "Invalid JSON format" };
            }
        }

        private async Task<object?> SendCode(WebSocketMessage message)
        {
            try
            {
                var commandData = JsonSerializer.Deserialize<EmailResponse>(message.Data.ToString());

                if (commandData == null)
                {
                    return new { success = false, error = "Нет данных" };
                }

                var command = new SendCodeCommand(commandData.Email);
                var code = await _mediator.Send(command);

                return new
                {
                    success = true,
                    message = "Code sent successfully",
                    email = commandData.Email
                };
            }
            catch (JsonException)
            {
                return new
                {
                    success = false,
                    error = "Invalid JSON format"
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Ошибка отправки кода: {ex.Message}");
                return new
                {
                    success = false,
                    error = $"Internal server error: {ex.Message}"
                };
            }
        }

        private async Task<object?> ResetPassword(WebSocketMessage message)
        {
            try
            {
                var commandData = JsonSerializer.Deserialize<ResetPassword>(message.Data.ToString());
                if (commandData == null ||
                    string.IsNullOrEmpty(commandData.Email) ||
                    string.IsNullOrEmpty(commandData.Password))
                {
                    return new
                    {
                        success = false,
                        error = "Email, Code and Password are required"
                    };
                }
                var command = new ResetPasswordCommand(commandData.Email, commandData.Password);
                var result = await _mediator.Send(command);
                return new
                {
                    success = true,
                    message = result,
                };
            }
            catch (JsonException)
            {
                return new
                {
                    success = false,
                    error = "Invalid JSON format"
                };
            }
        }
        private async Task<object?> CheckPassword(WebSocketMessage message)
        {
            try
            {
                var commandData = JsonSerializer.Deserialize<CheckPassword>(message.Data.ToString());

                if (commandData == null ||
                    string.IsNullOrEmpty(commandData.Email) ||
                    string.IsNullOrEmpty(commandData.Password))
                {
                    return new
                    {
                        success = false,
                        error = "Email and Password are required"
                    };
                }

                var command = new CheckPasswordCommand(commandData.Email, commandData.Password);
                var isValid = await _mediator.Send(command);

                return new
                {
                    success = isValid,
                    message="Успех"
                };
            }
            catch (JsonException)
            {
                return new
                {
                    success = false,
                    error = "Invalid JSON format"
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Ошибка проверки пароля: {ex.Message}");
                return new
                {
                    success = false,
                    error = $"Internal server error: {ex.Message}"
                };
            }
        }
        private async Task<object?> GetUser(WebSocketMessage message)
        {
            try
            {
                var commandData = JsonSerializer.Deserialize<EmailResponse>(
                    message.Data.ToString()
                );

                if (commandData == null || string.IsNullOrWhiteSpace(commandData.Email))
                {
                    return new
                    {
                        success = false,
                        error = "Email is required"
                    };
                }

                var command = new GetUserCommand(commandData.Email);
                var user = await _mediator.Send(command);

                if (user == null)
                {
                    return new
                    {
                        success = false,
                        message = "Пользователь не найден"
                    };
                }

                return new
                {
                    success = true,
                    message = user
                };
            }
            catch (JsonException)
            {
                return new
                {
                    success = false,
                    error = "Invalid JSON format"
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetUser error: {ex.Message}");
                return new
                {
                    success = false,
                    error = "Internal server error"
                };
            }
        }
        private async Task<object?> ChangeUser(WebSocketMessage message)
        {
            try
            {
                var commandData = JsonSerializer.Deserialize<UpdateUser>(
                    message.Data.GetRawText()
                );

                if (commandData == null || commandData.Id<0
                    || string.IsNullOrWhiteSpace(commandData.Login))
                {
                    return new
                    {
                        success = false,
                        error = "Неправильные данные для изменения пользователя"
                    };
                }

                var command = new ChangeUserCommand(commandData);
                var isValid = await _mediator.Send(command);

                if (isValid)
                {
                    return new
                    {
                        success = true,
                        message = "Данные пользователя были изменены"
                    };
                }

                return new
                {
                    success = false,
                    message = "Данные пользователя были неправильные"
                };
            }
            catch (JsonException)
            {
                return new
                {
                    success = false,
                    error = "Invalid JSON format"
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetUser error: {ex.Message}");
                return new
                {
                    success = false,
                    error = "Internal server error"
                };
            }
        }
        private async Task<object?> ChangeEmail(WebSocketMessage message)
        {
            try
            {
                var commandData = JsonSerializer.Deserialize<ChangeEmail>(
                    message.Data.GetRawText()
                );

                if (commandData == null || string.IsNullOrEmpty(commandData.OldEmail) 
                    || string.IsNullOrEmpty(commandData.NewEmail))
                {
                    return new
                    {
                        success = false,
                        error = "Неправильные данные для изменения Email"
                    };
                }

                var command = new ChangeEmailCommand(commandData);
                var isValid = await _mediator.Send(command);

                if (isValid)
                {
                    return new
                    {
                        success = true,
                        message = "Email пользователя был изменен"
                    };
                }

                return new
                {
                    success = false,
                    message = "Email пользователя был неправильный"
                };
            }
            catch (JsonException)
            {
                return new
                {
                    success = false,
                    error = "Invalid JSON format"
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetUser error: {ex.Message}");
                return new
                {
                    success = false,
                    error = "Internal server error"
                };
            }
        }
        private async Task<object?> GetUsersAll(WebSocketMessage message)
        {
            try
            {
                var command = new GetUsersCommand();
                var users = await _mediator.Send(command);

                if (users!=null)
                {
                    return new
                    {
                        success = true,
                        message = users
                    };
                }

                return new
                {
                    success = false,
                    message = "Пользователи были не выведены"
                };
            }
            catch (JsonException)
            {
                return new
                {
                    success = false,
                    error = "Invalid JSON format"
                };
            }
        }
        private async Task<object?> GetUserEmail(WebSocketMessage message)
        {
            try
            {
                int id = JsonSerializer.Deserialize<int>(message.Data.ToString());
                var command = new GetUserEmailCommand(id);
                var email = await _mediator.Send(command);

                if (email!=null)
                {
                    return new
                    {
                        success = true,
                        message = email
                    };
                }

                return new
                {
                    success = false,
                    message = "Пользователь не найден"
                };
            }
            catch (JsonException)
            {
                return new
                {
                    success = false,
                    error = "Invalid JSON format"
                };
            }
        }
    }
}