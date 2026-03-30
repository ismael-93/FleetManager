using System;
using System.Collections.Generic;
using FleetManager.Models;
using MySql.Data.MySqlClient;

namespace FleetManager.Services
{
    public class HistoryRepository
    {
        private readonly DatabaseService _dbService;

        public HistoryRepository(DatabaseService dbService)
        {
            _dbService = dbService;
        }

        public List<Historique> GetHistoryForVehicle(int vehicleId)
        {
            var list = new List<Historique>();
            try
            {
                using var connection = _dbService.GetConnection();
                connection.Open();

                string query = "SELECT * FROM historique WHERE vehicule_id = @id ORDER BY date_saisie DESC";
                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", vehicleId);

                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Historique
                    {
                        HistoId = reader.GetInt32("histo_id"),
                        Carburant = reader.GetDecimal("carburant"),
                        Distance = reader.GetInt32("distance"),
                        VehiculeId = reader.GetInt32("vehicule_id"),
                        DateSaisie = reader.GetDateTime("date_saisie")
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return list;
        }

        public bool AddHistoryEntry(Historique h)
        {
            try
            {
                using var connection = _dbService.GetConnection();
                connection.Open();
                
                // Add the history entry
                string queryInsert = "INSERT INTO historique (carburant, distance, vehicule_id, date_saisie) " +
                                     "VALUES (@carburant, @distance, @vehicule_id, @date_saisie)";
                using var cmdInsert = new MySqlCommand(queryInsert, connection);
                cmdInsert.Parameters.AddWithValue("@carburant", h.Carburant);
                cmdInsert.Parameters.AddWithValue("@distance", h.Distance);
                cmdInsert.Parameters.AddWithValue("@vehicule_id", h.VehiculeId);
                cmdInsert.Parameters.AddWithValue("@date_saisie", h.DateSaisie == default ? DateTime.Now : h.DateSaisie);
                
                if (cmdInsert.ExecuteNonQuery() > 0)
                {
                    // Update vehicle mileage
                    string queryUpdate = "UPDATE vehicules SET kilometrage = kilometrage + @distance WHERE vehicule_id = @vehicule_id";
                    using var cmdUpdate = new MySqlCommand(queryUpdate, connection);
                    cmdUpdate.Parameters.AddWithValue("@distance", h.Distance);
                    cmdUpdate.Parameters.AddWithValue("@vehicule_id", h.VehiculeId);
                    
                    cmdUpdate.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return false;
        }
    }
}
