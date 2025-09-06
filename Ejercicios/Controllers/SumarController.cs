using Microsoft.AspNetCore.Mvc;

namespace TuProyecto.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SumarController : ControllerBase
    {
        [HttpGet("{a:int}/{b:int}")]
        public IActionResult SumarDosNumeros(int a, int b)
        {
            int resultado = a + b;
            return Ok($"La suma de {a} + {b} es {resultado}");
        }
    }
}