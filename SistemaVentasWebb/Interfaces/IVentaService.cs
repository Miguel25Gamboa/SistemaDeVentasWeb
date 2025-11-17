using SistemaVentasWebb.Models;
using System.Collections.Generic;

namespace SistemaVentasWebb.Interfaces
{
    public interface IVentaService
    {
        IEnumerable<VENTA> ObtenerVentas();         // Obtener todas las ventas
        VENTA ObtenerVenta(int id);                 // Obtener una venta por ID
        void CrearVenta(VENTA venta);               // Crear una nueva venta
        void ActualizarVenta(VENTA venta);          // Actualizar una venta existente
        void EliminarVenta(int id);                 // Eliminar una venta
    }
}
