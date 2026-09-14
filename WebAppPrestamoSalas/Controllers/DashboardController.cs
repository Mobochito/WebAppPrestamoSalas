using Microsoft.AspNetCore.Mvc;
using WebAppPrestamoSalas.Services;

namespace WebAppPrestamoSalas.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        public IActionResult Index()
        {
            var viewModel = _dashboardService.GetDashboardData();
            return View(viewModel);
        }

        [HttpGet]
        public IActionResult GetDashboardData()
        {
            var data = _dashboardService.GetDashboardData();
            return Json(data);
        }
    }
}
