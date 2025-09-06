using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ejercicios.Controllers
{
    [ApiController]
    [Route("par-impar")]
    public class ParImparController : ControllerBase
    {
        [HttpGet("{numero:int}")]
        public IActionResult VerificarParImpar(int numero)
        {
            string resultado = (numero % 2 == 0) ? "par" : "impar";
            return Ok($"El número {numero} es {resultado}");
        }
    }
}
