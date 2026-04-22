namespace PoharnyiWpf.Services;

public interface IAuthenticationService
{
    Task<AuthResult> LoginAsync(string username, string password);
}

public record AuthResult(bool Success, string? Role, string? ErrorMessage);
