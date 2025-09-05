using FP_BACKEND.Models.Domain;

namespace FP_BACKEND.Repositories.Interfaces
{
    public interface IAuditRepository
    {
        Task LogAuditAsync(string action, bool status,string details, int userId);
    }
}
