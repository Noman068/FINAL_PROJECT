using FP_BACKEND.Models.Domain;

namespace FP_BACKEND.Services.Interfaces
{
    public interface IAuditService
    {
        Task LogAuditAsync(string action, bool performed, string details,int userId);
       

    }
}
