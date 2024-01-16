using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using NerusLogistics.Data;
using NerusLogistics.Models;

namespace NerusLogistics.Controllers
{
    public class ViajesController( ILogger<ViajesController> logger, SAFWebapiService service) : Controller
    {
        private readonly ILogger<ViajesController> _logger = logger;
        private readonly SAFWebapiService service = service;

        public async Task<IActionResult> Index()
        {

            int anio = 2023;
            int mes = 12;

            var viajeResumenMensual = await service.ResumenMensual(anio, mes);
            if( viajeResumenMensual == null)
            {
                // TODO: Render bad request or fail 
                throw new NotImplementedException("");
            }

            // Generate cards
            var resumeCards = new List<ResumenCardViewModel>();
            resumeCards.Add( new ResumenCardViewModel("Total Viajes", viajeResumenMensual.TotalViajes.ToString("n0") ));
            resumeCards.Add( new ResumenCardViewModel("Viajes Abiertos", viajeResumenMensual.Abiertos.ToString("n0") ));
            resumeCards.Add( new ResumenCardViewModel("Viajes Cerrados", viajeResumenMensual.Cerrados.ToString("n0") ));
            resumeCards.Add( new ResumenCardViewModel("Viajes Cancelados", viajeResumenMensual.Cancelados.ToString("n0") ));
            resumeCards.Add( new ResumenCardViewModel("Viajes Facturados", viajeResumenMensual.Facturados.ToString("n0") ));
            resumeCards.Add( new ResumenCardViewModel("Importe Total", viajeResumenMensual.ImporteTotal.ToString("c2") ));
            ViewData["ResumeCards"] = resumeCards;


            return View(viajeResumenMensual);
        }
    }
}
