// Controllers/TrainingController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsGym.Data;
using SportsGym.Models;
using SportsGym.ViewModels;
using System.Security.Claims;

namespace SportsGym.Controllers
{
    [Authorize(Roles = "Client")]
    public class TrainingController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public TrainingController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Просмотр групповых тренировок (расписание)
        public async Task<IActionResult> GroupSchedule()
        {
            var trainings = await _context.GroupTrainings
                .Include(t => t.Trainer).ThenInclude(t => t.User)
                .Include(t => t.GymHall)
                .Include(t => t.Registrations)
                .Where(t => t.DateTime > DateTime.Now)
                .OrderBy(t => t.DateTime)
                .Select(t => new GroupScheduleViewModel
                {
                    Id = t.Id,
                    Name = t.Name,
                    DateTime = t.DateTime,
                    DurationMinutes = t.DurationMinutes,
                    TrainerFullName = t.Trainer.User.FullName,
                    GymHallName = t.GymHall.Name,
                    MaxParticipants = t.MaxParticipants,
                    AvailableSlots = t.MaxParticipants - t.Registrations.Count,
                    IsRegistered = t.Registrations.Any(r => r.Client.UserId == _userManager.GetUserId(User))
                })
                .ToListAsync();

            return View(trainings);
        }

        // Запись на групповую тренировку
        [HttpPost]
        public async Task<IActionResult> RegisterForGroup(int trainingId)
        {
            var userId = _userManager.GetUserId(User);
            var client = await _context.Clients.FirstOrDefaultAsync(c => c.UserId == userId);
            if (client == null) return NotFound();

            var training = await _context.GroupTrainings
                .Include(t => t.Registrations)
                .FirstOrDefaultAsync(t => t.Id == trainingId);
            if (training == null) return NotFound();

            // Проверка, не записан ли уже
            if (training.Registrations.Any(r => r.ClientId == client.Id))
            {
                TempData["Error"] = "Вы уже записаны на эту тренировку";
                return RedirectToAction("GroupSchedule");
            }

            if (training.Registrations.Count >= training.MaxParticipants)
            {
                TempData["Error"] = "Нет свободных мест";
                return RedirectToAction("GroupSchedule");
            }

            var registration = new GroupTrainingRegistration
            {
                GroupTrainingId = trainingId,
                ClientId = client.Id,
                RegistrationDate = DateTime.Now
            };
            _context.GroupTrainingRegistrations.Add(registration);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Вы успешно записаны на тренировку";
            return RedirectToAction("GroupSchedule");
        }

        // Отмена записи на групповую тренировку
        [HttpPost]
        public async Task<IActionResult> CancelGroupRegistration(int registrationId)
        {
            var registration = await _context.GroupTrainingRegistrations.FindAsync(registrationId);
            if (registration != null)
            {
                _context.GroupTrainingRegistrations.Remove(registration);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Запись отменена";
            }
            return RedirectToAction("MyTrainings");
        }

        // Мои тренировки (групповые и индивидуальные)
        public async Task<IActionResult> MyTrainings()
        {
            var userId = _userManager.GetUserId(User);
            var client = await _context.Clients
                .Include(c => c.IndividualTrainings)
                    .ThenInclude(i => i.Trainer).ThenInclude(t => t.User)
                .Include(c => c.GroupTrainings)
                    .ThenInclude(g => g.GroupTraining).ThenInclude(gt => gt.Trainer).ThenInclude(t => t.User)
                .Include(c => c.GroupTrainings)
                    .ThenInclude(g => g.GroupTraining).ThenInclude(gt => gt.GymHall)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (client == null) return NotFound();

            var model = new MyTrainingsViewModel
            {
                IndividualTrainings = client.IndividualTrainings.Where(i => i.DateTime > DateTime.Now).ToList(),
                GroupRegistrations = client.GroupTrainings.Where(g => g.GroupTraining.DateTime > DateTime.Now).ToList()
            };
            return View(model);
        }

