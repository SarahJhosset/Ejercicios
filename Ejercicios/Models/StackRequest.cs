namespace Ejercicios.Models
{
    public class StackRequest
    {
        public string Operacion { get; set; } // "push" o "pop"
        public string Valor { get; set; }     // Solo se usa en "push"
    }
}