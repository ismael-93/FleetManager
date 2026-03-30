namespace FleetManager.Models
{
    public class Vehicule
    {
        public int VehiculeId { get; set; }
        public string Modele { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Kilometrage { get; set; }
        public decimal PrixLitre { get; set; }
        public string Immatriculation { get; set; } = string.Empty;
    }
}
