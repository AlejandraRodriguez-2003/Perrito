using Microsoft.AspNetCore.Mvc;
using proyecto_programacion.Models;
using proyecto_programacion.Services;
namespace proyecto_programacion.Controllers.Controllers
{

    public class AccountController : Controller
    {
        private readonly AuthService _authService;

        public AccountController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View("~/Views/Account2/Login.cshtml");
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View("~/Views/Account2/Login.cshtml", model);

            bool valido =
                _authService.ValidarUsuario(
                    model.Usuario,
                    model.Password);


            if (valido)
                return RedirectToAction("Welcome");

            ModelState.AddModelError("", "Usuario o contraseña incorrectos");
            return View("~/Views/Account2/Login.cshtml", model);
        }

        [HttpGet]
        public IActionResult Welcome()
        {
            return RedirectToAction("Index", "Dog");
        }
    }
}

