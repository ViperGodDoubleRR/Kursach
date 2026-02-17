using Application.Users;

using Contracts.DTO;

using Domain.Model;

namespace Domain.Interface
{
    public interface IUserRepository
    {
        Task<int> CreateUser(string email, CancellationToken cancellationToken = default);
        Task<int> GetIdToEmail(string email, CancellationToken cancellationToken = default);
        Task<bool> SaveCode(int userId, int code, CancellationToken cancellationToken = default);
        Task<bool> CheckCode(int id, int code, CancellationToken cancellationToken = default);
        Task<RegistrationUserResult> RegistrationUser(RegistrationUserDto user,CancellationToken cancellationToken = default);
        Task<bool> ResetPassword(int id,string password, CancellationToken cancellationToken = default);
        Task<bool> CheckPassword(int id, string password, CancellationToken cancellationToken = default);
        Task<string> GetUserEmail(int id, CancellationToken cancellationToken = default);

        Task<User?> GetUserById(int id, CancellationToken cancellationToken = default);
        Task<List<GetUser>> GetUsersAll(CancellationToken CancellationToken = default);
        Task<GetUser?> GetUser(string email, CancellationToken cancellation = default);
        Task<bool> ChangeUser(UpdateUser user, CancellationToken cancellation = default);
        Task<bool> ChangeEmail(int id,string email, CancellationToken cancellation = default);
        Task<bool> DeleteCode(int id,CancellationToken cancellationToken = default);
        Task<bool> DeleteUser(int id, CancellationToken cancellationToken = default);
    }
}