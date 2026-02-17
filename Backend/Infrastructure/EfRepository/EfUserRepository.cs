using System;
using System.Diagnostics.Metrics;
using System.Threading;

using Application.Users;

using Contracts.DTO;

using Domain.Interface;
using Domain.Model;

using Infrastructure.Data;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EfRepository
{
    public class EfUserRepository : IUserRepository
    {
        private readonly DbContextPGAEK _context;

        public EfUserRepository(DbContextPGAEK context)
        {
            _context = context;
        }
        private string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("Password cannot be null or empty", nameof(password));
            }
            return BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);
        }
        public async Task<int> CreateUser(string email, CancellationToken cancellationToken = default)
        {
            try
            {
                var emailParam = new SqlParameter("@Email", email ?? (object)DBNull.Value);

                var result = await _context.Database
                    .SqlQueryRaw<int>("EXEC UserCreate @Email", emailParam)
                    .ToListAsync(cancellationToken);

                return result.FirstOrDefault();
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("❌ Операция создания пользователя отменена");
                return -1;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при создании пользователя: {ex.Message}");
                return -1;
            }
        }
        public async Task<int> GetIdToEmail(string email, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(email))
            {
                throw new ArgumentException("Email cannot be null or empty", nameof(email));
            }

            try
            {
                var user = await _context.Users
                    .Where(u => u.Email == email)
                    .Select(u => new { u.UserID })
                    .FirstOrDefaultAsync(cancellationToken);

                return user?.UserID ?? 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Ошибка при поиске пользователя {email}: {ex.Message}");
                Console.WriteLine($"[ERROR] Stack trace: {ex.StackTrace}");
                throw; 
            }
        }

        public async Task<bool> SaveCode(int userId, int code, CancellationToken cancellationToken = default)
        {
            try
            {
                var userIdParam = new SqlParameter("@UserID", userId);
                var codeParam = new SqlParameter("@Code", code);

                var result = await _context.Database
                    .SqlQueryRaw<string>("EXEC CreateCode @UserID, @Code", userIdParam, codeParam)
                    .ToListAsync(cancellationToken);

                return result.FirstOrDefault()?.Contains("отправлен") == true;
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("❌ Операция сохранения кода отменена");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Ошибка сохранения кода: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> CheckCode(int id, int code, CancellationToken cancellationToken = default)
        {
            try
            {
                var exists = await _context.CodeReady
                    .AnyAsync(
                        c => c.UserID == id
                            && c.Code == code,
                        cancellationToken
                    );

                return exists;
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("❌ Операция проверки кода отменена");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Ошибка проверки кода: {ex.Message}");
                return false;
            }
        }

        public async Task<RegistrationUserResult> RegistrationUser(RegistrationUserDto userDto,CancellationToken cancellationToken = default)
        {
            try
            {
                var userId = await GetIdToEmail(userDto.Email, cancellationToken);

                if (userId == 0)
                {
                    return new RegistrationUserResult
                    {
                        Success = false,
                        Message = "Пользователь не найден"
                    };
                }

                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.UserID == userId, cancellationToken);

                if (user == null)
                {
                    return new RegistrationUserResult
                    {
                        Success = false,
                        Message = "Пользователь не найден"
                    };
                }
                user.Login = userDto.Login;
                user.Password = HashPassword(userDto.Password);
                user.Description = userDto.Description;
                user.TagUser = userDto.TagUser;
                await _context.SaveChangesAsync(cancellationToken);

                return new RegistrationUserResult
                {
                    Success = true,
                    Message = "Регистрация успешно завершена"
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] RegistrationUser: {ex.Message}");
                return new RegistrationUserResult
                {
                    Success = false,
                    Message = "Ошибка регистрации"
                };
            }
        }
        public async Task<bool> ResetPassword(int id, string password, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("Password cannot be null or empty", nameof(password));
            }

            try
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.UserID == id, cancellationToken);

                if (user == null)
                {
                    return false;
                }
                user.Password = HashPassword(password);

                await _context.SaveChangesAsync(cancellationToken);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Ошибка при сбросе пароля для пользователя ID {id}: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteCode(int id ,CancellationToken cancellationToken = default)
        {
            var codeRecord = await _context.CodeReady
        .FirstOrDefaultAsync(c => c.UserID == id, cancellationToken);

            if (codeRecord == null)
                return false;

            _context.CodeReady.Remove(codeRecord);
            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<bool> DeleteUser(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.UserID == id, cancellationToken);

                if (user == null)
                    return false;

                _context.Users.Remove(user);
                await _context.SaveChangesAsync(cancellationToken);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public async Task<bool> CheckPassword(int id, string password, CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(password))
                    return false;

                var user = await _context.Users
                    .Where(u => u.UserID == id)
                    .Select(u => new { u.Password })
                    .FirstOrDefaultAsync(cancellationToken);

                if (user == null)
                    return false;

                return BCrypt.Net.BCrypt.Verify(password, user.Password);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Ошибка проверки пароля: {ex.Message}");
                return false;
            }
        }
        public async Task<User?> GetUserById(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.UserID == id, cancellationToken);
        }
        public async Task<string?> GetUserEmail(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Users
                .Where(u => u.UserID == id)
                .Select(u => u.Email)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<List<GetUser>> GetUsersAll(CancellationToken cancellationToken = default)
        {
            var users = await _context.Users
                .Select(u => new GetUser
                {
                    Id = u.UserID,
                    Login = u.Login,
                    Description = u.Description,
                    TagUser = u.TagUser
                })
                .ToListAsync(cancellationToken);

            return users;
        }

        public async Task<GetUser?> GetUser(string email, CancellationToken cancellationToken = default)
        {
            return await _context.Users
                   .Where(u => u.Email == email)
                   .Select(u => new GetUser
                   {
                   Id = u.UserID,
                   Login = u.Login,
                   TagUser= u.TagUser,
                   Description = u.Description})
                   .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<bool> ChangeUser(UpdateUser user, CancellationToken cancellationToken = default)
        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.UserID == user.Id, cancellationToken);

            if (existingUser == null)
                return false; 

            existingUser.Login = user.Login ?? existingUser.Login;
            existingUser.Description = user.Description ?? existingUser.Description;
            existingUser.TagUser = user.TagUser ?? existingUser.TagUser;

            await _context.SaveChangesAsync(cancellationToken);

            return true;

        }
        public async Task<bool> ChangeEmail(int id,string email, CancellationToken cancellationToken = default)
        {
            var emailExists = await _context.Users
       .AnyAsync(
           u => u.Email == email && u.UserID != id,
           cancellationToken
       );

            if (emailExists)
                return false;
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.UserID == id, cancellationToken);

            if (existingUser == null)
                return false;

            existingUser.Email = email;

            await _context.SaveChangesAsync(cancellationToken);

            return true;

        }
    }
}