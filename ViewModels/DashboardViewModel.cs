using CommunityToolkit.Mvvm.Input;
using FleetManager.Models;
using FleetManager.Services;
using System.Windows;
using System.Windows.Input;
using System.IO;
using MySql.Data.MySqlClient;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
namespace FleetManager.ViewModels
{
    public partial class DashboardViewModel : BaseViewModel
    {
        private readonly DashboardRepository _dashboardRepo;
        
        public User CurrentUser { get; }
        public bool IsAdmin => CurrentUser?.Role == "Admin";

        public string WelcomeMessage { get; set; } = "Tableau de Bord";

        private int _totalVehicles;
        public int TotalVehicles { get => _totalVehicles; set => SetProperty(ref _totalVehicles, value); }

        private decimal _totalCarburant;
        public decimal TotalCarburant { get => _totalCarburant; set => SetProperty(ref _totalCarburant, value); }
        
        private int _totalDistance;
        public int TotalDistance { get => _totalDistance; set => SetProperty(ref _totalDistance, value); }

        private decimal _totalCost;
        public decimal TotalCost { get => _totalCost; set => SetProperty(ref _totalCost, value); }

        public ICommand RefreshCommand { get; }
        public ICommand ExportToPdfCommand { get; }

        private ISeries[] _expenseSeries;
        public ISeries[] ExpenseSeries { get => _expenseSeries; set => SetProperty(ref _expenseSeries, value); }

        private ISeries[] _fuelSeries;
        public ISeries[] FuelSeries { get => _fuelSeries; set => SetProperty(ref _fuelSeries, value); }

        public DashboardViewModel(User currentUser)
        {
            CurrentUser = currentUser;
            _dashboardRepo = new DashboardRepository(new DatabaseService());
            RefreshCommand = new RelayCommand(LoadData);
            ExportToPdfCommand = new RelayCommand(ExecuteExportToPdf);

            LoadData();
        }

        private void ExecuteExportToPdf()
        {
            try
            {
                string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "Rapport_FleetManager.txt");
                string content = $"--- Tableau de Bord Fleet Manager ---\n\n" +
                                 $"Total Véhicules: {TotalVehicles}\n" +
                                 $"Total Carburant (L): {TotalCarburant}\n" +
                                 $"Total Distance (km): {TotalDistance}\n" +
                                 $"Coût Total: {TotalCost:C}\n\n" +
                                 $"Généré le: {DateTime.Now}";
                File.WriteAllText(filePath, content);
                MessageBox.Show($"Export réussi ! Le rapport a été sauvegardé sur le bureau sous le nom 'Rapport_FleetManager.txt'.", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'export: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadData()
        {
            TotalVehicles = _dashboardRepo.GetTotalVehicles();
            TotalCarburant = _dashboardRepo.GetTotalCarburant();
            TotalDistance = _dashboardRepo.GetTotalDistance();
            TotalCost = _dashboardRepo.GetTotalCost();

            ExpenseSeries = new ISeries[]
            {
                new LineSeries<double>
                {
                    Values = new double[] { 1500, 1800, 1200, 2400, 2100, 2800, 3200 },
                    Name = "Dépenses (€)",
                    Stroke = new SolidColorPaint(new SKColor(92, 107, 192)) { StrokeThickness = 4 },
                    Fill = new SolidColorPaint(new SKColor(92, 107, 192, 50)),
                    GeometrySize = 12,
                    GeometryStroke = new SolidColorPaint(new SKColor(92, 107, 192)) { StrokeThickness = 3 },
                    GeometryFill = new SolidColorPaint(SKColors.White)
                }
            };

            FuelSeries = new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Values = new double[] { 120, 140, 110, 180, 160, 200, 230 },
                    Name = "Carburant (L)",
                    Fill = new SolidColorPaint(new SKColor(38, 166, 154)),
                    MaxBarWidth = 40,
                    Rx = 5,
                    Ry = 5
                }
            };
        }
    }
}
