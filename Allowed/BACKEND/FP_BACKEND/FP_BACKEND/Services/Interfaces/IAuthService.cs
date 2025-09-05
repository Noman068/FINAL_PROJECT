using FP_BACKEND.Models.Domain;
using FP_BACKEND.Models.DTOs;

namespace FP_BACKEND.Services.Interfaces
{
    public interface IAuthService
    {

        Task<(string token, User user,string role)> LoginAsync(string email, string password);
        Task<SignupResponse> SignupAsync(SignupRequest request);

        Task<int> GivivngRoleID(string rolename);
    }
}
