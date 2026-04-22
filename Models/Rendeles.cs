using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PoharnyiWpf.Models;

[Table("rendelesek")]
public class Rendeles
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("rendeles_ideje")]
    public DateTime RendelesIdeje { get; set; }

    [Column("vegosszeg")]
    public int Vegosszeg { get; set; }

    [Column("tartalom")]
    public string Tartalom { get; set; } = string.Empty;
}
