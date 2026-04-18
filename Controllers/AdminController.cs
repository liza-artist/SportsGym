using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsGym.Data;
using SportsGym.Models;
using SportsGym.ViewModels;

namespace SportsGym.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ======================== УПРАВЛЕНИЕ ТРЕНЕРАМИ ========================

        public async Task<IActionResult> Trainers()
        {
            var trainers = await _context.Trainers.Include(t => t.User).ToListAsync();
            return View(trainers);
        }

        [HttpGet]
        public async Task<IActionResult> EditTrainer(int id)
        {
            var trainer = await _context.Trainers.Include(t => t.User).FirstOrDefaultAsync(t => t.Id == id);
            if (trainer == null) return NotFound();

            var model = new EditTrainerProfileViewModel
            {
                TrainerId = trainer.Id,
                FullName = trainer.User.FullName,
                DateOfBirth = trainer.User.DateOfBirth,
                Gender = trainer.User.Gender,
                Email = trainer.User.Email,
                PhoneNumber = trainer.User.PhoneNumber,
                Status = trainer.Status,
                Specialization = trainer.Specialization,
                WorkSchedule = trainer.WorkSchedule
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditTrainer(int id, EditTrainerProfileViewModel model)
        {
            if (id != model.TrainerId) return NotFound();
            if (!ModelState.IsValid) return View(model);

            var trainer = await _context.Trainers.Include(t => t.User).FirstOrDefaultAsync(t => t.Id == id);
            if (trainer == null) return NotFound();

            var user = trainer.User;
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

            TempData["Success"] = "Тренер успешно обновлён";
            return RedirectToAction("Trainers");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteTrainer(int id)
        {
            var trainer = await _context.Trainers.Include(t => t.User).FirstOrDefaultAsync(t => t.Id == id);
            if (trainer != null)
            {
                _context.Trainers.Remove(trainer);
                await _userManager.DeleteAsync(trainer.User);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Тренер удалён";
            }
            return RedirectToAction("Trainers");
        }

        // ======================== СОЗДАНИЕ ТРЕНЕРА (администратором) ========================

        [HttpGet]
        public IActionResult CreateTrainer()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTrainer(CreateTrainerViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                PhoneNumber = model.PhoneNumber
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);
                return View(model);
            }

            // Назначаем роль "Trainer"
            await _userManager.AddToRoleAsync(user, "Trainer");

            var trainer = new Trainer
            {
                UserId = user.Id,
                Status = model.Status,
                Specialization = model.Specialization,
                WorkSchedule = model.WorkSchedule
            };
            _context.Trainers.Add(trainer);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Тренер {model.FullName} успешно создан!";
            return RedirectToAction("Trainers");
        }

        // ======================== УПРАВЛЕНИЕ КЛИЕНТАМИ ========================

        public async Task<IActionResult> Clients()
        {
            var clients = await _context.Clients.Include(c => c.User).ToListAsync();
            return View(clients);
        }

        [HttpGet]
        public async Task<IActionResult> EditClient(int id)
        {
            var client = await _context.Clients.Include(c => c.User).FirstOrDefaultAsync(c => c.Id == id);
            if (client == null) return NotFound();

            var model = new EditClientProfileViewModel
            {
                ClientId = client.Id,
                FullName = client.User.FullName,
                DateOfBirth = client.User.DateOfBirth,
                Gender = client.User.Gender,
                Email = client.User.Email,
                PhoneNumber = client.User.PhoneNumber
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditClient(int id, EditClientProfileViewModel model)
        {
            if (id != model.ClientId) return NotFound();
            if (!ModelState.IsValid) return View(model);

            var client = await _context.Clients.Include(c => c.User).FirstOrDefaultAsync(c => c.Id == id);
            if (client == null) return NotFound();

            var user = client.User;
            user.FullName = model.FullName;
            user.DateOfBirth = model.DateOfBirth;
            user.Gender = model.Gender;
            user.Email = model.Email;
            user.UserName = model.Email;
            user.PhoneNumber = model.PhoneNumber;

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                await _context.SaveChangesAsync();
                TempData["Success"] = "Данные клиента обновлены";
                return RedirectToAction("Clients");
            }
            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteClient(int id)
        {
            var client = await _context.Clients.Include(c => c.User).FirstOrDefaultAsync(c => c.Id == id);
            if (client != null)
            {
                _context.Clients.Remove(client);
                await _userManager.DeleteAsync(client.User);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Клиент удалён";
            }
            return RedirectToAction("Clients");
        }

        // ======================== УПРАВЛЕНИЕ ЗАЛАМИ ========================

        public async Task<IActionResult> Halls()
        {
            var halls = await _context.GymHalls.ToListAsync();
            return View(halls);
        }

        [HttpPost]
        public async Task<IActionResult> CreateHall(GymHall hall)
        {
            if (ModelState.IsValid)
            {
                _context.GymHalls.Add(hall);
                await _context.SaveChangesAsync();
                return RedirectToAction("Halls");
            }
            return View(hall);
        }

        [HttpGet]
        public async Task<IActionResult> EditHall(int id)
        {
            var hall = await _context.GymHalls.FindAsync(id);
            if (hall == null) return NotFound();
            return View(hall);
        }

        [HttpPost]
        public async Task<IActionResult> EditHall(GymHall hall)
        {
            if (ModelState.IsValid)
            {
                _context.Update(hall);
                await _context.SaveChangesAsync();
                return RedirectToAction("Halls");
            }
            return View(hall);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteHall(int id)
        {
            var hall = await _context.GymHalls.FindAsync(id);
            if (hall != null)
            {
                _context.GymHalls.Remove(hall);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Зал удалён";
            }
            return RedirectToAction("Halls");
        }

        // ======================== УПРАВЛЕНИЕ ГРУППОВЫМИ ТРЕНИРОВКАМИ ========================

        public async Task<IActionResult> Schedule()
        {
            var trainings = await _context.GroupTrainings
                .Include(g => g.Trainer).ThenInclude(t => t.User)
                .Include(g => g.GymHall)
                .ToListAsync();
            return View(trainings);
        }

        [HttpGet]
        public async Task<IActionResult> CreateGroupTraining()
        {
            ViewBag.Trainers = await _context.Trainers.Include(t => t.User).ToListAsync();
            ViewBag.Halls = await _context.GymHalls.ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateGroupTraining(GroupTraining model)
        {
            if (ModelState.IsValid)
            {
                _context.GroupTrainings.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction("Schedule");
            }
            ViewBag.Trainers = await _context.Trainers.Include(t => t.User).ToListAsync();
            ViewBag.Halls = await _context.GymHalls.ToListAsync();
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> EditGroupTraining(int id)
        {
            var training = await _context.GroupTrainings.FindAsync(id);
            if (training == null) return NotFound();
            ViewBag.Trainers = await _context.Trainers.Include(t => t.User).ToListAsync();
            ViewBag.Halls = await _context.GymHalls.ToListAsync();
            return View(training);
        }

        [HttpPost]
        public async Task<IActionResult> EditGroupTraining(int id, GroupTraining model)
        {
            if (id != model.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction("Schedule");
            }
            ViewBag.Trainers = await _context.Trainers.Include(t => t.User).ToListAsync();
            ViewBag.Halls = await _context.GymHalls.ToListAsync();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteGroupTraining(int id)
        {
            var training = await _context.GroupTrainings.FindAsync(id);
            if (training != null)
            {
                _context.GroupTrainings.Remove(training);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Тренировка удалена";
            }
            return RedirectToAction("Schedule");
        }

        // ======================== УПРАВЛЕНИЕ ИНДИВИДУАЛЬНЫМИ ТРЕНИРОВКАМИ ========================

        public async Task<IActionResult> IndividualTrainings()
        {
            var trainings = await _context.IndividualTrainings
                .Include(i => i.Client).ThenInclude(c => c.User)
                .Include(i => i.Trainer).ThenInclude(t => t.User)
                .ToListAsync();
            return View(trainings);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteIndividualTraining(int id)
        {
            var training = await _context.IndividualTrainings.FindAsync(id);
            if (training != null)
            {
                _context.IndividualTrainings.Remove(training);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Заявка удалена";
            }
            return RedirectToAction("IndividualTrainings");
        }
    }
}