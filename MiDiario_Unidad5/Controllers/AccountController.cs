using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using MiDiario_Unidad5.Models.ViewModels;
using MiDiario_Unidad5.Services;
using System.Security.Claims;

namespace MiDiario_Unidad5.Controllers
{
    public class AccountController : Controller
    {

        public AccountController(UsuariosService usuariosService)
        {
            UsuariosService = usuariosService;
        }

        public UsuariosService UsuariosService { get; }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var resultado = UsuariosService.RegistrarUsuario(model);
                if (!resultado.valido)
                {
                    ModelState.AddModelError("", resultado.texto);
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


        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var usuario = UsuariosService.Autenticar(model.Email ?? "",
                    model.Contraseña ?? "");
                if (usuario == null)
                {
                    ModelState.AddModelError("", "El usuario o contraseña son incorrectos");
                    return View(model);
                }
                //lista de claims, crearuna entidad
                //creare clains
                List<Claim> claims = new List<Claim>();
                claims.Add(new Claim(ClaimTypes.Name, usuario.Nombre));
                claims.Add(new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()));
                //claims.Add(new Claim(ClaimTypes.Role, usuario.Rol.Nombre));
                //crear una entidad identity
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                var principal = new ClaimsPrincipal(identity);
                await HttpContext.SignInAsync(principal, new AuthenticationProperties
                {
                    IsPersistent = true
                });
                return RedirectToAction("Index", "Home");
            }
            else
            {
                return View(model);
            }
        }


        




        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}

