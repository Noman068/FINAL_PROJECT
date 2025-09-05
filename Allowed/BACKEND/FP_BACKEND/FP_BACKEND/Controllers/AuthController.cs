using FP_BACKEND.Models.Domain;
using FP_BACKEND.Models.DTOs;
using FP_BACKEND.Services.Implementations;
using FP_BACKEND.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;



namespace FP_BACKEND.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IAuditService _auditLogService;


        public AuthController(IAuthService authService)
        {
            _authService = authService;
           
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            try
            {
                var result = await _authService.LoginAsync(req.email, req.Password);
                if (result.token == null)
                {
                    return Unauthorized();
                }

               User userDetails = result.user;

                await _auditLogService.LogAuditAsync("Login", true, $"Successful login for user {userDetails.Firstname} {userDetails.Lastname}",userDetails.UserId);

                return Ok(new AuthResponse { Token = result.token,Firstname=userDetails.Firstname,Lastname=userDetails.Lastname,Role = result.role,RoleId=userDetails.RoleId});
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during login for user {req.email}: {ex.Message}");
                throw;
            }
        }

        [HttpPost("signup")]
        [AllowAnonymous]
        public async Task<IActionResult> Signup([FromBody] SignupRequest req)
        {
            try
            {
                SignupResponse result = await _authService.SignupAsync(req);
                if (result.Success)
                {
                    await _auditLogService.LogAuditAsync("Signup", true, $"New user registered: {req.Firstname+" "+req.Lastname}, Role: {req.RoleId}", result.id);
                    return Ok(result);
                }
                else
                {
  
                    return BadRequest(result);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
