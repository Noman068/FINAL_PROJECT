using System.Data;

namespace FP_BACKEND.DBhelper.Connection
{
    public interface ISqlConnectionFactory
    {

        IDbConnection CreateConnection();

    }
}
