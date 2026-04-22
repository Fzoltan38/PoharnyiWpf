using Microsoft.EntityFrameworkCore;
using PoharnyiWpf.Models;

namespace PoharnyiWpf.Data;

public class AppDbContext : DbContext
{
    public DbSet<Userdata>   Userdata    { get; set; } = null!;
    public DbSet<Ital>       Italok      { get; set; } = null!;
    public DbSet<Ertekeles>  Ertekelesek { get; set; } = null!;
    public DbSet<Rendeles>   Rendelesek  { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseMySql(
            Config.ConnectionString,
            ServerVersion.AutoDetect(Config.ConnectionString));
    }
}
