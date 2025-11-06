using Microsoft.Extensions.Configuration;

namespace PrasadEndHospital.Common.Common
{
    public class DatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("PrasadEntHospitalDBConnection")
                ?? throw new InvalidOperationException("Database connection string not found in appsettings.json.");
        }
    }
}
