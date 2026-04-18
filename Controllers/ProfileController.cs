using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsGym.Data;
using SportsGym.Models;
using SportsGym.ViewModels;

namespace SportsGym.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProfileController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Редактирование профиля клиента
        [HttpGet]
        public async Task<IActionResult> EditClient()
        {
            var user = await _userManager.GetUserAsync(User);
            var client = await _context.Clients.FirstOrDefaultAsync(c => c.UserId == user.Id);
            if (client == null) return NotFound("Клиент не найден");

            var model = new EditClientProfileViewModel
            {
                ClientId = client.Id,
                FullName = user.FullName,
                DateOfBirth = user.DateOfBirth,
                Gender = user.Gender,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditClient(EditClientProfileViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.GetUserAsync(User);
            var client = await _context.Clients.FirstOrDefaultAsync(c => c.UserId == user.Id);
            if (client == null) return NotFound();

            user.FullName = model.FullName;
            user.DateOfBirth = model.DateOfBirth;
            user.Gender = model.Gender;
            user.Email = model.Email;
            user.UserName = model.Email;
            user.PhoneNumber = model.PhoneNumber;

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                TempData["Success"] = "Профиль успешно обновлён";
                return RedirectToAction("MyTrainings", "Training");
            }
            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);
            return View(model);
        }

        // Редактирование профиля тренера
        [HttpGet]
        public async Task<IActionResult> EditTrainer()
        {
            var user = await _userManager.GetUserAsync(User);
            var trainer = await _context.Trainers.Include(t => t.User).FirstOrDefaultAsync(t => t.UserId == user.Id);
            if (trainer == null) return NotFound("Тренер не найден");

            var model = new EditTrainerProfileViewModel
            {
                TrainerId = trainer.Id,
                FullName = user.FullName,
                DateOfBirth = user.DateOfBirth,
                Gender = user.Gender,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Status = trainer.Status,
                Specialization = trainer.Specialization,
                WorkSchedule = trainer.WorkSchedule
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditTrainer(EditTrainerProfileViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.GetUserAsync(User);
            var trainer = await _context.Trainers.FirstOrDefaultAsync(t => t.UserId == user.Id);
            if (trainer == null) return NotFound();

            user.FullName = model.FullName;
            user.DateOfBirth = model.DateOfBirth;
            user.Gender = model.Gender;
            user.Email = model.Email;
            user.UserName = model.Email;
            user.PhoneNumber = model.PhoneNumber;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);
                return View(model);
            }

            trainer.Status = model.Status;
            trainer.Specialization = model.Specialization;
            trainer.WorkSchedule = model.WorkSchedule;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Профиль тренера обновлён";
            return RedirectToAction("Dashboard", "Trainer");
        }
    }
}