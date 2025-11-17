using SistemaVentasWebb.Interfaces;
using SistemaVentasWebb.Models;
using SistemaVentasWebb.Repositories.Interfaces;

namespace SistemaVentasWebb.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly SISTEMA_VENTASZSEntities1 _context;

        public UnitOfWork(SISTEMA_VENTASZSEntities1 context)
        {
            _context = context;
            Productos = new ProductoRepository(_context);
            Usuarios = new UsuarioRepository(_context); // Inicializamos la propiedad Usuarios
            Ventas = new VentaRepository(_context);
            Clientes = new ClienteRepository(_context); // Inicializamos la propiedad Clientes
            Roles = new RolRepository(_context); // Inicializamos la propiedad Roles
        }

        public IProductoRepository Productos { get; }
        public IUsuarioRepository Usuarios { get; }  // Propiedad para el repositorio de usuarios
        public IVentaRepository Ventas { get; }
        public IClienteRepository Clientes { get; }  // Propiedad para el repositorio de clientes
        public IRolRepository Roles { get; }  // Propiedad para el repositorio de roles

        public void Commit()
        {
            _context.SaveChanges();  // Guardamos los cambios
        }

        public void Dispose()
        {
            _context.Dispose();  // Liberamos recursos
        }
    }
}