        // Форма запроса индивидуальной тренировки
        public async Task<IActionResult> RequestIndividual()
        {
            var trainers = await _context.Trainers
                .Include(t => t.User)
                .ToListAsync();
            ViewBag.Trainers = trainers;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> RequestIndividual(int trainerId, DateTime dateTime, int durationMinutes)
        {
            var userId = _userManager.GetUserId(User);
            var client = await _context.Clients.FirstOrDefaultAsync(c => c.UserId == userId);
            if (client == null) return NotFound();

            var training = new IndividualTraining
            {
                TrainerId = trainerId,
                ClientId = client.Id,
                DateTime = dateTime,
                DurationMinutes = durationMinutes,
                IsConfirmed = false
            };
            _context.IndividualTrainings.Add(training);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Заявка на индивидуальную тренировку отправлена тренеру";
            return RedirectToAction("MyTrainings");
        }

        // Форма выбора тренера для записи
        public async Task<IActionResult> BookTrainer()
        {
            var trainers = await _context.Trainers
                .Include(t => t.User)
                .ToListAsync();
            return View(trainers);
        }

        // Выбор даты и получение свободных слотов для выбранного тренера
        [HttpGet]
        public async Task<IActionResult> GetAvailableSlots(int trainerId, DateTime? date)
        {
            var trainer = await _context.Trainers
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Id == trainerId);
            if (trainer == null) return NotFound();

            ViewBag.Trainer = trainer;
            ViewBag.SelectedDate = date ?? DateTime.Now.Date;

            var availableSlots = await GetFreeSlotsForTrainer(trainerId, ViewBag.SelectedDate);
            return View(availableSlots);
        }

        // Метод для расчёта свободных слотов
        private async Task<List<AvailableSlotViewModel>> GetFreeSlotsForTrainer(int trainerId, DateTime date)
        {
            var startTime = date.Date.AddHours(9);
            var endTime = date.Date.AddHours(21);
            var duration = TimeSpan.FromMinutes(60);
            var allSlots = new List<DateTime>();
            var current = startTime;
            while (current + duration <= endTime)
            {
                allSlots.Add(current);
                current = current.Add(duration);
            }

            // Получаем уже занятые слоты (индивидуальные тренировки тренера на эту дату)
            var occupied = await _context.IndividualTrainings
                .Where(it => it.TrainerId == trainerId && it.DateTime.Date == date.Date)
                .Select(it => it.DateTime)
                .ToListAsync();

            // Групповые тренировки тренера на эту дату (тренер занят)
            var groupOccupied = await _context.GroupTrainings
                .Where(gt => gt.TrainerId == trainerId && gt.DateTime.Date == date.Date)
                .Select(gt => gt.DateTime)
                .ToListAsync();

            var busySlots = occupied.Union(groupOccupied).ToList();

            var available = allSlots
                .Where(slot => !busySlots.Any(busy => busy.Date == slot.Date && busy.Hour == slot.Hour))
                .Select(slot => new AvailableSlotViewModel
                {
                    TrainerId = trainerId,
                    DateTime = slot,
                    DurationMinutes = (int)duration.TotalMinutes
                })
                .ToList();

            return available;
        }

        // Обработка записи на выбранный слот
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookSlot(int trainerId, DateTime dateTime, int durationMinutes)
        {
            var userId = _userManager.GetUserId(User);
            var client = await _context.Clients.FirstOrDefaultAsync(c => c.UserId == userId);
            if (client == null) return NotFound("Клиент не найден");

            // Проверка, не занят ли слот уже (повторная проверка)
            var isBusy = await _context.IndividualTrainings
                .AnyAsync(it => it.TrainerId == trainerId && it.DateTime == dateTime);
            if (isBusy)
            {
                TempData["Error"] = "Это время уже занято, выберите другое.";
                return RedirectToAction("GetAvailableSlots", new { trainerId, date = dateTime.Date });
            }

            var training = new IndividualTraining
            {
                TrainerId = trainerId,
                ClientId = client.Id,
                DateTime = dateTime,
                DurationMinutes = durationMinutes,
                IsConfirmed = false
            };
            _context.IndividualTrainings.Add(training);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Вы записаны на {dateTime:g} к тренеру. Ожидайте подтверждения.";
            return RedirectToAction("MyTrainings");
        }
    }
}