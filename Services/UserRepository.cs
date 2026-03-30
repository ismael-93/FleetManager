using System;
using System.Security.Cryptography;
using System.Text;
using FleetManager.Models;
using MySql.Data.MySqlClient;

namespace FleetManager.Services
{
    public class UserRepository
    {
        private readonly DatabaseService _db;

        public UserRepository(DatabaseService db)
        {
            _db = db;
        }

        public User AuthenticateUser(string username, string password)
        {
            try
            {
                using var connection = _db.GetConnection();
                connection.Open();

                string hashedPassword = ComputeSha256Hash(password);

                string query = "SELECT user_id, utilisateur, role FROM users WHERE utilisateur = @username AND password = @password";
                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@username", username);
                command.Parameters.AddWithValue("@password", hashedPassword);

                using var reader = command.ExecuteReader();
                if (reader.Read())
                {
                    return new User
                    {
                        Id = reader.GetInt32("user_id"),
                        Nom = reader.GetString("utilisateur"),
                        Role = reader.GetString("role")
                    };
                }
            }
            catch (Exception ex)
            {
                // In a real app, log error. For BTS SIO project, we might just throw or print.
                Console.WriteLine(ex.Message);
            }

            return null; // Auth failed
        }

        public bool CreateUser(string username, string password, string role)
        {
            try
            {
                using var connection = _db.GetConnection();
                connection.Open();

                string hashedPassword = ComputeSha256Hash(password);

                string query = "INSERT INTO users (utilisateur, password, role) VALUES (@username, @password, @role)";
                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@username", username);
                command.Parameters.AddWithValue("@password", hashedPassword);
                command.Parameters.AddWithValue("@role", role);

                return command.ExecuteNonQuery() > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));

                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        public bool Add(User user)
        {
            using var conn = _db.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO users (nom, prenom, email, mot_de_passe, role) VALUES (@nom, @prenom, @email, @mdp, @role)", conn);
            cmd.Parameters.AddWithValue("@nom", user.Nom);
            cmd.Parameters.AddWithValue("@prenom", user.Prenom);
            cmd.Parameters.AddWithValue("@email", user.Email);
            cmd.Parameters.AddWithValue("@mdp", user.MotDePasse);
            cmd.Parameters.AddWithValue("@role", user.Role);
            return cmd.ExecuteNonQuery() > 0;
        }

        public User? GetByEmail(string email)
        {
            using var conn = _db.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "SELECT id, nom, prenom, email, mot_de_passe, role FROM users WHERE email = @email", conn);
            cmd.Parameters.AddWithValue("@email", email);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new User
                {
                    Id = reader.GetInt32("id"),
                    Nom = reader.GetString("nom"),
                    Prenom = reader.GetString("prenom"),
                    Email = reader.GetString("email"),
                    MotDePasse = reader.GetString("mot_de_passe"),
                    Role = reader.GetString("role")
                };
            }
            return null;
        }
    }
}
