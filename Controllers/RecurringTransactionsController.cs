using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SpendSmart.Models;

namespace SpendSmart.Controllers
{
    public class RecurringTransactionsController : Controller
    {
        private readonly SpendSmartDbContext _context;

        public RecurringTransactionsController(SpendSmartDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var transactions = await _context.RecurringTransactions
                .Include(transaction => transaction.Category)
                .OrderBy(transaction => transaction.NextDueDate)
                .ToListAsync();

            return View(transactions);
        }

        public IActionResult Create()
        {
            LoadCategories();
            return View(new RecurringTransaction());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RecurringTransaction model)
        {
            if (!Enum.IsDefined(model.Type))
            {
                ModelState.AddModelError(nameof(model.Type), "Choose a valid transaction type.");
            }

            if (!Enum.IsDefined(model.Frequency))
            {
                ModelState.AddModelError(nameof(model.Frequency), "Choose a valid frequency.");
            }

            if (model.CategoryId.HasValue && !await _context.Categories.AnyAsync(
                    category => category.Id == model.CategoryId && category.Type == model.Type))
            {
                ModelState.AddModelError(nameof(model.CategoryId), "Select a category matching the transaction type.");
            }

            if (!ModelState.IsValid)
            {
                LoadCategories();
                return View(model);
            }

            model.DayOfMonth = model.NextDueDate.Day;
            model.IsActive = true;
            _context.RecurringTransactions.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(int id)
        {
            var transaction = await _context.RecurringTransactions.FindAsync(id);
            if (transaction == null)
            {
                return NotFound();
            }

            transaction.IsActive = !transaction.IsActive;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var transaction = await _context.RecurringTransactions.FindAsync(id);
            if (transaction == null)
            {
                return NotFound();
            }

            _context.RecurringTransactions.Remove(transaction);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private void LoadCategories()
        {
            ViewBag.Categories = new SelectList(
                _context.Categories.OrderBy(category => category.Type).ThenBy(category => category.Name),
                nameof(Category.Id),
                nameof(Category.Name));
        }
    }
}
