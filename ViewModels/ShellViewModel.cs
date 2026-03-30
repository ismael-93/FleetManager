using CommunityToolkit.Mvvm.Input;
using FleetManager.Models;
using System.Windows.Input;

namespace FleetManager.ViewModels
{
    public partial class ShellViewModel : BaseViewModel
    {
        private readonly MainViewModel _mainViewModel;
        
        public User CurrentUser => _mainViewModel.CurrentUser;

        private BaseViewModel _currentContextViewModel;
        public BaseViewModel CurrentContextViewModel
        {
            get => _currentContextViewModel;
            set => SetProperty(ref _currentContextViewModel, value);
        }

        public ICommand NavigateDashboardCommand { get; }
        public ICommand NavigateVehiclesCommand { get; }
        public ICommand NavigateHistoryCommand { get; }
        public ICommand LogoutCommand { get; }

        public ShellViewModel(MainViewModel mainViewModel)
        {
            _mainViewModel = mainViewModel;
            
            // initial view inside shell
            CurrentContextViewModel = new DashboardViewModel(CurrentUser);

            NavigateDashboardCommand = new RelayCommand(() => CurrentContextViewModel = new DashboardViewModel(CurrentUser));
            NavigateVehiclesCommand = new RelayCommand(() => CurrentContextViewModel = new VehiclesViewModel(CurrentUser));
            NavigateHistoryCommand = new RelayCommand(() => CurrentContextViewModel = new HistoryViewModel(CurrentUser));
            
            LogoutCommand = new RelayCommand(Logout);
        }

        private void Logout()
        {
            _mainViewModel.CurrentUser = null;
            _mainViewModel.NavigateTo(new LoginViewModel(_mainViewModel));
        }
    }
}
