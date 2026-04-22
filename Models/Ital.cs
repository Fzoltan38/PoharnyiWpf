using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PoharnyiWpf.Models;

[Table("italok")]
public class Ital
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("nev")]
    [MaxLength(100)]
    public string Nev { get; set; } = string.Empty;

    [Column("ar")]
    public int Ar { get; set; }

    [Column("leiras")]
    public string? Leiras { get; set; }

    [Column("kep_url")]
    [MaxLength(255)]
    public string? KepUrl { get; set; }
}
