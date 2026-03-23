using Juego_Y_Aprendo.Models.ViewModels;
using Juego_Y_Aprendo.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Juego_Y_Aprendo.Controllers
{
    public class AccountController : Controller
    {
        private readonly UsuarioService usuarioService;

        public AccountController(UsuarioService usuarioService)
        {
            this.usuarioService = usuarioService;
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            var usuario = usuarioService.Login(model);
            if (usuario == null)
            {
                ModelState.AddModelError("", "Contraseña y/o correo incorrectos");
                return View(model);
            }
            else
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                    new Claim(ClaimTypes.Name, usuario.NombreCompleto),
                    new Claim(ClaimTypes.Email, usuario.CorreoElectronico),

                };
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                var principal = new ClaimsPrincipal(identity);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                return RedirectToAction("Index", "Home");
            }
        }

        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var resultado = usuarioService.RegistrarUsuario(model);
                if (!resultado.Item1)
                {
                    ModelState.AddModelError("", resultado.Item2);
                    return View(model);
                }
                else
                {
                    return RedirectToAction(nameof(Login));
                }
            }
            else
            {
                return View(model);
            }

        }
    }
}
