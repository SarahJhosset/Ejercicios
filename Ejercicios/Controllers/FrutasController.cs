using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ejercicios.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class FrutasController : ControllerBase
    {
        [HttpGet]
        public IActionResult ObtenerFrutas()
        {
            var frutas = new string[]
            {
                "Manzana",
                "Banana",
                "Naranja",
                "Mango",
                "Fresa"
            };

            return Ok(frutas);
        }
    }

}
