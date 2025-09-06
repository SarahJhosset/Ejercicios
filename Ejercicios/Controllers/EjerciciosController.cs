using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ejercicios.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EjerciciosController : ControllerBase
    {
        [HttpGet("{nombre}")]
        public IActionResult ObtenerSaludo(string nombre)
        {
            return Ok($"Hola {nombre}");
        }
    }


}
