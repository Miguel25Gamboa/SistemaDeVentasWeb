using SistemaVentasWebb.Models;
using SistemaVentasWebb.Repositories.Interfaces;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace SistemaVentasWebb.Repositories
{
    public class VentaRepository : IVentaRepository
    {
        private readonly SISTEMA_VENTASZSEntities1 _context;

        public VentaRepository(SISTEMA_VENTASZSEntities1 context)
        {
            _context = context;
        }

        public IEnumerable<VENTA> GetAll()
        {
            return _context.VENTA.ToList();
        }

        public VENTA GetById(int id)
        {
            return _context.VENTA.Find(id);
        }

        public void Add(VENTA venta)
        {
            _context.VENTA.Add(venta);
        }

        public void Update(VENTA venta)
        {
            _context.Entry(venta).State = EntityState.Modified;
        }

        public void Delete(int id)
        {
            var venta = _context.VENTA.Find(id);
            if (venta != null)
                _context.VENTA.Remove(venta);
        }
    }
}
