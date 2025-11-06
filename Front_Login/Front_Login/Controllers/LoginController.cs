using Front_Login.Models;  // Usa tu namespace, crea Models si no existe
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Text.Json;

namespace Front_Login.Controllers
{
    public class LoginController : Controller
    {
        private readonly HttpClient _httpClient;
        // Agrega logger si lo tienes
        // private readonly ILogger<LoginController> _logger;

        public LoginController(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("http://localhost:8080/");  
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(LoginRequest model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Por favor ingrese todos los campos";
                return View(model);
            }

            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/auth/login", model);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var user = JsonSerializer.Deserialize<UserResponse>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, model.Username),
                        new Claim("FullName", $"{user.nombre} {user.apellido}")
                    };

                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

                    return RedirectToAction("Index", "Home");
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    ViewBag.Error = "Usuario o contraseña incorrectos";
                    ViewBag.Failed = true;  // Para JS
                }
                else
                {
                    ViewBag.Error = "Error en el servidor de autenticación";
                }
            }
            catch (HttpRequestException)
            {
                ViewBag.Error = "El API de autenticación está fuera de servicio o no responde";
            }

            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("Index");
        }
    }

    // Modelos (agrega en Models/ si no tienes)
    public class LoginRequest
    {
        [Required] public string Username { get; set; } = "";
        [Required] public string Password { get; set; } = "";
    }

    public class UserResponse
    {
        public string nombre { get; set; } = "";
        public string apellido { get; set; } = "";
    }
}