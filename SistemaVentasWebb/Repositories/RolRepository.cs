using SistemaVentasWebb.Models;
using SistemaVentasWebb.Repositories.Interfaces;

namespace SistemaVentasWebb.Repositories
{
    public class RolRepository : Repository<ROL>, IRolRepository
    {
        public RolRepository(SISTEMA_VENTASZSEntities1 context) : base(context)
        {
        }
    }
}
