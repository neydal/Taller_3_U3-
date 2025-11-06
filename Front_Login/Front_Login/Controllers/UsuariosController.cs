using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Front_Login.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Front_Login.Controllers
{
    
    public class UsuariosController : Controller
    {
        private readonly HttpClient _httpClient;
        private string Url_API = "http://localhost:8080";

        public UsuariosController()
        {
            _httpClient = new HttpClient();
        }

        public async Task<IActionResult> Index()
        {
            var usuarios = await GetUsuariosAsync();
            return View(usuarios);
        }

        public async Task<List<Usuario>> GetUsuariosAsync()
        {
            string url_api = Url_API+"/usuario";
            List<Usuario> usuarios = new List<Usuario>();
   
            try
            {
                HttpResponseMessage reponse =
                    await _httpClient.GetAsync(url_api);

                if (reponse.IsSuccessStatusCode)
                {
                    string json = await reponse.Content.ReadAsStringAsync();
                    usuarios = JsonConvert.DeserializeObject<List<Usuario>>(json);

                }
            }
            catch (Exception ex)
            {

            }

            return usuarios;
        }

        public async Task<List<Roles>> ObtenerRoles()
        {
            string url = Url_API+"/api/roles";
            List<Roles> roles = new List<Roles>();

            try
            {
                HttpResponseMessage reponse = await _httpClient.GetAsync(url);
                if (reponse.IsSuccessStatusCode)
                {
                    string json = await reponse.Content.ReadAsStringAsync();
                    roles = JsonConvert.DeserializeObject<List<Roles>>(json);
                }
            }
            catch (Exception ex)
            {
                string error = ex.Message.ToString();
            }
            return roles;
        }


        public async Task<IActionResult> Create()
        {
            ViewBag.Roles = await ObtenerRoles();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(
                                        Usuario usuario)
        {
            if (usuario == null)
            {
                ViewBag.Error =
                    "Los datos no pueden ser vacios";
                ViewBag.Roles = await ObtenerRoles();
                return View();
            }
            usuario.Estado = "Activo";
            string apiUrl = Url_API+"/usuario";
            var json = JsonConvert.SerializeObject(usuario);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage reponse = await _httpClient.PostAsync(apiUrl, content);

            if (reponse.IsSuccessStatusCode)
            {
                ViewBag.Exito = "Datos registrados";
                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.Error = "Error al registrar los datos";
            }
            ViewBag.Roles = await ObtenerRoles();
            return View(usuario);
        }
    }
}

