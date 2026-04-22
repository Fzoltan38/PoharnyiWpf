namespace PoharnyiWpf;

/// <summary>
/// Alkalmazás konfigurációja – itt módosítható az adatbázis kapcsolati string.
/// </summary>
public static class Config
{
    // Módosítsd a server, user és password értékeket ha szükséges
    public static string ConnectionString =>
        "server=localhost;port=3306;database=poharnyi;user=root;password=;CharSet=utf8mb4;AllowZeroDateTime=True;ConvertZeroDateTime=True;";
}
