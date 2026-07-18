using Microsoft.AspNetCore.Mvc;
using proyecto_programacion.Services;

namespace proyecto_programacion.Controllers
{
    public class DogController : Controller
    {
        private readonly DogWcfClientService _dogService;

        public DogController(DogWcfClientService dogService)
        {
            _dogService = dogService;
        }

        public async Task<IActionResult> Index()
        {
            var modelo = await _dogService.ObtenerPerritoAsync();
            return View(modelo);
        }
    }
}
