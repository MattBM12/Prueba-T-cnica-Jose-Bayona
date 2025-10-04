using System;
using System.Collections.Generic;

namespace Prestamos.Application.DTOs
{
    /// <summary>
    /// DTO de entrada para registrar un nuevo préstamo.
    /// </summary>
    public class RegistroPrestamoDto
    {
        public int IdCliente { get; set; }
        public int IdUsuarioRegistro { get; set; }
        public List<int> IdsEjemplares { get; set; } 
        public int DiasPrestamo { get; set; }
    }

    /// <summary>
    /// DTO de respuesta en caso de éxito.
    /// </summary>
    public class PrestamoRegistradoResponseDto
    {
        public int IdTransaccion { get; set; }
        public List<PrestamoDetalleResponseDto> Detalles { get; set; }
    }
    
    public class PrestamoDetalleResponseDto
    {
        public int EjemplarId { get; set; }
        public DateTime FechaDevolucionEsperada { get; set; }
    }
}
