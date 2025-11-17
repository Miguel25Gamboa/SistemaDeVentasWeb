using SistemaVentasWebb.Models;
using System.Collections.Generic;

namespace SistemaVentasWebb.Interfaces
{
    public interface IRolService
    {
        IEnumerable<ROL> ObtenerRoles();  // Método para obtener todos los roles
    }
}
