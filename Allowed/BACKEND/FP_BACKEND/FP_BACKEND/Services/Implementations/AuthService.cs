using FP_BACKEND.TokenGenerator;
using FP_BACKEND.Models.DTOs;
using FP_BACKEND.Repositories.Interfaces;
using FP_BACKEND.Services.Interfaces;
using FP_BACKEND.Models.Domain;


namespace FP_BACKEND.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _repo;
        private readonly TokenService _tokenService;

        public AuthService(IAuthRepository repo, TokenService tokenService)
        {
            _repo = repo;
            _tokenService = tokenService;
        }

        public async Task<int> GivivngRoleID(string rolename)
        {
            return await _repo.GivivngRole(rolename);
        }
                



        public async Task<(string token, User user,string role)> LoginAsync(string email, string password)
        {
            if( string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                return (null, null,null);
            }
            
                
                User user = await _repo.GetUserByEmailAsync(email, password);
                string role = await _repo.GetRoleAsync(user.RoleId);
                if (user == null) return (null, null,null);
                var token = _tokenService.GenerateToken(user);
            Console.WriteLine(token);
            Console.WriteLine(user);
                return (token, user, role);
            
         
        }

        public async Task<SignupResponse> SignupAsync(SignupRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.email) || string.IsNullOrWhiteSpace(request.PasswordHash))
            {
                return new SignupResponse
                {
                    Success = false,
                    Message = "Username and password are required"
                };
            }

            if (request.PasswordHash != request.ConfirmPassword)
            {
                return new SignupResponse
                {
                    Success = false,
                    Message = "Passwords do not match"
                };
            }

            if (request.PasswordHash.Length < 6)
            {
                return new SignupResponse
                {
                    Success = false,
                    Message = "Password must be at least 6 characters long"
                };
            }

            var validRoles = new[] { "admin", "clinician", "staff" };

            string role = await _repo.GetRoleAsync(request.RoleId);

            if (!validRoles.Contains(role))
            {
                return new SignupResponse
                {
                    Success = false,
                    Message = "Invalid role. Must be Admin, Clinician, or Staff"
                };
            }

            //if (await _repo.EmailExistsAsync(request.email))
            //{
            //    return new SignupResponse
            //    {
            //        Success = false,
            //        Message = "Email already exists"
            //    };
            //}


            int success = await _repo.CreateUserAsync(request.Firstname,request.Lastname, request.PasswordHash,request.address,request.email,request.phone, request.RoleId);

            if (success != null)
            {
                return new SignupResponse
                {
                    id= success,
                    Success = true,
                    Message = "User created successfully",
                    Firstname = request.Firstname,
                    Lastname = request.Lastname,
                    address = request.address,
                    email = request.email,
                    phone = request.phone,
                    RoleId = request.RoleId
                };
            }
            else
            {
                return new SignupResponse
                {
                    Success = false,
                    Message = "Failed to create user"
                };
            }

        }

    }
}
