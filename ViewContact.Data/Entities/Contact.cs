using System.ComponentModel.DataAnnotations;
namespace ViewContact.DataAccess.Entities;

public class Contact
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Phone]
    public string Phone { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    public int? AppUserId { get; set; }

    public AppUser? AppUser { get; set; } = null!;
}
