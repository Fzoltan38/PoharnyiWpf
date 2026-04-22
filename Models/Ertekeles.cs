using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PoharnyiWpf.Models;

[Table("ertekelesek")]
public class Ertekeles
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("ital_id")]
    public int ItalId { get; set; }

    [Column("csillag")]
    public int Csillag { get; set; }

    [Column("komment")]
    public string Komment { get; set; } = string.Empty;

    [Column("datum")]
    public DateTime Datum { get; set; }
}
