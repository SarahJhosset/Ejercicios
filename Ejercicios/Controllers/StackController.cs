using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Ejercicios.Models;

namespace Ejercicios.Controllers
{
    [ApiController]
    [Route("stack")]
    public class StackController : ControllerBase
    {
        private static Stack<string> _stack = new Stack<string>();

        [HttpPost]
        public IActionResult OperarStack([FromBody] StackRequest request)
        {
            if (request.Operacion.ToLower() == "push")
            {
                _stack.Push(request.Valor);
                return Ok($"Elemento '{request.Valor}' agregado al stack.");
            }
            else if (request.Operacion.ToLower() == "pop")
            {
                if (_stack.Count == 0)
                    return BadRequest("El stack está vacío.");

                var valor = _stack.Pop();
                return Ok($"Elemento '{valor}' eliminado del stack.");
            }
            else
            {
                return BadRequest("Operación no válida. Usa 'push' o 'pop'.");
            }
        }
    }
}