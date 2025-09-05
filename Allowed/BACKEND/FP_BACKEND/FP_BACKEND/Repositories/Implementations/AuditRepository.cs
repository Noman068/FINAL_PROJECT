using FP_BACKEND.DBhelper.Connection;
using FP_BACKEND.Models.Domain;
using FP_BACKEND.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;


namespace FP_BACKEND.Repositories.Implementations
{

    public class AuditRepository : IAuditRepository
    {
        private readonly ISqlConnectionFactory _factory;
        public AuditRepository(ISqlConnectionFactory factory) { _factory = factory; }


        public async Task LogAuditAsync(string action, bool status ,string details, int userId)
        {
            try
            {
                using var conn = _factory.CreateConnection();
                var db = (SqlConnection)conn;
                await db.OpenAsync();
                using var cmd = (SqlCommand)db.CreateCommand();
                cmd.CommandText = "STP_INSERT_AUDITLOG";
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.Add(new SqlParameter("@Action", action));
                cmd.Parameters.Add(new SqlParameter("@Status", status));
                cmd.Parameters.Add(new SqlParameter("@_time", DateTime.Now));
                cmd.Parameters.Add(new SqlParameter("@Details", details));
                cmd.Parameters.Add(new SqlParameter("@UserId", userId));
                await cmd.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                
                Console.WriteLine($"Error logging activity: {ex.Message}");
            }
        }

    }
}


