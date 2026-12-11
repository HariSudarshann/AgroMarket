using Microsoft.Data.SqlClient;

namespace AgroMarket_Console_App.Dao
{
    public class DatabaseContext
    {
        // Static so that several service objects share one open transaction.
        private static SqlTransaction transaction;

        private readonly SqlConnection connection;

        public DatabaseContext(SqlConnection connection)
        {
            this.connection = connection;
        }

        public void BeginTransaction()
        {
            transaction = connection.BeginTransaction();
        }

        public void Commit()
        {
            if (transaction == null) return;
            transaction.Commit();
            transaction.Dispose();
            transaction = null;
        }

        public void Rollback()
        {
            if (transaction == null) return;
            transaction.Rollback();
            transaction.Dispose();
            transaction = null;
        }

        // Runs a SELECT and maps each row with the given function. Always uses parameters.
        public List<T> Query<T>(string sql, Func<SqlDataReader, T> map, params SqlParameter[] parameters)
        {
            try
            {
                var results = new List<T>();
                using var cmd = CreateCommand(sql, parameters);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    results.Add(map(reader));
                }
                return results;
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException($"Database query failed: {ex.Message}", ex);
            }
        }

        // Runs INSERT, UPDATE or DELETE and returns the number of rows affected.
        public int Execute(string sql, params SqlParameter[] parameters)
        {
            try
            {
                using var cmd = CreateCommand(sql, parameters);
                return cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException($"Database command failed: {ex.Message}", ex);
            }
        }

        // Runs a command that returns one value, such as SCOPE_IDENTITY().
        public object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            try
            {
                using var cmd = CreateCommand(sql, parameters);
                return cmd.ExecuteScalar();
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException($"Database command failed: {ex.Message}", ex);
            }
        }

        private SqlCommand CreateCommand(string sql, SqlParameter[] parameters)
        {
            var cmd = new SqlCommand(sql, connection, transaction);
            if (parameters != null && parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }
            return cmd;
        }
    }
}
