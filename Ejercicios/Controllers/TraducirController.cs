using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;


namespace Ejercicios.Controllers
{
    [ApiController]
    [Route("traducir")]
    public class TraducirController : ControllerBase
    {
        private static readonly Dictionary<string, string> Diccionario = new Dictionary<string, string>
        {
            { "hello", "hola" },
            { "world", "mundo" },
            { "apple", "manzana" },
            { "dog", "perro" },
            { "cat", "gato" }
        };

        [HttpGet("{palabra}")]
        public IActionResult TraducirPalabra(string palabra)
        {
            if (Diccionario.TryGetValue(palabra.ToLower(), out string traduccion))
            {
                return Ok($"La traducción de '{palabra}' es '{traduccion}'.");
            }
            else
            {
                return NotFound($"No se encontró traducción para '{palabra}'.");
            }
        }
    }

}
