using SistemaVentasWebb.Interfaces;
using SistemaVentasWebb.Models;
using SistemaVentasWebb.Repositories.Interfaces;
using System.Collections.Generic;

namespace SistemaVentasWebb.Services
{
    public class ClienteService : IClienteService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ClienteService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<CLIENTE> ObtenerClientes()
        {
            return _unitOfWork.Clientes.GetAll();
        }

        public CLIENTE ObtenerCliente(int id)
        {
            return _unitOfWork.Clientes.GetById(id);
        }

        public void CrearCliente(CLIENTE cliente)
        {
            _unitOfWork.Clientes.Add(cliente);
            _unitOfWork.Commit();
        }

        public void ActualizarCliente(CLIENTE cliente)
        {
            _unitOfWork.Clientes.Update(cliente);
            _unitOfWork.Commit();
        }

        public void EliminarCliente(int id)
        {
            _unitOfWork.Clientes.Delete(id);
            _unitOfWork.Commit();
        }
    }
}
