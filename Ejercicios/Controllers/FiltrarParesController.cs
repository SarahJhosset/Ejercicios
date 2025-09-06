using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Ejercicios.Models;

namespace Ejercicios.Controllers
{
    [ApiController]
    [Route("filtrar-pares")]
    public class FiltrarParesController : ControllerBase
    {
        [HttpPost]
        public IActionResult FiltrarNumerosPares([FromBody] NumerosRequest request)
        {
            if (request?.Numeros == null || request.Numeros.Count == 0)
                return BadRequest("La lista de números está vacía o no fue enviada.");

            var pares = request.Numeros.Where(n => n % 2 == 0).ToList();
            return Ok(pares);
        }
    }

}
