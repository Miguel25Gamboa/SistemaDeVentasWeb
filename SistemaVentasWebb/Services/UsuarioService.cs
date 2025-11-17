using SistemaVentasWebb.Interfaces;
using SistemaVentasWebb.Models;
using SistemaVentasWebb.Repositories.Interfaces;
using System.Collections.Generic;
using SistemaVentasWebb.Repositories;

namespace SistemaVentasWebb.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUnitOfWork _unitOfWork;

        public UsuarioService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<USUARIO> ObtenerUsuarios()
        {
            return _unitOfWork.Usuarios.GetAll();
        }

        public USUARIO ObtenerUsuario(int id)
        {
            return _unitOfWork.Usuarios.GetById(id);
        }

        public void CrearUsuario(USUARIO usuario)
        {
            _unitOfWork.Usuarios.Add(usuario);
            _unitOfWork.Commit();
        }

        public void ActualizarUsuario(USUARIO usuario)
        {
            _unitOfWork.Usuarios.Update(usuario);
            _unitOfWork.Commit();
        }

        public void EliminarUsuario(int id)
        {
            _unitOfWork.Usuarios.Delete(id);
            _unitOfWork.Commit();
        }
    }
}
