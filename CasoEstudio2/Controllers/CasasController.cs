using CasoEstudio2.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace CasoEstudio2.Controllers
{
    public class CasasController(IHttpClientFactory _http, IConfiguration _config) : Controller
    {
        [HttpGet]
        public IActionResult Consulta()
        {
            using var client = _http.CreateClient();

            var urlApi = _config["Valores:UrlApi"] + "Casas/ConsultarCasasAPI";
            var response = client.GetAsync(urlApi).Result;

            if (response.StatusCode == HttpStatusCode.OK)
            {
                var datos = response.Content.ReadFromJsonAsync<List<CasasModel>>().Result;
                return View(datos);
            }

            throw new Exception("Error al consultar las casas");
        }

        [HttpGet]
        public IActionResult Alquiler()
        {
            CargarCasasDisponibles();
            return View();
        }

        [HttpPost]
        public IActionResult Alquiler(CasasModel model)
        {
            if (string.IsNullOrWhiteSpace(model.UsuarioAlquiler))
            {
                ViewBag.Mensaje = "Debe ingresar el usuario que alquila la casa";
                CargarCasasDisponibles();
                return View(model);
            }

            using var client = _http.CreateClient();

            var urlApi = _config["Valores:UrlApi"] + "Casas/AlquilarCasaAPI";
            var response = client.PostAsJsonAsync(urlApi, model).Result;

            if (response.StatusCode == HttpStatusCode.OK)
            {
                return RedirectToAction("Consulta", "Casas");
            }

            ViewBag.Mensaje = "No se pudo procesar el alquiler";
            CargarCasasDisponibles();
            return View(model);
        }

        private void CargarCasasDisponibles()
        {
            using var client = _http.CreateClient();

            var urlApi = _config["Valores:UrlApi"] + "Casas/ConsultarCasasDisponiblesAPI";
            var response = client.GetAsync(urlApi).Result;

            ViewBag.CasasDisponibles = response.Content.ReadFromJsonAsync<List<CasasModel>>().Result;
        }
    }
}
