using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Darna.Models;
using Darna.Data;

namespace Darna.Controllers
{
    [Authorize]
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;

        public CategoriesController(ApplicationDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private async Task<bool> IsAdmin(int householdId)
        {
            var userId = _userManager.GetUserId(User);
            var household = await _context.Households
                .FirstOrDefaultAsync(h => h.Id == householdId);
            return household?.CreatedByUserId == userId;
        }

        // GET: Categories
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId);

            if (user?.HouseholdId == null)
            {
                TempData["Error"] = "Vous devez d'abord rejoindre ou créer une colocation.";
                return RedirectToAction("Index", "Households");
            }

            var categories = await _context.Categories
                .Where(c => c.HouseholdId == user.HouseholdId)
                .OrderBy(c => c.Name)
                .ToListAsync();

            ViewBag.IsAdmin = await IsAdmin(user.HouseholdId.Value);
            return View(categories);
        }

        // GET: Categories/Create
        public async Task<IActionResult> Create()
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId);

            if (user?.HouseholdId == null)
            {
                return RedirectToAction("Index", "Households");
            }

            if (!await IsAdmin(user.HouseholdId.Value))
            {
                TempData["Error"] = "Seul l'administrateur peut créer des catégories.";
                return RedirectToAction("Index");
            }

            return View();
        }

        // POST: Categories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category)
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId);

            if (user?.HouseholdId == null)
            {
                return RedirectToAction("Index", "Households");
            }

            if (!await IsAdmin(user.HouseholdId.Value))
            {
                TempData["Error"] = "Seul l'administrateur peut créer des catégories.";
                return RedirectToAction("Index");
            }

            category.HouseholdId = user.HouseholdId.Value;

            if (string.IsNullOrEmpty(category.Icon))
            {
                category.Icon = "📋";
            }

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"✅ Catégorie '{category.Name}' créée !";
            return RedirectToAction(nameof(Index));
        }

        // GET: Categories/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();

            if (!await IsAdmin(category.HouseholdId))
            {
                TempData["Error"] = "Seul l'administrateur peut modifier des catégories.";
                return RedirectToAction("Index");
            }

            return View(category);
        }

        // POST: Categories/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Category category)
        {
            if (id != category.Id) return NotFound();

            if (!await IsAdmin(category.HouseholdId))
            {
                TempData["Error"] = "Seul l'administrateur peut modifier des catégories.";
                return RedirectToAction("Index");
            }

            try
            {
                _context.Categories.Update(category);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"✅ Catégorie '{category.Name}' modifiée !";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return View(category);
            }
        }

        // GET: Categories/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();

            if (!await IsAdmin(category.HouseholdId))
            {
                TempData["Error"] = "Seul l'administrateur peut supprimer des catégories.";
                return RedirectToAction("Index");
            }

            return View(category);
        }

        // POST: Categories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return RedirectToAction(nameof(Index));
            }

            if (!await IsAdmin(category.HouseholdId))
            {
                TempData["Error"] = "Seul l'administrateur peut supprimer des catégories.";
                return RedirectToAction("Index");
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            TempData["Success"] = "✅ Catégorie supprimée !";
            return RedirectToAction(nameof(Index));
        }
    }
}