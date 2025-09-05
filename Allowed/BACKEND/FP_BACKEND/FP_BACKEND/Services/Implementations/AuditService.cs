using FP_BACKEND.DBhelper.Connection;
using FP_BACKEND.Models.Domain;
using FP_BACKEND.Repositories.Interfaces;
using FP_BACKEND.Services.Interfaces;

namespace FP_BACKEND.Services.Implementations
{
    public class AuditService : IAuditService
    {
        
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IAuditRepository _auditReository;

        public AuditService( IHttpContextAccessor httpContextAccessor,IAuditRepository auditRepository)
        {
            
            _httpContextAccessor = httpContextAccessor;
            _auditReository = auditRepository;
            
        }

        public async Task LogAuditAsync(string action, bool performed, string details, int userId)
        {
            try
            {
                

                // Try to get user info from current context
                if (_httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated == true)
                {
                    await _auditReository.LogAuditAsync(action, performed, details, userId);

                }

               
            }
            catch (Exception ex)
            {
                // Log error but don't throw to avoid breaking the main functionality
                Console.WriteLine($"Error logging activity: {ex.Message}");
            }
        }


    }
}
