using System.ComponentModel.DataAnnotations;

namespace MySpendingApp.Models;

public class UserAccount
{
    public int Id { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;
}
