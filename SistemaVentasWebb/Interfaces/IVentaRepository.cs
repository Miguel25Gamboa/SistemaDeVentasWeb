using SistemaVentasWebb.Models;
using System.Collections.Generic;

namespace SistemaVentasWebb.Repositories.Interfaces
{
    public interface IVentaRepository
    {
        IEnumerable<VENTA> GetAll();
        VENTA GetById(int id);
        void Add(VENTA venta);
        void Update(VENTA venta);
        void Delete(int id);
    }
}
