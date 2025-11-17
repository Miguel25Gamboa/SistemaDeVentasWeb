using System.Collections.Generic;

namespace SistemaVentasWebb.Repositories.Interfaces
{
    public interface IRepository<T> where T : class
    {
        // Obtener todos los elementos de la tabla
        IEnumerable<T> GetAll();

        // Obtener un elemento por su ID
        T GetById(int id);

        // Insertar un nuevo elemento
        void Add(T entity);

        // Actualizar un elemento existente
        void Update(T entity);

        // Eliminar un elemento por su ID
        void Delete(int id);

        // Guardar los cambios en la base de datos
        void Save();
    }
}
