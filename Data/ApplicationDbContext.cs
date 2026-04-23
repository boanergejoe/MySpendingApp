using Microsoft.EntityFrameworkCore;
using MySpendingApp.Models;

namespace MySpendingApp.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<UserAccount> Users => Set<UserAccount>();
}
