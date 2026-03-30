using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using FleetManager.Models;
using FleetManager.Services;

namespace FleetManager.ViewModels
{
    public partial class HistoryViewModel : BaseViewModel
    {
        private readonly HistoryRepository _historyRepository;
        private readonly VehicleRepository _vehicleRepository;

        public User CurrentUser { get; }
        public bool IsAdmin => CurrentUser?.Role == "Admin";
        public bool IsUser => CurrentUser?.Role == "Utilisateur";
        
        public ObservableCollection<Vehicule> Vehicles { get; }
        public ObservableCollection<Historique> HistoryEntries { get; }

        private Vehicule _selectedVehicle;
        public Vehicule SelectedVehicle
        {
            get => _selectedVehicle;
            set
            {
                if (SetProperty(ref _selectedVehicle, value))
                {
                    LoadHistoryForSelectedVehicle();
                }
            }
        }

        private decimal _carburant;
        public decimal Carburant { get => _carburant; set => SetProperty(ref _carburant, value); }

        private int _distance;
        public int Distance { get => _distance; set => SetProperty(ref _distance, value); }
        
        private DateTime _dateSaisie = DateTime.Now;
        public DateTime DateSaisie { get => _dateSaisie; set => SetProperty(ref _dateSaisie, value); }

        public ICommand AddHistoryEntryCommand { get; }

        public HistoryViewModel(User currentUser)
        {
            CurrentUser = currentUser;
            var dbService = new DatabaseService();
            _historyRepository = new HistoryRepository(dbService);
            _vehicleRepository = new VehicleRepository(dbService);
            
            Vehicles = new ObservableCollection<Vehicule>();
            HistoryEntries = new ObservableCollection<Historique>();

            AddHistoryEntryCommand = new RelayCommand(AddHistoryEntry, CanAddHistoryEntry);
            
            LoadVehicles();
        }

        private void LoadVehicles()
        {
            var list = _vehicleRepository.GetAllVehicles();
            Vehicles.Clear();
            foreach (var v in list)
            {
                Vehicles.Add(v);
            }
        }

        private void LoadHistoryForSelectedVehicle()
        {
            HistoryEntries.Clear();
            if (SelectedVehicle == null) return;

            var entries = _historyRepository.GetHistoryForVehicle(SelectedVehicle.VehiculeId);
            foreach (var e in entries)
            {
                HistoryEntries.Add(e);
            }
            ((RelayCommand)AddHistoryEntryCommand).NotifyCanExecuteChanged();
        }

        private bool CanAddHistoryEntry() => SelectedVehicle != null;

        private void AddHistoryEntry()
        {
            if (SelectedVehicle == null) return;
            if (Carburant <= 0 && Distance <= 0) return;

            var h = new Historique
            {
                Carburant = this.Carburant,
                Distance = this.Distance,
                DateSaisie = this.DateSaisie,
                VehiculeId = SelectedVehicle.VehiculeId
            };

            if (_historyRepository.AddHistoryEntry(h))
            {
                LoadHistoryForSelectedVehicle();
                // Reset form
                Carburant = 0;
                Distance = 0;
            }
        }
    }
}
