using Microsoft.Extensions.Configuration;


namespace AgroMarket_Console_App.Util
{
    public static class PropertyUtil
    {
        // Reads appsettings.json once, the first time it is used.
        private static readonly IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        // Returns the connection string stored under "ConnectionStrings:AgroMarket".
        public static string GetPropertyString()
        {
            string connectionString = configuration.GetConnectionString("AgroMarket");

            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException("Connection string 'AgroMarket' is missing in appsettings.json.");

            return connectionString;
        }
    }
}
