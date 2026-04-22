using PoharnyiWpf.Services;

namespace PoharnyiWpf.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private readonly IAuthenticationService _authService;

    private string _username     = string.Empty;
    private string _errorMessage = string.Empty;
    private bool   _isLoading;

    public string Username
    {
        get => _username;
        set => SetProperty(ref _username, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    /// <summary>Fired when ADMIN login succeeds.</summary>
    public event Action? LoginSucceeded;

    public LoginViewModel(IAuthenticationService authService)
    {
        _authService = authService;
    }

    /// <summary>Called from View code-behind with the PasswordBox value.</summary>
    public async Task LoginAsync(string password)
    {
        ErrorMessage = string.Empty;
        IsLoading    = true;
        try
        {
            var result = await _authService.LoginAsync(Username.Trim(), password);

            if (!result.Success)
            {
                ErrorMessage = result.ErrorMessage ?? "Ismeretlen hiba.";
                return;
            }

            if (result.Role == "ADMIN")
                LoginSucceeded?.Invoke();
            else
                ErrorMessage = "Nincs jogosultságod a belépéshez.";
        }
        finally
        {
            IsLoading = false;
        }
    }
}
