using System.Collections.Generic;
using SistemaVentasWebb.Models;

namespace SistemaVentasWebb.Interfaces
{
    public interface IProductoRepository
    {
        IEnumerable<PRODUCTO> GetAll();
        PRODUCTO GetById(int id);
        void Add(PRODUCTO producto);
        void Update(PRODUCTO producto);
        void Delete(int id);
        void Save();
    }
}
