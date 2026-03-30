using FleetManager.Models;
using FleetManager.Services;
using System.Windows;

namespace FleetManager
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // --- Test temporaire de connexion BDD ---
            try
            {
                var repo = new UserRepository(new DatabaseService());
                repo.Add(new User
                {
                    Nom = "Dupont",
                    Prenom = "Jean",
                    Email = "jean@test.com",
                    MotDePasse = "123456",
                    Role = "Admin"
                });
                System.Diagnostics.Debug.WriteLine("✅ User inséré !");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Erreur : {ex.Message}");
            }
            // --- Fin test temporaire ---
        }
    }
}

