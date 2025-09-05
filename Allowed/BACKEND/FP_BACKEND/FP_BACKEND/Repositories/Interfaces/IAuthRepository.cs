using FP_BACKEND.Models.Domain;

namespace FP_BACKEND.Repositories.Interfaces
{
    public interface IAuthRepository
    {

        Task<User> GetUserByEmailAsync(string email,string password);
        Task<string> GetRoleAsync(int roleid);
        Task<int> CreateUserAsync(string firstname, string lastname, string passwordHash, string address, string email, string phone, int roleId);

        Task<int> GivivngRole(string rolename);

    }
}
