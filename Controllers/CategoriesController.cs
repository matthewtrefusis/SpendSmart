using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpendSmart.Models;

namespace SpendSmart.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly SpendSmartDbContext _context;

        public CategoriesController(SpendSmartDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _context.Categories
                .OrderBy(category => category.Type)
                .ThenBy(category => category.Name)
                .ToListAsync();

            return View(categories);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string? name, TransactionType type)
        {
            name = name?.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                ModelState.AddModelError(nameof(name), "Enter a category name.");
            }
            else if (name.Length > 50)
            {
                ModelState.AddModelError(nameof(name), "Category names must be 50 characters or fewer.");
            }
            else if (!Enum.IsDefined(type))
            {
                ModelState.AddModelError(nameof(type), "Choose a valid transaction type.");
            }
            else if (await _context.Categories.AnyAsync(category => category.Name == name && category.Type == type))
            {
                ModelState.AddModelError(nameof(name), "A category with this name and type already exists.");
            }

            if (!ModelState.IsValid)
            {
                var categories = await _context.Categories
                    .OrderBy(category => category.Type)
                    .ThenBy(category => category.Name)
                    .ToListAsync();
                return View("Index", categories);
            }

            _context.Categories.Add(new Category { Name = name!, Type = type });
            await _context.SaveChangesAsync();
            TempData["Message"] = "Category added.";

            return RedirectToAction(nameof(Index));
        }
    }
}
