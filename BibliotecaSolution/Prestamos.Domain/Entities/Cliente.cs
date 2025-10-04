namespace Prestamos.Domain.Entities
{
    // Datos cruciales para la validación del préstamo
    public class Cliente
    {
        public int ClienteId { get; set; }
        public bool EstaEnListaNegra { get; set; }
        public int MaximoLibrosActivos { get; set; } = 3;
    }

    public class Ejemplar
    {
        public int EjemplarId { get; set; }
        public string Estado { get; set; } // 'Disponible', 'Prestado', 'Baja'
    }
}
