using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Ejercicios.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BuscarController : ControllerBase
    {
        private static readonly List<string> ListaFrutas = new List<string>
        {
            "Manzana",
            "Banana",
            "Naranja",
            "Mango",
            "Fresa"
        };

        [HttpGet("{item}")]
        public IActionResult BuscarItem(string item)
        {
            bool existe = ListaFrutas.Contains(item, System.StringComparer.OrdinalIgnoreCase);

            if (existe)
                return Ok($"El elemento '{item}' existe en la lista.");
            else
                return NotFound($"El elemento '{item}' no se encontró.");
        }
    }

}
