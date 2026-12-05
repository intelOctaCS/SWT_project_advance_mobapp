namespace Models;

using System.ComponentModel.DataAnnotations;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

[Table("ACCOUNTS")]
public partial class AccountModel : BaseModel
{
    [PrimaryKey("id", false)]
    public int Id { get; set; }

    [Column("username"), Required]
    public string Username { get; set; }  = string.Empty;  
    [Column("password"), Required]
    public string Password { get; set; } = string.Empty;  

    [Column("email")] 
    public string? Email { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

