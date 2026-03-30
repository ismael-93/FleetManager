using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using FleetManager.Models;
using FleetManager.Services;
using System.Linq;
using System;

namespace FleetManager.ViewModels
{
    public partial class VehiclesViewModel : BaseViewModel
    {
        private readonly VehicleRepository _vehicleRepository;

        public User CurrentUser { get; }
        public bool IsAdmin => CurrentUser?.Role == "Admin";
        public bool IsUser => CurrentUser?.Role == "Utilisateur";
        
        private ObservableCollection<Vehicule> _vehicles;
        public ObservableCollection<Vehicule> Vehicles
        {
            get => _vehicles;
            set => SetProperty(ref _vehicles, value);
        }

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set
            {
                SetProperty(ref _searchText, value);
                FilterVehicles();
            }
        }

        private Vehicule _selectedVehicle;
        public Vehicule SelectedVehicle
        {
            get => _selectedVehicle;
            set
            {
                SetProperty(ref _selectedVehicle, value);
                ((RelayCommand)DeleteVehicleCommand).NotifyCanExecuteChanged();
            }
        }

        // Add/Edit Form Properties
        private string _modele;
        public string Modele { get => _modele; set => SetProperty(ref _modele, value); }

        private string _description;
        public string Description { get => _description; set => SetProperty(ref _description, value); }
        
        private decimal _prixLitre;
        public decimal PrixLitre { get => _prixLitre; set => SetProperty(ref _prixLitre, value); }

        private string _immatriculation;
        public string Immatriculation { get => _immatriculation; set => SetProperty(ref _immatriculation, value); }

        public ICommand LoadVehiclesCommand { get; }
        public ICommand AddVehicleCommand { get; }
        public ICommand DeleteVehicleCommand { get; }

        public VehiclesViewModel(User currentUser)
        {
            CurrentUser = currentUser;
            _vehicleRepository = new VehicleRepository(new DatabaseService());
            Vehicles = new ObservableCollection<Vehicule>();

            LoadVehiclesCommand = new RelayCommand(LoadVehicles);
            AddVehicleCommand = new RelayCommand(AddVehicle);
            DeleteVehicleCommand = new RelayCommand(DeleteVehicle, CanDeleteVehicle);

            LoadVehicles(); // Load initially
        }

        private void LoadVehicles()
        {
            FilterVehicles(); // Default load handles the list filling
        }

        private void FilterVehicles()
        {
            var list = _vehicleRepository.GetAllVehicles();
            Vehicles.Clear();
            var filtered = string.IsNullOrWhiteSpace(SearchText) 
                ? list 
                : list.Where(v => v.Modele.Contains(SearchText, StringComparison.OrdinalIgnoreCase) || 
                                  v.Immatriculation.Contains(SearchText, StringComparison.OrdinalIgnoreCase)).ToList();
            
            foreach (var v in filtered)
            {
                Vehicles.Add(v);
            }
        }

        private void AddVehicle()
        {
            if (string.IsNullOrWhiteSpace(Modele) || string.IsNullOrWhiteSpace(Immatriculation))
                return;

            var v = new Vehicule
            {
                Modele = this.Modele,
                Description = this.Description,
                PrixLitre = this.PrixLitre,
                Immatriculation = this.Immatriculation,
                Kilometrage = 0 // initial
            };

            if (_vehicleRepository.AddVehicle(v))
            {
                LoadVehicles();
                // Reset form
                Modele = string.Empty;
                Description = string.Empty;
                PrixLitre = 0;
                Immatriculation = string.Empty;
            }
        }

        private bool CanDeleteVehicle() => SelectedVehicle != null;

        private void DeleteVehicle()
        {
            if (SelectedVehicle != null)
            {
                if (_vehicleRepository.DeleteVehicle(SelectedVehicle.VehiculeId))
                {
                    LoadVehicles();
                }
            }
        }
    }
}
