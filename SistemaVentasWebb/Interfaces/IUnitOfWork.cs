using SistemaVentasWebb.Repositories.Interfaces;
using System;

namespace SistemaVentasWebb.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IProductoRepository Productos { get; }
        IUsuarioRepository Usuarios { get; }  // <--- Agregamos esta línea
        IVentaRepository Ventas { get; }
        IClienteRepository Clientes { get; }  // <-- Aquí agregamos la propiedad de Clientes

        IRolRepository Roles { get; }  // <--- Agregamos esta línea para el repositorio de Roles
        void Commit();  // Método para guardar cambios Commit();
    }
}
