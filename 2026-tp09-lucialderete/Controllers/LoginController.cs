using Microsoft.AspNetCore.Mvc;
using SistemaPresupuestos.Interfaces;
using SistemaPresupuestos.ViewModels;

namespace SistemaPresupuestos.Controllers;

public class LoginController : Controller
{
    private readonly IUsuarioRepository _usuarioRepo;
    private readonly ILogger<LoginController> _logger;

    public LoginController(IUsuarioRepository usuarioRepo, ILogger<LoginController> logger)
    {
        _usuarioRepo = usuarioRepo;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Index() => View(new LoginViewModel());

    [HttpPost]
    public IActionResult Login(LoginViewModel modelo)
    {
        try
        {
            if (!ModelState.IsValid) return View("Index", modelo);

            var usuario = _usuarioRepo.ValidarUsuario(modelo.Usuario, modelo.Clave);
            if (usuario != null)
            {
                HttpContext.Session.SetString("Usuario", usuario.NombreUsuario);
                HttpContext.Session.SetString("Rol", usuario.Rol);

                // TP9 Punto 1.1.a: Log Info en acceso exitoso
                _logger.LogInformation("el usuario " + usuario.NombreUsuario + " ingreso correctamente");
                return RedirectToAction("Index", "Home");
            }

            // TP9 Punto 1.1.b: Log Warning en acceso rechazado
            _logger.LogWarning("Intento de acceso invalido - Usuario:" + modelo.Usuario + " Clava ingresada: " + modelo.Clave);
            ViewBag.Error = "Usuario o contraseña incorrectos.";
            return View("Index", modelo);
        }
        catch (Exception ex)
        {
            // TP9 Punto 1.2 y 2.a
            _logger.LogError(ex.ToString());
            return View("Error");
        }
    }

    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index");
    }
}