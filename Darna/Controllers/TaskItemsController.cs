using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Darna.Models;
using Darna.Data;
using System.Security.Claims;

namespace Darna.Controllers
{
    [Authorize]
    public class TaskItemsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;

        public TaskItemsController(ApplicationDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ================================================================
        // Vérifier si l'utilisateur est admin
        // ================================================================
        private async Task<bool> IsAdmin()
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId);
            if (user?.HouseholdId == null) return false;

            var household = await _context.Households
                .FirstOrDefaultAsync(h => h.Id == user.HouseholdId);
            return household?.CreatedByUserId == userId;
        }

        // ================================================================
        // INDEX : Liste des tâches
        // - Admin voit toutes les tâches de la colocation
        // - Membre voit uniquement ses tâches assignées
        // ================================================================
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId);

            if (user?.HouseholdId == null)
            {
                TempData["Error"] = "Vous devez d'abord rejoindre ou créer une colocation.";
                return RedirectToAction("Index", "Households");
            }

            var isAdmin = await IsAdmin();
            ViewBag.IsAdmin = isAdmin;

            List<TaskItem> tasks;

            if (isAdmin)
            {
                // Admin voit toutes les tâches de la colocation
                tasks = await _context.TaskItems
                    .Include(t => t.Category)
                    .Include(t => t.AssignedToUser)
                    .Where(t => t.HouseholdId == user.HouseholdId)
                    .OrderByDescending(t => t.Status)
                    .ThenBy(t => t.DueDate)
                    .ToListAsync();
            }
            else
            {
                // Membre voit uniquement ses tâches assignées
                tasks = await _context.TaskItems
                    .Include(t => t.Category)
                    .Include(t => t.AssignedToUser)
                    .Where(t => t.HouseholdId == user.HouseholdId && t.AssignedToUserId == userId)
                    .OrderByDescending(t => t.Status)
                    .ThenBy(t => t.DueDate)
                    .ToListAsync();
            }

            return View(tasks);
        }

        // ================================================================
        // MYTASKS : Afficher uniquement les tâches de l'utilisateur connecté
        // ================================================================
        public async Task<IActionResult> MyTasks()
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId);

            if (user?.HouseholdId == null)
            {
                TempData["Error"] = "Vous devez d'abord rejoindre ou créer une colocation.";
                return RedirectToAction("Index", "Households");
            }

            var tasks = await _context.TaskItems
                .Include(t => t.Category)
                .Include(t => t.AssignedToUser)
                .Where(t => t.HouseholdId == user.HouseholdId && t.AssignedToUserId == userId)
                .OrderByDescending(t => t.Status)
                .ThenBy(t => t.DueDate)
                .ToListAsync();

            ViewBag.IsAdmin = await IsAdmin();
            return View("Index", tasks);
        }

        // ================================================================
        // CREATE : Formulaire de création (Admin uniquement)
        // ================================================================
        public async Task<IActionResult> Create()
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId);

            if (user?.HouseholdId == null)
            {
                return RedirectToAction("Index", "Households");
            }

            if (!await IsAdmin())
            {
                TempData["Error"] = "Seul l'administrateur peut créer des tâches.";
                return RedirectToAction("Index");
            }

            ViewBag.Categories = await _context.Categories
                .Where(c => c.HouseholdId == user.HouseholdId)
                .OrderBy(c => c.Name)
                .ToListAsync();

            ViewBag.Members = await _context.Users
                .Where(u => u.HouseholdId == user.HouseholdId)
                .ToListAsync();

            return View();
        }

        // ================================================================
        // CREATE (POST) : Sauvegarder une nouvelle tâche
        // ================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TaskItem task)
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId);

            if (user?.HouseholdId == null)
            {
                return RedirectToAction("Index", "Households");
            }

            if (!await IsAdmin())
            {
                TempData["Error"] = "Seul l'administrateur peut créer des tâches.";
                return RedirectToAction("Index");
            }

            task.HouseholdId = user.HouseholdId.Value;
            task.Status = TaskItemStatus.Pending;

            _context.TaskItems.Add(task);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"✅ Tâche '{task.Title}' créée avec succès !";
            return RedirectToAction(nameof(Index));
        }

        // ================================================================
        // EDIT : Formulaire de modification (Admin uniquement)
        // Règle : On ne peut pas modifier une tâche dont la date est ≤ aujourd'hui
        // ================================================================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var task = await _context.TaskItems
                .Include(t => t.Category)
                .Include(t => t.AssignedToUser)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null) return NotFound();

            if (!await IsAdmin())
            {
                TempData["Error"] = "Seul l'administrateur peut modifier des tâches.";
                return RedirectToAction("Index");
            }

            var today = DateTime.Today;

            // Vérifier si la tâche peut être modifiée
            if (task.DueDate.HasValue && task.DueDate.Value.Date <= today)
            {
                TempData["Error"] = $"❌ Impossible de modifier cette tâche. La date limite ({task.DueDate.Value.ToString("dd/MM/yyyy")}) est déjà passée ou est aujourd'hui.";
                return RedirectToAction("Index");
            }

            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId);

            ViewBag.Categories = await _context.Categories
                .Where(c => c.HouseholdId == user.HouseholdId)
                .OrderBy(c => c.Name)
                .ToListAsync();

            ViewBag.Members = await _context.Users
                .Where(u => u.HouseholdId == user.HouseholdId)
                .ToListAsync();

            return View(task);
        }

        // ================================================================
        // EDIT (POST) : Enregistrer les modifications
        // ================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TaskItem task)
        {
            if (id != task.Id) return NotFound();

            if (!await IsAdmin())
            {
                TempData["Error"] = "Seul l'administrateur peut modifier des tâches.";
                return RedirectToAction("Index");
            }

            var existingTask = await _context.TaskItems.FindAsync(id);
            if (existingTask == null) return NotFound();

            var today = DateTime.Today;

            // Vérifier si la tâche peut être modifiée
            if (existingTask.DueDate.HasValue && existingTask.DueDate.Value.Date <= today)
            {
                TempData["Error"] = $"❌ Impossible de modifier cette tâche. La date limite ({existingTask.DueDate.Value.ToString("dd/MM/yyyy")}) est déjà passée ou est aujourd'hui.";
                return RedirectToAction("Index");
            }

            try
            {
                existingTask.Title = task.Title;
                existingTask.Description = task.Description;
                existingTask.Points = task.Points;
                existingTask.CategoryId = task.CategoryId;
                existingTask.AssignedToUserId = task.AssignedToUserId;
                existingTask.DueDate = task.DueDate;

                await _context.SaveChangesAsync();
                TempData["Success"] = $"✅ Tâche '{existingTask.Title}' modifiée !";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return View(task);
            }
        }

        // ================================================================
        // DELETE : Confirmation de suppression (Admin uniquement)
        // Règle : On ne peut pas supprimer une tâche dont la date ≤ aujourd'hui
        // ================================================================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var task = await _context.TaskItems
                .Include(t => t.Category)
                .Include(t => t.AssignedToUser)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (task == null) return NotFound();

            if (!await IsAdmin())
            {
                TempData["Error"] = "Seul l'administrateur peut supprimer des tâches.";
                return RedirectToAction("Index");
            }

            var today = DateTime.Today;

            // Vérifier si la tâche peut être supprimée
            if (task.DueDate.HasValue && task.DueDate.Value.Date <= today)
            {
                TempData["Error"] = $"❌ Impossible de supprimer cette tâche. La date limite ({task.DueDate.Value.ToString("dd/MM/yyyy")}) est déjà passée ou est aujourd'hui.";
                return RedirectToAction("Index");
            }

            return View(task);
        }

        // ================================================================
        // DELETE (POST) : Supprimer une tâche
        // ================================================================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var task = await _context.TaskItems.FindAsync(id);
            if (task == null)
            {
                return RedirectToAction(nameof(Index));
            }

            if (!await IsAdmin())
            {
                TempData["Error"] = "Seul l'administrateur peut supprimer des tâches.";
                return RedirectToAction("Index");
            }

            var today = DateTime.Today;

            // Vérifier si la tâche peut être supprimée
            if (task.DueDate.HasValue && task.DueDate.Value.Date <= today)
            {
                TempData["Error"] = $"❌ Impossible de supprimer cette tâche. La date limite ({task.DueDate.Value.ToString("dd/MM/yyyy")}) est déjà passée ou est aujourd'hui.";
                return RedirectToAction("Index");
            }

            _context.TaskItems.Remove(task);
            await _context.SaveChangesAsync();
            TempData["Success"] = "✅ Tâche supprimée !";
            return RedirectToAction(nameof(Index));
        }

        // ================================================================
        // COMPLETE : Marquer une tâche comme terminée (Membre uniquement)
        // Règle : On ne peut terminer que si la date courante ≤ date limite
        // ================================================================
        [HttpPost]
        public async Task<IActionResult> Complete(int id)
        {
            var task = await _context.TaskItems
                .Include(t => t.AssignedToUser)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
            {
                TempData["Error"] = "Tâche non trouvée.";
                return RedirectToAction(nameof(Index));
            }

            var userId = _userManager.GetUserId(User);
            var today = DateTime.Today;

            // Vérifier que la tâche est assignée à l'utilisateur connecté
            if (task.AssignedToUserId != userId)
            {
                TempData["Error"] = "Vous ne pouvez terminer que vos propres tâches.";
                return RedirectToAction(nameof(Index));
            }

            // Vérifier que la tâche n'est pas déjà terminée
            if (task.Status == TaskItemStatus.Completed)
            {
                TempData["Error"] = "Cette tâche est déjà terminée.";
                return RedirectToAction(nameof(Index));
            }

            // Vérifier que la tâche n'est pas déjà en retard
            if (task.Status == TaskItemStatus.Late)
            {
                TempData["Error"] = "Cette tâche est en retard, vous ne pouvez plus la terminer.";
                return RedirectToAction(nameof(Index));
            }

            // RÈGLE : Vérifier que la date courante ≤ date limite
            if (task.DueDate.HasValue && task.DueDate.Value.Date < today)
            {
                // Tâche en retard : marquer comme Late sans gain de points
                task.Status = TaskItemStatus.Late;
                await _context.SaveChangesAsync();
                TempData["Warning"] = $"⚠️ Tâche '{task.Title}' en retard ! Date limite dépassée.";
                return RedirectToAction(nameof(Index));
            }

            // Tâche terminée à temps : gain de points
            task.Status = TaskItemStatus.Completed;

            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                user.TotalPoints += task.Points;
                await _userManager.UpdateAsync(user);
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = $"✅ Tâche '{task.Title}' terminée ! +{task.Points} points";
            return RedirectToAction(nameof(Index));
        }

        // ================================================================
        // CHECKLATE : Vérifier les tâches en retard (appel AJAX)
        // ================================================================
        [HttpPost]
        public async Task<IActionResult> CheckLateTasks()
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId);

            if (user?.HouseholdId == null)
            {
                return Json(new { count = 0 });
            }

            var today = DateTime.Today;

            var lateTasks = await _context.TaskItems
                .Where(t => t.HouseholdId == user.HouseholdId
                            && t.AssignedToUserId == userId
                            && t.Status == TaskItemStatus.Pending
                            && t.DueDate.HasValue
                            && t.DueDate.Value.Date < today)
                .ToListAsync();

            foreach (var task in lateTasks)
            {
                task.Status = TaskItemStatus.Late;
            }

            await _context.SaveChangesAsync();

            return Json(new { count = lateTasks.Count });
        }
    }
}