using CommunityToolkit.Mvvm.Input;
using FleetManager.Models;

namespace FleetManager.ViewModels
{
    public partial class MainViewModel : BaseViewModel
    {
        private BaseViewModel _currentViewModel;

        public BaseViewModel CurrentViewModel
        {
            get => _currentViewModel;
            set => SetProperty(ref _currentViewModel, value);
        }

        public User CurrentUser { get; set; }

        public MainViewModel()
        {
            // Initial view is Login
            CurrentViewModel = new LoginViewModel(this);
        }

        public void NavigateTo(BaseViewModel viewModel)
        {
            CurrentViewModel = viewModel;
        }
    }
}
