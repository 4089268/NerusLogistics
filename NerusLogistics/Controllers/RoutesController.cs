using Microsoft.AspNetCore.Mvc;

namespace NerusLogistics.Controllers
{
    public class RoutesController : Controller
    {
        private readonly ILogger<RoutesController> _logger;

        public RoutesController(ILogger<RoutesController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
