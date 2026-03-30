using System;
using MySql.Data.MySqlClient;

namespace FleetManager.Services
{
    public class DashboardRepository
    {
        private readonly DatabaseService _dbService;

        public DashboardRepository(DatabaseService dbService)
        {
            _dbService = dbService;
        }

        public int GetTotalVehicles()
        {
            try
            {
                using var connection = _dbService.GetConnection();
                connection.Open();
                string query = "SELECT COUNT(*) FROM vehicules";
                using var cmd = new MySqlCommand(query, connection);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public decimal GetTotalCarburant()
        {
            try
            {
                using var connection = _dbService.GetConnection();
                connection.Open();
                string query = "SELECT SUM(carburant) FROM historique";
                using var cmd = new MySqlCommand(query, connection);
                var result = cmd.ExecuteScalar();
                return result == DBNull.Value ? 0 : Convert.ToDecimal(result);
            }
            catch (Exception)
            {
                return 0;
            }
        }
        
        public int GetTotalDistance()
        {
            try
            {
                using var connection = _dbService.GetConnection();
                connection.Open();
                string query = "SELECT SUM(distance) FROM historique";
                using var cmd = new MySqlCommand(query, connection);
                var result = cmd.ExecuteScalar();
                return result == DBNull.Value ? 0 : Convert.ToInt32(result);
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public decimal GetTotalCost()
        {
            try
            {
                using var connection = _dbService.GetConnection();
                connection.Open();
                // Cost = sum(history.carburant * vehicule.prix_litre)
                string query = @"
                    SELECT SUM(h.carburant * v.prix_litre) 
                    FROM historique h
                    INNER JOIN vehicules v ON h.vehicule_id = v.vehicule_id";
                using var cmd = new MySqlCommand(query, connection);
                var result = cmd.ExecuteScalar();
                return result == DBNull.Value ? 0 : Convert.ToDecimal(result);
            }
            catch (Exception)
            {
                return 0;
            }
        }
    }
}
