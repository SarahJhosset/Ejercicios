using Microsoft.AspNetCore.Mvc;

namespace Ejercicios.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SaludoController : ControllerBase
    {
        [HttpGet("{nombre}")]
        public IActionResult SaludarPorNombre(string nombre)
        {
            return Ok($"Hola, {nombre}");
        }
    }

}