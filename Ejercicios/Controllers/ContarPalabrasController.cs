using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Ejercicios.Models;

namespace Ejercicios.Controllers
{
    [ApiController]
    [Route("contar-palabras")]
    public class ContarPalabrasController : ControllerBase
    {
        [HttpPost]
        public IActionResult ContarPalabras([FromBody] TextoRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Texto))
                return BadRequest("El texto no puede estar vacío.");

            var palabras = request.Texto
                .Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            int cantidad = palabras.Length;

            return Ok(new { cantidad });
        }
    }

}
