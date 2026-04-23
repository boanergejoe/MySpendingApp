using System.ComponentModel.DataAnnotations;

namespace MySpendingApp.Models;

public class Expense
{
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Description { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Category { get; set; }

    [Range(0.01, 1000000)]
    [DataType(DataType.Currency)]
    public decimal Amount { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Date")]
    public DateTime? ExpenseDate { get; set; }
}
