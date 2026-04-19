using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Darna.Models;
using Darna.Data;

namespace Darna.Controllers
{
    [Authorize]
    public class HouseholdsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;

        public HouseholdsController(ApplicationDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ================================================================
        // INDEX : Liste des colocations
        // ================================================================
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId);

            if (user?.HouseholdId != null)
            {
                // L'utilisateur est déjà dans une colocation
                var household = await _context.Households
                    .Include(h => h.Members)
                    .FirstOrDefaultAsync(h => h.Id == user.HouseholdId);
                return View(new List<Household> { household });
            }

            var households = await _context.Households
                .Include(h => h.Members)
                .Where(h => h.CreatedByUserId == userId)
                .ToListAsync();

            return View(households);
        }

        // ================================================================
        // CREATE : Un utilisateur ne peut créer qu'UNE SEULE colocation
        // ================================================================
        public async Task<IActionResult> Create()
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId);

            // Vérifier si l'utilisateur est déjà dans une colocation
            if (user?.HouseholdId != null)
            {
                TempData["Error"] = "Vous êtes déjà dans une colocation. Vous ne pouvez pas en créer une autre.";
                return RedirectToAction(nameof(Index));
            }

            return View();
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Household household)
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId);

            // Vérifier si l'utilisateur est déjà dans une colocation
            if (user?.HouseholdId != null)
            {
                TempData["Error"] = "Vous êtes déjà dans une colocation. Vous ne pouvez pas en créer une autre.";
                return RedirectToAction(nameof(Index));
            }

            // Générer un code unique
            string code = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
            household.AccessCode = code;
            household.CreatedDate = DateTime.Now;
            household.CreatedByUserId = userId;
            household.IsActive = true;

            _context.Add(household);
            await _context.SaveChangesAsync();

            // Ajouter l'utilisateur comme membre
            user.HouseholdId = household.Id;
            await _userManager.UpdateAsync(user);

            TempData["Success"] = $"✅ Colocation '{household.Name}' créée ! Code: {household.AccessCode}";
            return RedirectToAction(nameof(Index));
        }

        // ================================================================
        // JOIN : Un utilisateur ne peut rejoindre qu'UNE SEULE colocation
        // ================================================================
        public async Task<IActionResult> Join()
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId);

            // Vérifier si l'utilisateur est déjà dans une colocation
            if (user?.HouseholdId != null)
            {
                TempData["Error"] = "Vous êtes déjà dans une colocation. Vous ne pouvez pas en rejoindre une autre.";
                return RedirectToAction(nameof(Index));
            }

            return View();
        }

        // POST: Join
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Join(string accessCode)
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId);

            // Vérifier si l'utilisateur est déjà dans une colocation
            if (user?.HouseholdId != null)
            {
                TempData["Error"] = "Vous êtes déjà dans une colocation.";
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrEmpty(accessCode))
            {
                TempData["Error"] = "Code d'accès requis";
                return View();
            }

            var household = await _context.Households
                .FirstOrDefaultAsync(h => h.AccessCode == accessCode.ToUpper());

            if (household == null)
            {
                TempData["Error"] = "Code d'accès invalide";
                return View();
            }

            user.HouseholdId = household.Id;
            await _userManager.UpdateAsync(user);

            TempData["Success"] = $"✅ Vous avez rejoint la colocation '{household.Name}' !";
            return RedirectToAction(nameof(Index));
        }

        // ================================================================
        // LEAVE : Quitter une colocation
        // ================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Leave()
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId);

            if (user?.HouseholdId != null)
            {
                user.HouseholdId = null;
                await _userManager.UpdateAsync(user);
                TempData["Success"] = "Vous avez quitté la colocation.";
            }

            return RedirectToAction(nameof(Index));
        }
        // ================================================================
        // DELETE : Afficher la confirmation (GET)
        // ================================================================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var household = await _context.Households
                .Include(h => h.Members)
                .Include(h => h.Categories)
                .Include(h => h.Tasks)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (household == null) return NotFound();

            // Vérifier que l'utilisateur est admin
            var userId = _userManager.GetUserId(User);
            if (household.CreatedByUserId != userId)
            {
                TempData["Error"] = "Seul l'administrateur peut supprimer la colocation.";
                return RedirectToAction(nameof(Index));
            }

            return View(household);
        }

        // ================================================================
        // DELETE : Confirmer la suppression (POST)
        // ================================================================
        // ================================================================
        // DELETE : Confirmer la suppression (POST)
        // ================================================================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var household = await _context.Households
                .Include(h => h.Members)
                .Include(h => h.Categories)
                    .ThenInclude(c => c.Tasks)
                .Include(h => h.Tasks)
                .Include(h => h.Rewards)
                .FirstOrDefaultAsync(h => h.Id == id);

            if (household == null)
            {
                TempData["Error"] = "Colocation non trouvée.";
                return RedirectToAction(nameof(Index));
            }

            // Vérifier que l'utilisateur est admin
            var userId = _userManager.GetUserId(User);
            if (household.CreatedByUserId != userId)
            {
                TempData["Error"] = "Seul l'administrateur peut supprimer la colocation.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                // 1. Récupérer tous les IDs des tâches
                var taskIds = household.Tasks.Select(t => t.Id).ToList();

                // 2. Supprimer les Assignments liés aux tâches
                if (taskIds.Any())
                {
                    var assignments = await _context.Assignments
                        .Where(a => taskIds.Contains(a.TaskItemId))
                        .ToListAsync();
                    if (assignments.Any())
                    {
                        _context.Assignments.RemoveRange(assignments);
                        await _context.SaveChangesAsync();
                    }
                }

                // 3. Supprimer les MemberPurchases liés aux récompenses
                var rewardIds = household.Rewards.Select(r => r.Id).ToList();
                if (rewardIds.Any())
                {
                    var purchases = await _context.MemberPurchases
                        .Where(p => rewardIds.Contains(p.RewardId))
                        .ToListAsync();
                    if (purchases.Any())
                    {
                        _context.MemberPurchases.RemoveRange(purchases);
                        await _context.SaveChangesAsync();
                    }
                }

                // 4. Supprimer les Tâches
                if (household.Tasks.Any())
                {
                    _context.TaskItems.RemoveRange(household.Tasks);
                    await _context.SaveChangesAsync();
                }

                // 5. Supprimer les Récompenses
                if (household.Rewards.Any())
                {
                    _context.Rewards.RemoveRange(household.Rewards);
                    await _context.SaveChangesAsync();
                }

                // 6. Supprimer les Catégories
                if (household.Categories.Any())
                {
                    _context.Categories.RemoveRange(household.Categories);
                    await _context.SaveChangesAsync();
                }

                // 7. Retirer tous les membres de la colocation
                foreach (var member in household.Members)
                {
                    member.HouseholdId = null;
                    await _userManager.UpdateAsync(member);
                }

                // 8. Supprimer la colocation
                _context.Households.Remove(household);
                await _context.SaveChangesAsync();

                TempData["Success"] = "✅ Colocation supprimée avec succès !";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Erreur lors de la suppression : {ex.Message}";
                if (ex.InnerException != null)
                {
                    TempData["Error"] += $" Détail : {ex.InnerException.Message}";
                }
            }

            return RedirectToAction(nameof(Index));
        }   
    }
}