using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpendSmart.Models;
using System.Globalization;
using System.Text;

namespace SpendSmart.Controllers
{
    public class TransactionsController : Controller
    {
        private readonly SpendSmartDbContext _context;

        public TransactionsController(SpendSmartDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(
            string? search,
            DateTime? from,
            DateTime? to,
            int? categoryId,
            TransactionType? type)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("One or more transaction filters are invalid.");
            }

            if (from.HasValue && to.HasValue && from.Value.Date > to.Value.Date)
            {
                return BadRequest("The start date must be on or before the end date.");
            }
            if (search != null && search.Length > 100)
            {
                return BadRequest("Search text must be 100 characters or fewer.");
            }

            var transactions = await GetTransactions(search, from, to, categoryId, type);
            return View(new TransactionsViewModel
            {
                Search = search,
                From = from,
                To = to,
                CategoryId = categoryId,
                Type = type,
                Categories = await _context.Categories.OrderBy(category => category.Name).ToListAsync(),
                Transactions = transactions
            });
        }

        public async Task<IActionResult> Export(
            string? search,
            DateTime? from,
            DateTime? to,
            int? categoryId,
            TransactionType? type)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("One or more transaction filters are invalid.");
            }

            if (from.HasValue && to.HasValue && from.Value.Date > to.Value.Date)
            {
                return BadRequest("The start date must be on or before the end date.");
            }
            if (search != null && search.Length > 100)
            {
                return BadRequest("Search text must be 100 characters or fewer.");
            }

            var transactions = await GetTransactions(search, from, to, categoryId, type);
            var csv = new StringBuilder();
            csv.AppendLine("Date,Type,Category,Description,Amount");

            foreach (var transaction in transactions)
            {
                csv.Append(CsvField(transaction.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))).Append(',')
                    .Append(CsvField(transaction.Type.ToString())).Append(',')
                    .Append(CsvTextField(transaction.CategoryName)).Append(',')
                    .Append(CsvTextField(transaction.Description)).Append(',')
                    .AppendLine(transaction.Value.ToString("0.00", CultureInfo.InvariantCulture));
            }

            return File(
                Encoding.UTF8.GetBytes(csv.ToString()),
                "text/csv; charset=utf-8",
                $"spendsmart-transactions-{DateTime.Today:yyyyMMdd}.csv");
        }

        private async Task<List<TransactionRowViewModel>> GetTransactions(
            string? search,
            DateTime? from,
            DateTime? to,
            int? categoryId,
            TransactionType? type)
        {
            var normalizedSearch = search?.Trim();
            var startDate = from?.Date;
            var endDateExclusive = to?.Date.AddDays(1);
            var transactions = new List<TransactionRowViewModel>();

            if (!type.HasValue || type == TransactionType.Income)
            {
                var incomeQuery = _context.Income
                    .AsNoTracking()
                    .Include(income => income.Category)
                    .AsQueryable();
                if (startDate.HasValue)
                {
                    incomeQuery = incomeQuery.Where(income => income.Date >= startDate.Value);
                }
                if (endDateExclusive.HasValue)
                {
                    incomeQuery = incomeQuery.Where(income => income.Date < endDateExclusive.Value);
                }
                if (categoryId.HasValue)
                {
                    incomeQuery = incomeQuery.Where(income => income.CategoryId == categoryId);
                }
                if (!string.IsNullOrEmpty(normalizedSearch))
                {
                    incomeQuery = incomeQuery.Where(income => income.Description.Contains(normalizedSearch));
                }

                transactions.AddRange(await incomeQuery.Select(income => new TransactionRowViewModel
                {
                    Id = income.Id,
                    Date = income.Date,
                    Value = income.Value,
                    Description = income.Description,
                    CategoryName = income.Category == null ? null : income.Category.Name,
                    Type = TransactionType.Income
                }).ToListAsync());
            }

            if (!type.HasValue || type == TransactionType.Expense)
            {
                var expenseQuery = _context.Expenses
                    .AsNoTracking()
                    .Include(expense => expense.Category)
                    .AsQueryable();
                if (startDate.HasValue)
                {
                    expenseQuery = expenseQuery.Where(expense => expense.Date >= startDate.Value);
                }
                if (endDateExclusive.HasValue)
                {
                    expenseQuery = expenseQuery.Where(expense => expense.Date < endDateExclusive.Value);
                }
                if (categoryId.HasValue)
                {
                    expenseQuery = expenseQuery.Where(expense => expense.CategoryId == categoryId);
                }
                if (!string.IsNullOrEmpty(normalizedSearch))
                {
                    expenseQuery = expenseQuery.Where(expense => expense.Description.Contains(normalizedSearch));
                }

                transactions.AddRange(await expenseQuery.Select(expense => new TransactionRowViewModel
                {
                    Id = expense.Id,
                    Date = expense.Date,
                    Value = expense.Value,
                    Description = expense.Description,
                    CategoryName = expense.Category == null ? null : expense.Category.Name,
                    Type = TransactionType.Expense
                }).ToListAsync());
            }

            return transactions
                .OrderByDescending(transaction => transaction.Date)
                .ThenBy(transaction => transaction.Type)
                .ToList();
        }

        private static string CsvTextField(string? value)
        {
            var safeValue = value ?? string.Empty;
            if (safeValue.Length > 0 && "=+-@\t\r".Contains(safeValue[0]))
            {
                safeValue = "'" + safeValue;
            }

            return CsvField(safeValue);
        }

        private static string CsvField(string value)
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }
    }
}
