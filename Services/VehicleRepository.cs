using System;
using System.Collections.Generic;
using FleetManager.Models;
using MySql.Data.MySqlClient;

namespace FleetManager.Services
{
    public class VehicleRepository
    {
        private readonly DatabaseService _dbService;

        public VehicleRepository(DatabaseService dbService)
        {
            _dbService = dbService;
        }

        public List<Vehicule> GetAllVehicles()
        {
            var list = new List<Vehicule>();
            try
            {
                using var connection = _dbService.GetConnection();
                connection.Open();
                
                string query = "SELECT * FROM vehicules";
                using var command = new MySqlCommand(query, connection);
                using var reader = command.ExecuteReader();
                
                while (reader.Read())
                {
                    list.Add(new Vehicule
                    {
                        VehiculeId = reader.GetInt32("vehicule_id"),
                        Modele = reader.GetString("modele"),
                        Description = reader.IsDBNull(reader.GetOrdinal("description")) ? string.Empty : reader.GetString("description"),
                        Kilometrage = reader.GetInt32("kilometrage"),
                        PrixLitre = reader.GetDecimal("prix_litre"),
                        Immatriculation = reader.GetString("immatriculation")
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return list;
        }

        public bool AddVehicle(Vehicule v)
        {
            try
            {
                using var connection = _dbService.GetConnection();
                connection.Open();

                string query = "INSERT INTO vehicules (modele, description, kilometrage, prix_litre, immatriculation) " +
                               "VALUES (@modele, @description, @kilometrage, @prix_litre, @immatriculation)";
                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@modele", v.Modele);
                command.Parameters.AddWithValue("@description", v.Description);
                command.Parameters.AddWithValue("@kilometrage", v.Kilometrage);
                command.Parameters.AddWithValue("@prix_litre", v.PrixLitre);
                command.Parameters.AddWithValue("@immatriculation", v.Immatriculation);

                return command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public bool UpdateVehicle(Vehicule v)
        {
            try
            {
                using var connection = _dbService.GetConnection();
                connection.Open();

                string query = "UPDATE vehicules SET modele=@modele, description=@description, kilometrage=@kilometrage, " +
                               "prix_litre=@prix_litre, immatriculation=@immatriculation WHERE vehicule_id=@id";
                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", v.VehiculeId);
                command.Parameters.AddWithValue("@modele", v.Modele);
                command.Parameters.AddWithValue("@description", v.Description);
                command.Parameters.AddWithValue("@kilometrage", v.Kilometrage);
                command.Parameters.AddWithValue("@prix_litre", v.PrixLitre);
                command.Parameters.AddWithValue("@immatriculation", v.Immatriculation);

                return command.ExecuteNonQuery() > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool DeleteVehicle(int id)
        {
            try
            {
                using var connection = _dbService.GetConnection();
                connection.Open();

                string query = "DELETE FROM vehicules WHERE vehicule_id=@id";
                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", id);

                return command.ExecuteNonQuery() > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
