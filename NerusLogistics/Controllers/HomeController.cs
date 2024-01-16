using Microsoft.AspNetCore.Mvc;
using NerusLogistics.Models;
using System.Diagnostics;

namespace NerusLogistics.Controllers
{
	public class HomeController : Controller
	{
		private readonly ILogger<HomeController> _logger;

		public HomeController(ILogger<HomeController> logger)
		{
			_logger = logger;
		}

		public IActionResult Index()
		{

			// Load resumen trips
			var tripsResumen = new List<TripResumenViewModel>{
				new TripResumenViewModel(),
				new TripResumenViewModel(),
				new TripResumenViewModel(),
				new TripResumenViewModel(),
				new TripResumenViewModel()
			};

			// Load resumen card
			var resumenCards = new List<ResumenCardViewModel>
            {
                new ResumenCardViewModel("Ordenes", "24"),
                new ResumenCardViewModel("Viajes",  "20"),
                new ResumenCardViewModel("Indicador3", "22"),
                new ResumenCardViewModel("Indicador4", "17")
            };


			ViewData["TripsResumen"] = tripsResumen;
			ViewData["ResumenCards"] = resumenCards;

			return View();
		}

		public IActionResult Privacy()
		{
			return View();
		}

		[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
		public IActionResult Error()
		{
			return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
		}
	}
}
