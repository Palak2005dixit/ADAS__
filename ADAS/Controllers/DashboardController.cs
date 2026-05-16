using ADAS.Data;
using Microsoft.AspNetCore.Mvc;

namespace ADAS.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AppDbContext context;

        public DashboardController(AppDbContext context)
        {
            this.context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Live()
        {
            return View();
        }

        public IActionResult Events()
        {
            return View();
        }

        public IActionResult Reports()
        {
            var reports = context.DeviceTrackings.ToList();

            return View(reports);
        }
    }
}