using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PoharnyiWpf.Models;

[Table("userdata")]
public class Userdata
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("username")]
    [MaxLength(45)]
    public string Username { get; set; } = string.Empty;

    [Column("email")]
    [MaxLength(45)]
    public string Email { get; set; } = string.Empty;

    [Column("password")]
    [MaxLength(255)]
    public string Password { get; set; } = string.Empty;

    [Column("szerepkor")]
    [MaxLength(10)]
    public string Szerepkor { get; set; } = "USER";
}
