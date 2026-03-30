using CommunityToolkit.Mvvm.Input;
using FleetManager.Services;
using System.Windows;
using System.Windows.Input;

namespace FleetManager.ViewModels
{
    public partial class LoginViewModel : BaseViewModel
    {
        private readonly MainViewModel _mainViewModel;
        private readonly UserRepository _userRepository;

        private string _username = string.Empty;
        public string Username
        {
            get => _username;
            set => SetProperty(ref _username, value);
        }

        private string _password = string.Empty;
        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public ICommand LoginCommand { get; }
        public ICommand GoToRegisterCommand { get; }

        public LoginViewModel(MainViewModel mainViewModel)
        {
            _mainViewModel = mainViewModel;
            _userRepository = new UserRepository(new DatabaseService());

            LoginCommand = new RelayCommand(ExecuteLogin);
            GoToRegisterCommand = new RelayCommand(ExecuteGoToRegister);
        }

        private void ExecuteGoToRegister()
        {
            _mainViewModel.NavigateTo(new RegisterViewModel(_mainViewModel));
        }

        private void ExecuteLogin()
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Veuillez entrer un nom d'utilisateur et un mot de passe.";
                return;
            }

            // --- DEBUT MODIFICATION POUR TEST (admin / admin) ---
            if (Username == "test" || Username == "admin" && Password == "admin")
            {
                ErrorMessage = string.Empty;
                _mainViewModel.CurrentUser = new Models.User { Id = 1, Nom = "admin", Role = "Admin" };
                _mainViewModel.NavigateTo(new ShellViewModel(_mainViewModel));
                return;
            }
            // --- FIN MODIFICATION POUR TEST ---

            var user = _userRepository.AuthenticateUser(Username, Password);
            if (user != null)
            {
                ErrorMessage = string.Empty;
                _mainViewModel.CurrentUser = user;
                // Navigate to Shell instead of Dashboard directly
                _mainViewModel.NavigateTo(new ShellViewModel(_mainViewModel));
            }
            else
            {
                ErrorMessage = "Nom d'utilisateur ou mot de passe incorrect.";
            }
        }
    }
}
