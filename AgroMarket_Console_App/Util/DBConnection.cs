using System.Data;
using Microsoft.Data.SqlClient;


namespace AgroMarket_Console_App.Util
{
    public static class DBConnection
    {
        private static SqlConnection connection;

        // Returns the shared connection, creating and opening it when needed.
        public static SqlConnection GetConnection()
        {
            if (connection == null)
            {
                connection = new SqlConnection(PropertyUtil.GetPropertyString());
            }

            if (connection.State == ConnectionState.Closed)
            {
                connection.Open();
            }

            return connection;
        }

        // Closed once when the application exits.
        public static void CloseConnection()
        {
            if (connection != null && connection.State != ConnectionState.Closed)
            {
                connection.Close();
            }
        }
    }
}