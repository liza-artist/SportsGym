using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsGym.Data;
using SportsGym.Models;

namespace SportsGym.Controllers
{
    [Authorize(Roles = "Admin,Manager")] // доступ только администраторам и менеджерам
    public class ScheduleController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ScheduleController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Список всех групповых тренировок
        public async Task<IActionResult> Index()
        {
            var trainings = await _context.GroupTrainings
                .Include(g => g.Trainer).ThenInclude(t => t.User)
                .Include(g => g.GymHall)
                .OrderBy(g => g.DateTime)
                .ToListAsync();
            return View(trainings);
        }

        // Форма создания новой тренировки
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Trainers = await _context.Trainers.Include(t => t.User).ToListAsync();
            ViewBag.Halls = await _context.GymHalls.ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GroupTraining model)
        {
            if (ModelState.IsValid)
            {
                _context.GroupTrainings.Add(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Тренировка успешно добавлена в расписание";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Trainers = await _context.Trainers.Include(t => t.User).ToListAsync();
            ViewBag.Halls = await _context.GymHalls.ToListAsync();
            return View(model);
        }

        // Форма редактирования тренировки
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var training = await _context.GroupTrainings.FindAsync(id);
            if (training == null) return NotFound();
            ViewBag.Trainers = await _context.Trainers.Include(t => t.User).ToListAsync();
            ViewBag.Halls = await _context.GymHalls.ToListAsync();
            return View(training);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, GroupTraining model)
        {
            if (id != model.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Расписание обновлено";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Trainers = await _context.Trainers.Include(t => t.User).ToListAsync();
            ViewBag.Halls = await _context.GymHalls.ToListAsync();
            return View(model);
        }

        // Удаление тренировки
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var training = await _context.GroupTrainings.FindAsync(id);
            if (training != null)
            {
                _context.GroupTrainings.Remove(training);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Тренировка удалена из расписания";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}