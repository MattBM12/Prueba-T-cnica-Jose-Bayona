using System;
using System.Collections.Generic;
using System.Linq;
using Prestamos.Domain.Entities;
using Prestamos.Domain.Interfaces;
using Prestamos.Application.DTOs;

namespace Prestamos.Application.Services
{
    // Implementación del puerto de entrada IPrestamoService
    public class PrestamoService : IPrestamoService
    {
        // SIMULACIÓN DE DATOS DE BASE DE DATOS EN MEMORIA (DEBERÍA ESTAR EN INFRASTRUCTURE)
        // Se deja aquí temporalmente para mantener el código autocontenido.
        private List<Cliente> _clientes = new List<Cliente>
        {
            new Cliente { ClienteId = 1, EstaEnListaNegra = false }, 
            new Cliente { ClienteId = 2, EstaEnListaNegra = false }, 
            new Cliente { ClienteId = 99, EstaEnListaNegra = true }
        };

        private List<Ejemplar> _ejemplares = new List<Ejemplar>
        {
            new Ejemplar { EjemplarId = 1, Estado = "Disponible" },
            new Ejemplar { EjemplarId = 2, Estado = "Prestado" }, 
            new Ejemplar { EjemplarId = 3, Estado = "Disponible" },
            new Ejemplar { EjemplarId = 4, Estado = "Prestado" }, 
            new Ejemplar { EjemplarId = 100, Estado = "Disponible" }
        };

        private int SimularContadorPrestamosActivos(int clienteId)
        {
            if (clienteId == 1) return 1;
            return 0;
        }

        public PrestamoRegistradoResponseDto RegistrarPrestamo(RegistroPrestamoDto dto)
        {
            var cliente = _clientes.FirstOrDefault(c => c.ClienteId == dto.IdCliente);
            if (cliente == null)
            {
                throw new Exception("Cliente no encontrado.");
            }

            // 1. VALIDACIÓN: Lista Negra (Regla A)
            if (cliente.EstaEnListaNegra)
            {
                throw new Exception("El cliente está en lista negra y no puede realizar préstamos.");
            }

            // 2. VALIDACIÓN: Límite de libros (Regla B)
            int prestamosActivos = SimularContadorPrestamosActivos(dto.IdCliente);
            if (prestamosActivos + dto.IdsEjemplares.Count > cliente.MaximoLibrosActivos)
            {
                throw new Exception($"Se excede el límite de {cliente.MaximoLibrosActivos} libros activos por cliente.");
            }

            var detallesRespuesta = new List<PrestamoDetalleResponseDto>();
            
            foreach (var ejemplarId in dto.IdsEjemplares)
            {
                var ejemplar = _ejemplares.FirstOrDefault(e => e.EjemplarId == ejemplarId);

                // 3. VALIDACIÓN: Disponibilidad del ejemplar (Regla C)
                if (ejemplar == null || ejemplar.Estado != "Disponible")
                {
                    throw new Exception($"El ejemplar con ID {ejemplarId} no está disponible o no existe.");
                }
                
                // --- Lógica de registro (simulada) ---
                ejemplar.Estado = "Prestado"; 
                var fechaDevolucionEsperada = DateTime.Today.AddDays(dto.DiasPrestamo);
                
                detallesRespuesta.Add(new PrestamoDetalleResponseDto 
                { 
                    EjemplarId = ejemplarId, 
                    FechaDevolucionEsperada = fechaDevolucionEsperada 
                });
            }

            // 4. SIMULACIÓN DE REGISTRO DE TRANSACCIÓN
            return new PrestamoRegistradoResponseDto
            {
                IdTransaccion = new Random().Next(200, 999),
                Detalles = detallesRespuesta
            };
        }
    }
}
