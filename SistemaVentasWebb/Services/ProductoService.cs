using SistemaVentasWebb.Interfaces;
using SistemaVentasWebb.Models;
using System.Collections.Generic;

namespace SistemaVentasWebb.Services
{
    public class ProductoService : IProductoService
    {
        private readonly IProductoRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public ProductoService(IProductoRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<PRODUCTO> ObtenerProductos()
        {
            return _repository.GetAll();
        }

        public PRODUCTO ObtenerProducto(int id)
        {
            return _repository.GetById(id);
        }

        public void CrearProducto(PRODUCTO producto)
        {
            _repository.Add(producto);
            _unitOfWork.Commit();
        }

        public void ActualizarProducto(PRODUCTO producto)
        {
            _repository.Update(producto);
            _unitOfWork.Commit();
        }

        public void EliminarProducto(int id)
        {
            _repository.Delete(id);
            _unitOfWork.Commit();
        }
    }
}
