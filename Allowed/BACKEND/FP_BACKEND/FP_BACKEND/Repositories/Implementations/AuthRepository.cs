using FP_BACKEND.DBhelper.Connection;
using FP_BACKEND.Models.Domain;
using FP_BACKEND.Repositories.Interfaces;
using System.Data;
using System.Data.Common;

namespace FP_BACKEND.Repositories.Implementations
{
    public class AuthRepository : IAuthRepository
    {

        private readonly ISqlConnectionFactory _connectionFactory;

        public AuthRepository(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<User> GetUserByEmailAsync(string email,string password)
        {
            using var conn = _connectionFactory.CreateConnection();
            var db = (DbConnection)conn;
            await db.OpenAsync();
            using var cmd = db.CreateCommand();


            cmd.CommandText = "STP_FETCH_USER";
            cmd.CommandType = CommandType.StoredProcedure;
            AddParam(cmd, "@email", email);
            AddParam(cmd, "@USERPASSWORD", password);
            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                Console.WriteLine(reader);
                return new User
                {
                    UserId = reader.GetInt32(0),
                    Firstname = reader.GetString(1),
                    Lastname = reader.GetString(2),
                    address = reader.GetString(4),
                    email = reader.GetString(5),
                    phone = reader.GetString(6),
                    RoleId = reader.GetInt32(7)

                };
            }
            return null;
        }

        public async Task<int> GivivngRole(string rolename)
        {
            using var conn = _connectionFactory.CreateConnection();
            var db = (DbConnection)conn;
            await db.OpenAsync();
            using var cmd = db.CreateCommand();
            cmd.CommandText = "STP_FETCH_ID_BY_ROLE";
            cmd.CommandType = CommandType.StoredProcedure;
            AddParam(cmd, "@role", rolename);
            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return reader.GetInt32(0);
            }
            else
            {
                               return -1;
            }
        }

        public async Task<string> GetRoleAsync(int roleid)
        {
            using var conn = _connectionFactory.CreateConnection();
            var db = (DbConnection)conn;
            await db.OpenAsync();
            using var cmd = db.CreateCommand();


            cmd.CommandText = "STP_FETCH_ROLE_BY_ID";
            cmd.CommandType = CommandType.StoredProcedure;
            AddParam(cmd, "@id", roleid);
            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return reader.GetString(1);
            }
            return null;
        }

       

        public async Task<int> CreateUserAsync(string firstname,string lastname, string passwordHash,string address,string email,string phone, int roleId)
        {
            using var conn = _connectionFactory.CreateConnection();
            var db = (DbConnection)conn;
            await db.OpenAsync();
            using var cmd = db.CreateCommand();

            cmd.CommandText = "STP_CREATE_USER";
            cmd.CommandType = CommandType.StoredProcedure;
            AddParam(cmd, "@fname", firstname);
            AddParam(cmd, "@lname", lastname);
            AddParam(cmd, "@userPassword", passwordHash);
            AddParam(cmd, "@RoleuserAddress", address);
            AddParam(cmd, "@email", email);
            AddParam(cmd, "@phone", phone);
            AddParam(cmd, "@roleId", roleId);

            var result = await cmd.ExecuteNonQueryAsync();
            return result;
        }

        private static void AddParam(IDbCommand cmd, string name, object value)
        {
            var p = cmd.CreateParameter();
            p.ParameterName = name;
            p.Value = value ?? DBNull.Value; // Ensure nulls are handled
            cmd.Parameters.Add(p);
        }

    }
}
