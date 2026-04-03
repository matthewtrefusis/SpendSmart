using Microsoft.AspNetCore.Mvc;
using SpendSmart.Models;
using System.Diagnostics;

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

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Expenses()
        {
            var allExpenses = _context.Expenses.ToList();

            var totalExpenses = allExpenses.Sum(expense => expense.Value);

            ViewBag.TotalExpenses = totalExpenses;

            return View(allExpenses);
        }

        public IActionResult CreateEditExpense(int? id)
        {
            if(id != null) // Editing an expense
            {
                var expenseInDb = _context.Expenses.SingleOrDefault(expense => expense.Id == id);
                return View(expenseInDb);
            }

            return View();
        }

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

        public IActionResult CreateEditExpenseForm(Expense model)
        {

            if (model.Id == 0) // Creating a new expense
            {
                _context.Expenses.Add(model);

            } else // Editing an existing expense
            {
                _context.Expenses.Update(model);
            }

            _context.SaveChanges();

            return RedirectToAction("Expenses");
        }

        public IActionResult Income()
        {
            var allIncome = _context.Income.ToList();

            var totalIncome = allIncome.Sum(expense => expense.Value);

            ViewBag.TotalExpenses = totalIncome;

            return View(allIncome);
        }

        public IActionResult CreateEditIncome(int? id)
        {
            if (id != null) // Editing an expense
            {
                var incomeInDb = _context.Income.SingleOrDefault(income => income.Id == id);
                return View(incomeInDb);
            }

            return View();
        }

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

        public IActionResult CreateEditIncomeForm(Income model)
        {

            if (model.Id == 0) // Creating a new expense
            {
                _context.Income.Add(model);

            }
            else // Editing an existing expense
            {
                _context.Income.Update(model);
            }

            _context.SaveChanges();

            return RedirectToAction("Income");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
