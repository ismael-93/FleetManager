using System;

namespace FleetManager.Models
{
    public class Historique
    {
        public int HistoId { get; set; }
        public decimal Carburant { get; set; }
        public int Distance { get; set; }
        public int VehiculeId { get; set; }
        public DateTime DateSaisie { get; set; }
    }
}
