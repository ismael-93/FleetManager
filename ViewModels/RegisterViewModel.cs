using CommunityToolkit.Mvvm.Input;
using FleetManager.Services;
using System.Windows.Input;

namespace FleetManager.ViewModels
{
    public partial class RegisterViewModel : BaseViewModel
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

        private string _confirmPassword = string.Empty;
        public string ConfirmPassword
        {
            get => _confirmPassword;
            set => SetProperty(ref _confirmPassword, value);
        }

        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public ICommand RegisterCommand { get; }
        public ICommand GoBackCommand { get; }

        public RegisterViewModel(MainViewModel mainViewModel)
        {
            _mainViewModel = mainViewModel;
            _userRepository = new UserRepository(new DatabaseService());

            RegisterCommand = new RelayCommand(ExecuteRegister);
            GoBackCommand = new RelayCommand(ExecuteGoBack);
        }

        private void ExecuteRegister()
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password) || string.IsNullOrWhiteSpace(ConfirmPassword))
            {
                ErrorMessage = "Veuillez remplir tous les champs.";
                return;
            }

            if (Password != ConfirmPassword)
            {
                ErrorMessage = "Les mots de passe ne correspondent pas.";
                return;
            }

            if (Password.Length < 4)
            {
                ErrorMessage = "Le mot de passe doit contenir au moins 4 caractères.";
                return;
            }

            // Create User (defaulting to 'User' role, admin can be changed manually in DB)
            bool success = _userRepository.CreateUser(Username, Password, "User");
            if (success)
            {
                ErrorMessage = string.Empty;
                // Navigate back to Login
                _mainViewModel.NavigateTo(new LoginViewModel(_mainViewModel));
            }
            else
            {
                ErrorMessage = "Erreur lors de la création du compte. Le nom d'utilisateur existe peut-être déjà.";
            }
        }

        private void ExecuteGoBack()
        {
            _mainViewModel.NavigateTo(new LoginViewModel(_mainViewModel));
        }
    }
}
