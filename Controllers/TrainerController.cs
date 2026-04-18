
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsGym.Data;
using SportsGym.Models;
using SportsGym.ViewModels;

namespace SportsGym.Controllers
{
    [Authorize(Roles = "Trainer")]
    public class TrainerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public TrainerController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Dashboard()
        {
            var userId = _userManager.GetUserId(User);
            var trainer = await _context.Trainers
                .Include(t => t.IndividualTrainings)
                    .ThenInclude(i => i.Client).ThenInclude(c => c.User)
                .Include(t => t.GroupTrainings)
                .FirstOrDefaultAsync(t => t.UserId == userId);

            if (trainer == null) return NotFound();
            return View(trainer);
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmIndividual(int id)
        {
            var training = await _context.IndividualTrainings.FindAsync(id);
            if (training != null)
            {
                training.IsConfirmed = true;
                await _context.SaveChangesAsync();
                TempData["Success"] = "Тренировка подтверждена";
            }
            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        public async Task<IActionResult> CancelIndividual(int id)
        {
            var training = await _context.IndividualTrainings.FindAsync(id);
            if (training != null)
            {
                _context.IndividualTrainings.Remove(training);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Тренировка отклонена/удалена";
            }
            return RedirectToAction("Dashboard");
        }


        // Расписание тренировок тренера
        public async Task<IActionResult> Schedule()
        {
            var userId = _userManager.GetUserId(User);
            var trainer = await _context.Trainers
                .FirstOrDefaultAsync(t => t.UserId == userId);
            if (trainer == null) return NotFound();

            var groupTrainings = await _context.GroupTrainings
                .Include(gt => gt.GymHall)
                .Where(gt => gt.TrainerId == trainer.Id && gt.DateTime > DateTime.Now)
                .OrderBy(gt => gt.DateTime)
                .ToListAsync();

            var individualTrainings = await _context.IndividualTrainings
                .Include(it => it.Client).ThenInclude(c => c.User)
                .Where(it => it.TrainerId == trainer.Id && it.DateTime > DateTime.Now)
                .OrderBy(it => it.DateTime)
                .ToListAsync();

            var model = new TrainerScheduleViewModel
            {
                GroupTrainings = groupTrainings,
                IndividualTrainings = individualTrainings,
                TrainerName = trainer.User.FullName
            };
            return View(model);
        }
    }


}