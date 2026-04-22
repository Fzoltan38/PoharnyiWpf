using Microsoft.EntityFrameworkCore;
using PoharnyiWpf.Data;

namespace PoharnyiWpf.Services;

public class AuthenticationService : IAuthenticationService
{
    public async Task<AuthResult> LoginAsync(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return new AuthResult(false, null, "Kérjük töltse ki az összes mezőt.");

        try
        {
            await using var db = new AppDbContext();
            var user = await db.Userdata
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
                return new AuthResult(false, null, "Hibás felhasználónév vagy jelszó.");

            // PHP $2y$ prefix is handled identically to $2b$ by BCrypt.Net
            bool valid = BCrypt.Net.BCrypt.Verify(password, user.Password);
            if (!valid)
                return new AuthResult(false, null, "Hibás felhasználónév vagy jelszó.");

            return new AuthResult(true, user.Szerepkor, null);
        }
        catch (Exception ex)
        {
            return new AuthResult(false, null, $"Adatbázis hiba: {ex.Message}");
        }
    }
}
