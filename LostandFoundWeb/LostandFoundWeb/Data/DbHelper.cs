using Microsoft.Data.SqlClient;
using System.Data;

namespace LostandFoundWeb.Data
{
    public class DbHelper
    {
        private readonly string _connectionString;

        public DbHelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public DataTable ExecuteQuery(string query, SqlParameter[]? parameters = null)
        {
            // Phase 1: Member 2 writes code here - Open connection using GetConnection(), run parameterized SELECT query via SqlDataAdapter, and return filled DataTable
            throw new NotImplementedException();
        }

        public int ExecuteNonQuery(string query, SqlParameter[]? parameters = null)
        {
            // Phase 1: Member 2 writes code here - Open connection using GetConnection(), run parameterized INSERT/UPDATE/DELETE via SqlCommand, and return affected rows
            throw new NotImplementedException();
        }

        public void LogAudit(int userId, string actionDescription)
        {
            // Phase 1: Member 2 writes code here - Insert a record into Audit_log (Date, Time, etc.) whenever a user logs in, submits a report, or approves/rejects a claim
            throw new NotImplementedException();
        }
    }
}