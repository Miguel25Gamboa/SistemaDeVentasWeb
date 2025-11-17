using SistemaVentasWebb.Models;
using System.Collections.Generic;
using System.Linq;
using SistemaVentasWebb.Interfaces;

namespace SistemaVentasWebb.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly SISTEMA_VENTASZSEntities1 _context;

        public ProductoRepository(SISTEMA_VENTASZSEntities1 context)
        {
            _context = context;
        }

        public IEnumerable<PRODUCTO> GetAll()
        {
            return _context.PRODUCTO.ToList();
        }

        public PRODUCTO GetById(int id)
        {
            return _context.PRODUCTO.Find(id);
        }

        public void Add(PRODUCTO producto)
        {
            _context.PRODUCTO.Add(producto);
        }

        public void Update(PRODUCTO producto)
        {
            _context.Entry(producto).State = System.Data.Entity.EntityState.Modified;
        }

        public void Delete(int id)
        {
            var producto = _context.PRODUCTO.Find(id);
            if (producto != null)
                _context.PRODUCTO.Remove(producto);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
