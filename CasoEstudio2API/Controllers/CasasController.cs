using CasoEstudio2API.Models;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace CasoEstudio2API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CasasController(IConfiguration _config) : ControllerBase
    {
        [HttpGet("ConsultarCasasAPI")]
        public IActionResult ConsultarCasasAPI()
        {
            using var context = new SqlConnection(_config["ConnectionStrings:DefaultConnection"]);

            var response = context.Query<CasaModel>("spConsultarCasas").ToList();

            return Ok(response);
        }

        [HttpGet("ConsultarCasasDisponiblesAPI")]
        public IActionResult ConsultarCasasDisponiblesAPI()
        {
            using var context = new SqlConnection(_config["ConnectionStrings:DefaultConnection"]);

            var response = context.Query<CasaModel>("spConsultarCasasDisponibles").ToList();

            return Ok(response);
        }

        [HttpPost("AlquilarCasaAPI")]
        public IActionResult AlquilarCasaAPI(CasaModel model)
        {
            using var context = new SqlConnection(_config["ConnectionStrings:DefaultConnection"]);

            var parameters = new DynamicParameters();
            parameters.Add("@IdCasa", model.IdCasa);
            parameters.Add("@UsuarioAlquiler", model.UsuarioAlquiler);
            parameters.Add("@FechaAlquiler", DateTime.Now);

            var actualizacion = context.Execute("spAlquilarCasa", parameters);

            if (actualizacion > 0)
            {
                return Ok(actualizacion);
            }

            return BadRequest("La casa no se pudo alquilar correctamente.");
        }
    }
}
