using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpendSmart.Models;
using System.Globalization;

namespace SpendSmart.Controllers
{
    public class BudgetsController : Controller
    {
        private readonly SpendSmartDbContext _context;

        public BudgetsController(SpendSmartDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? month)
        {
            if (!TryGetMonth(month, out var monthStart))
            {
                return BadRequest("Month must use the yyyy-MM format.");
            }

            var nextMonthStart = monthStart.AddMonths(1);
            var categories = await _context.Categories
                .Where(category => category.Type == TransactionType.Expense)
                .OrderBy(category => category.Name)
                .ToListAsync();
            var expenses = await _context.Expenses
                .Where(expense => expense.Date >= monthStart && expense.Date < nextMonthStart)
                .ToListAsync();
            var budgets = await _context.MonthlyBudgets
                .Where(budget => budget.Year == monthStart.Year && budget.Month == monthStart.Month)
                .ToListAsync();

            return View(new BudgetViewModel
            {
                Month = monthStart,
                ActualExpenses = expenses.Sum(expense => expense.Value),
                OverallLimit = budgets.FirstOrDefault(budget => budget.CategoryId == null)?.Limit,
                Categories = categories.Select(category => new CategoryBudgetRowViewModel
                {
                    CategoryId = category.Id,
                    CategoryName = category.Name,
                    ActualExpenses = expenses
                        .Where(expense => expense.CategoryId == category.Id)
                        .Sum(expense => expense.Value),
                    Limit = budgets.FirstOrDefault(budget => budget.CategoryId == category.Id)?.Limit
                }).ToList()
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Set(string month, int? categoryId, decimal limit)
        {
            if (!TryGetMonth(month, out var monthStart) || limit <= 0)
            {
                return BadRequest("Provide a valid month and a budget greater than zero.");
            }

            if (categoryId.HasValue && !await _context.Categories.AnyAsync(
                    category => category.Id == categoryId && category.Type == TransactionType.Expense))
            {
                return BadRequest("Choose a valid expense category.");
            }

            var budget = await _context.MonthlyBudgets.FirstOrDefaultAsync(existing =>
                existing.Year == monthStart.Year
                && existing.Month == monthStart.Month
                && existing.CategoryId == categoryId);

            if (budget == null)
            {
                _context.MonthlyBudgets.Add(new MonthlyBudget
                {
                    Year = monthStart.Year,
                    Month = monthStart.Month,
                    CategoryId = categoryId,
                    Limit = limit
                });
            }
            else
            {
                budget.Limit = limit;
            }

            await _context.SaveChangesAsync();
            TempData["Message"] = "Budget saved.";

            return RedirectToAction(nameof(Index), new { month });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(string month, int? categoryId)
        {
            if (!TryGetMonth(month, out var monthStart))
            {
                return BadRequest("Month must use the yyyy-MM format.");
            }

            var budget = await _context.MonthlyBudgets.FirstOrDefaultAsync(existing =>
                existing.Year == monthStart.Year
                && existing.Month == monthStart.Month
                && existing.CategoryId == categoryId);
            if (budget != null)
            {
                _context.MonthlyBudgets.Remove(budget);
                await _context.SaveChangesAsync();
            }

            TempData["Message"] = "Budget removed.";
            return RedirectToAction(nameof(Index), new { month });
        }

        private static bool TryGetMonth(string? month, out DateTime monthStart)
        {
            if (string.IsNullOrEmpty(month))
            {
                monthStart = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                return true;
            }

            if (DateTime.TryParseExact(month, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedMonth))
            {
                monthStart = new DateTime(parsedMonth.Year, parsedMonth.Month, 1);
                return true;
            }

            monthStart = default;
            return false;
        }
    }
}
