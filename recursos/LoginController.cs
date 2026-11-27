using Microsoft.AspNetCore.Mvc;
using TP_repaso2025.Services;
using TP_repaso2025.Models;
using TP_repaso2025.ViewModels;
namespace TP_repaso2025.Controllers
{
    public class LoginController: Controller
    {
        private readonly IAuthenticationService _authenticationService;
        private readonly ILogger _logger;
        public LoginController(IAuthenticationService authenticationService, ILogger<LoginController> loggger)
        {
            _authenticationService = authenticationService;
            _logger = loggger;
        }
        // vista del formulario de logeo
        [HttpGet]
        public IActionResult Index()
        {
            try
            {
                if (_authenticationService.IsAuthenticated()) return RedirectToAction("Index", "Tarea");

                return View(new LoginViewModel());

            }
            catch (Exception ex)
            {
                string mensajeError = $"Error inesperado en index login: {ex.Message} \n StackTrace: {ex.StackTrace}";
                _logger.LogError(mensajeError);
                TempData["MensajeCatch"] = "error inesperado al cargar el index de login";
                return RedirectToAction("Index");
            }
        }
        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            try
            {
                if (string.IsNullOrEmpty(model.UserName) || string.IsNullOrEmpty(model.Password))
                {
                    model.ErrorMessage = "Por favor, ingrese un nombre de usuario y contraseña.";
                    return View("Index", model);
                }
                // 1: caso de inicio de sesion exitoso
                if (_authenticationService.Login(model.UserName, model.Password))
                {
                    // guardar en log el evento de logeo exitoso
                    _logger.LogWarning("el usuario: " + model.UserName + ", se a logeado");
                    return RedirectToAction("Index", "Tarea");
                }

                // 2: caso de logeo invalido (usuario o contrasena incorrectas)
                model.ErrorMessage = "Usuario o contraseña incorrectos.";
                // guardar en el log el evento de logeo rechazado (contraseña o usuario incorrectos)
                _logger.LogWarning("el usuario: " + model.UserName + ", intento logearse con una contraseña incorrecta" + "contrasena utilizada: " + model.Password);
                return View("Index", model);
            }
            catch (Exception ex)
            {
                string mensajeError = $"Error inesperado post Login {ex.Message} \n StackTrace: {ex.StackTrace}";
                _logger.LogError(mensajeError);
                TempData["MensajeCatch"] = "error inesperado al cargar post login ";
                return RedirectToAction("Index");
            }

        }
        [HttpGet]
        public IActionResult Logout()
        {
            try
            {
                _authenticationService.Logout();
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                string mensajeError = $"Error inesperado logout {ex.Message} \n StackTrace: {ex.StackTrace}";
                _logger.LogError(mensajeError);
                TempData["MensajeCatch"] = "error inesperado en logout ";
                return RedirectToAction("Index");
            }
        }
    }
}
