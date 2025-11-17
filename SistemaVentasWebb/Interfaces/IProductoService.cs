using System.Collections.Generic;
using SistemaVentasWebb.Models;


namespace SistemaVentasWebb.Interfaces
{
    public interface IProductoService
    {
        IEnumerable<PRODUCTO> ObtenerProductos();
        PRODUCTO ObtenerProducto(int id);
        void CrearProducto(PRODUCTO producto);
        void ActualizarProducto(PRODUCTO producto);
        void EliminarProducto(int id);
    }
}
