using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SpendSmart.Models;
using System.Diagnostics;
using System.Globalization;

namespace SpendSmart.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly SpendSmartDbContext _context;

        public HomeController(ILogger<HomeController> logger, SpendSmartDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index(string? month)
        {
            if (!TryGetMonth(month, out var monthStart))
            {
                return BadRequest("Month must use the yyyy-MM format.");
            }

            var nextMonthStart = monthStart.AddMonths(1);
            var monthlyIncome = _context.Income
                .Include(income => income.Category)
                .Where(income => income.Date >= monthStart && income.Date < nextMonthStart)
                .ToList();
            var monthlyExpenses = _context.Expenses
                .Include(expense => expense.Category)
                .Where(expense => expense.Date >= monthStart && expense.Date < nextMonthStart)
                .ToList();

            var recentTransactions = monthlyIncome
                .Select(income => new DashboardTransactionViewModel
                {
                    Date = income.Date,
                    Value = income.Value,
                    Description = income.Description,
                    CategoryName = income.Category?.Name,
                    IsIncome = true
                })
                .Concat(monthlyExpenses.Select(expense => new DashboardTransactionViewModel
                {
                    Date = expense.Date,
                    Value = expense.Value,
                    Description = expense.Description,
                    CategoryName = expense.Category?.Name,
                    IsIncome = false
                }))
                .OrderByDescending(transaction => transaction.Date)
                .Take(8)
                .ToList();

            var trendStart = monthStart.AddMonths(-5);
            var trendIncome = _context.Income
                .Where(income => income.Date >= trendStart && income.Date < nextMonthStart)
                .ToList();
            var trendExpenses = _context.Expenses
                .Where(expense => expense.Date >= trendStart && expense.Date < nextMonthStart)
                .ToList();
            var trends = Enumerable.Range(0, 6)
                .Select(index =>
                {
                    var trendMonth = trendStart.AddMonths(index);
                    var trendEnd = trendMonth.AddMonths(1);
                    return new MonthlyTrendViewModel
                    {
                        Month = trendMonth,
                        Income = trendIncome.Where(income => income.Date >= trendMonth && income.Date < trendEnd).Sum(income => income.Value),
                        Expenses = trendExpenses.Where(expense => expense.Date >= trendMonth && expense.Date < trendEnd).Sum(expense => expense.Value)
                    };
                })
                .ToList();
            var highestTrendValue = trends.SelectMany(trend => new[] { trend.Income, trend.Expenses }).DefaultIfEmpty().Max();
            foreach (var trend in trends)
            {
                if (highestTrendValue > 0)
                {
                    trend.IncomeHeight = (double)(trend.Income / highestTrendValue * 100);
                    trend.ExpenseHeight = (double)(trend.Expenses / highestTrendValue * 100);
                }
            }

            var overallBudget = _context.MonthlyBudgets
                .Where(budget => budget.Year == monthStart.Year && budget.Month == monthStart.Month && budget.CategoryId == null)
                .Select(budget => (decimal?)budget.Limit)
                .FirstOrDefault();

            return View(new DashboardViewModel
            {
                Month = monthStart,
                MonthlyIncome = monthlyIncome.Sum(income => income.Value),
                MonthlyExpenses = monthlyExpenses.Sum(expense => expense.Value),
                OverallBudgetLimit = overallBudget,
                OverallBudgetUsed = monthlyExpenses.Sum(expense => expense.Value),
                RecentTransactions = recentTransactions,
                Trends = trends
            });
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Expenses()
        {
            var allExpenses = _context.Expenses.Include(expense => expense.Category).ToList();

            var totalExpenses = allExpenses.Sum(expense => expense.Value);

            ViewBag.TotalExpenses = totalExpenses;

            return View(allExpenses);
        }

        public IActionResult CreateEditExpense(int? id)
        {
            if (id != null)
            {
                var expenseInDb = _context.Expenses.SingleOrDefault(expense => expense.Id == id);
                if (expenseInDb == null)
                {
                    return NotFound();
                }

                LoadCategories(TransactionType.Expense);
                return View(expenseInDb);
            }

            LoadCategories(TransactionType.Expense);
            return View(new Expense());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteExpense(int id)
        {
            var expenseInDb = _context.Expenses.SingleOrDefault(expense => expense.Id == id);

            if (expenseInDb != null)
            {
                _context.Expenses.Remove(expenseInDb);
                _context.SaveChanges();
            }

            return RedirectToAction("Expenses");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateEditExpenseForm(Expense model)
        {
            if (!IsValidCategory(model.CategoryId, TransactionType.Expense))
            {
                ModelState.AddModelError(nameof(model.CategoryId), "Select a valid expense category.");
            }

            if (!ModelState.IsValid)
            {
                LoadCategories(TransactionType.Expense);
                return View("CreateEditExpense", model);
            }

            if (model.Id == 0)
            {
                _context.Expenses.Add(model);
            }
            else
            {
                var existingExpense = _context.Expenses.Find(model.Id);
                if (existingExpense == null)
                {
                    return NotFound();
                }

                existingExpense.Value = model.Value;
                existingExpense.Date = model.Date;
                existingExpense.Description = model.Description;
                existingExpense.CategoryId = model.CategoryId;
            }

            _context.SaveChanges();

            return RedirectToAction("Expenses");
        }

        public IActionResult Income()
        {
            var allIncome = _context.Income.Include(income => income.Category).ToList();

            var totalIncome = allIncome.Sum(expense => expense.Value);

            ViewBag.TotalIncome = totalIncome;

            return View(allIncome);
        }

        public IActionResult CreateEditIncome(int? id)
        {
            if (id != null)
            {
                var incomeInDb = _context.Income.SingleOrDefault(income => income.Id == id);
                if (incomeInDb == null)
                {
                    return NotFound();
                }

                LoadCategories(TransactionType.Income);
                return View(incomeInDb);
            }

            LoadCategories(TransactionType.Income);
            return View(new Income());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteIncome(int id)
        {
            var incomeInDb = _context.Income.SingleOrDefault(income => income.Id == id);

            if (incomeInDb != null)
            {
                _context.Income.Remove(incomeInDb);
                _context.SaveChanges();
            }

            return RedirectToAction("Income");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateEditIncomeForm(Income model)
        {
            if (!IsValidCategory(model.CategoryId, TransactionType.Income))
            {
                ModelState.AddModelError(nameof(model.CategoryId), "Select a valid income category.");
            }

            if (!ModelState.IsValid)
            {
                LoadCategories(TransactionType.Income);
                return View("CreateEditIncome", model);
            }

            if (model.Id == 0)
            {
                _context.Income.Add(model);
            }
            else
            {
                var existingIncome = _context.Income.Find(model.Id);
                if (existingIncome == null)
                {
                    return NotFound();
                }

                existingIncome.Value = model.Value;
                existingIncome.Date = model.Date;
                existingIncome.Description = model.Description;
                existingIncome.CategoryId = model.CategoryId;
            }

            _context.SaveChanges();

            return RedirectToAction("Income");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        private bool IsValidCategory(int? categoryId, TransactionType type)
        {
            return !categoryId.HasValue || _context.Categories.Any(category => category.Id == categoryId && category.Type == type);
        }

        private void LoadCategories(TransactionType type)
        {
            ViewBag.Categories = new SelectList(
                _context.Categories.Where(category => category.Type == type).OrderBy(category => category.Name),
                nameof(Category.Id),
                nameof(Category.Name));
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
