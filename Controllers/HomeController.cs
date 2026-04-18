using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsGym.Data;
using SportsGym.Models;

namespace SportsGym.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // Расписание групповых тренировок с фильтром по залу и дате
        public async Task<IActionResult> GroupScheduleByHall(int? hallId, DateTime? startDate)
        {
            var halls = await _context.GymHalls.ToListAsync();
            ViewBag.Halls = halls;
            ViewBag.SelectedHallId = hallId;
            ViewBag.StartDate = startDate ?? DateTime.Now.Date;

            var query = _context.GroupTrainings
                .Include(gt => gt.Trainer).ThenInclude(t => t.User)
                .Include(gt => gt.GymHall)
                .Where(gt => gt.DateTime >= (startDate ?? DateTime.Now.Date));

            if (hallId.HasValue && hallId.Value > 0)
            {
                query = query.Where(gt => gt.GymHallId == hallId.Value);
            }

            var trainings = await query.OrderBy(gt => gt.DateTime).ToListAsync();
            return View(trainings);
        }
    }
}