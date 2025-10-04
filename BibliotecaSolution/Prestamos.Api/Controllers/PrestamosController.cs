using System;
using Microsoft.AspNetCore.Mvc;
using Prestamos.Application.DTOs;
using Prestamos.Domain.Interfaces; // Usamos la Interfaz del Dominio

namespace Prestamos.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // Ruta: /api/prestamos
    public class PrestamosController : ControllerBase
    {
        private readonly IPrestamoService _prestamoService; // Inyección de la Interfaz

        // Inyección de dependencia (DI) a través del constructor
        public PrestamosController(IPrestamoService prestamoService)
        {
            _prestamoService = prestamoService;
        }

        /// <summary>
        /// Endpoint para el registro de préstamos (POST /api/prestamos).
        /// </summary>
        [HttpPost]
        public IActionResult RegistrarPrestamo([FromBody] RegistroPrestamoDto dto)
        {
            if (!ModelState.IsValid || dto == null || dto.IdsEjemplares == null || dto.IdsEjemplares.Count == 0)
            {
                return BadRequest(new { Error = "Los datos del préstamo son inválidos o faltan ejemplares." });
            }

            try
            {
                // Llamada al caso de uso a través del puerto (IPrestamoService)
                var result = _prestamoService.RegistrarPrestamo(dto);

                // Retorna 201 Created
                return CreatedAtAction(nameof(RegistrarPrestamo), result);
            }
            catch (Exception ex)
            {
                // Manejo de excepciones de validación de negocio
                return BadRequest(new { Error = ex.Message });
            }
        }
    }
}
