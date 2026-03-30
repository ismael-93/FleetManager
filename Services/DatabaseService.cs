using MySql.Data.MySqlClient;

namespace FleetManager.Services
{
    public class DatabaseService
    {
        private const string ConnectionString =
            "Server=localhost;Database=fleet_manager;Uid=root;Pwd=;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }
    }
}
