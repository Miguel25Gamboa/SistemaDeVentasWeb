using SistemaVentasWebb.Models;
using System.Collections.Generic;

namespace SistemaVentasWebb.Interfaces
{
    public interface IClienteService
    {
        IEnumerable<CLIENTE> ObtenerClientes();
        CLIENTE ObtenerCliente(int id);
        void CrearCliente(CLIENTE cliente);
        void ActualizarCliente(CLIENTE cliente);
        void EliminarCliente(int id);
    }
}
