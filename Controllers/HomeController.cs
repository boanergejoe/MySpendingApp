using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySpendingApp.Data;
using MySpendingApp.Models;

namespace MySpendingApp.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var expenses = await _context.Expenses.OrderByDescending(e => e.ExpenseDate ?? DateTime.MinValue).ToListAsync();
        ViewData["TotalExpenses"] = expenses.Count;
        return View(expenses);
    }

    public async Task<IActionResult> Overview()
    {
        var expenses = await _context.Expenses.OrderByDescending(e => e.ExpenseDate ?? DateTime.MinValue).ToListAsync();
        ViewData["TotalExpenses"] = expenses.Count;
        ViewData["TotalAmount"] = expenses.Sum(e => e.Amount);
        return View(expenses);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
