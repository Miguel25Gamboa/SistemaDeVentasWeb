using SistemaVentasWebb.Interfaces;
using SistemaVentasWebb.Models;
using SistemaVentasWebb.Repositories.Interfaces;
using System.Collections.Generic;

namespace SistemaVentasWebb.Services
{
    public class VentaService : IVentaService
    {
        private readonly IUnitOfWork _unitOfWork;

        public VentaService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<VENTA> ObtenerVentas()
        {
            // Obtiene todas las ventas del repositorio
            return _unitOfWork.Ventas.GetAll();
        }

        public VENTA ObtenerVenta(int id)
        {
            // Obtiene una venta específica por ID
            return _unitOfWork.Ventas.GetById(id);
        }

        public void CrearVenta(VENTA venta)
        {
            // Crea una nueva venta y guarda los cambios en la base de datos
            _unitOfWork.Ventas.Add(venta);
            _unitOfWork.Commit();
        }

        public void ActualizarVenta(VENTA venta)
        {
            // Actualiza una venta existente y guarda los cambios
            _unitOfWork.Ventas.Update(venta);
            _unitOfWork.Commit();
        }

        public void EliminarVenta(int id)
        {
            // Elimina una venta y guarda los cambios
            _unitOfWork.Ventas.Delete(id);
            _unitOfWork.Commit();
        }
    }
}
