using System;
using Prestamos.Application.DTOs; // El DTO es un contrato de la aplicación

namespace Prestamos.Domain.Interfaces
{
    // Definición del puerto de entrada (Input Port) para la lógica de negocio
    public interface IPrestamoService
    {
        PrestamoRegistradoResponseDto RegistrarPrestamo(RegistroPrestamoDto dto);
    }
}
