using SistemaVentasWebb.Interfaces;
using SistemaVentasWebb.Models;
using SistemaVentasWebb.Repositories.Interfaces;
using System.Collections.Generic;

namespace SistemaVentasWebb.Services
{
    public class RolService : IRolService
    {
        private readonly IUnitOfWork _unitOfWork;

        public RolService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<ROL> ObtenerRoles()
        {
            return _unitOfWork.Roles.GetAll();  // Obtener todos los roles desde el repositorio
        }
    }
}
