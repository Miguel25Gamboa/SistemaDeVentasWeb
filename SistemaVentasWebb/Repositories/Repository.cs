using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;

namespace SistemaVentasWebb.Repositories
{
    public class Repository<T> where T : class
    {
        protected readonly SISTEMA_VENTASZSEntities1 _context;
        private readonly DbSet<T> _dbSet;

        public Repository(SISTEMA_VENTASZSEntities1 context)
        {
            _context = context;
            _dbSet = context.Set<T>(); // Establecemos el DbSet para la entidad generica T
        }

        // Obtener todos los elementos de la tabla
        public IEnumerable<T> GetAll()
        {
            return _dbSet.ToList();
        }

        // Obtener un elemento por su ID
        public T GetById(int id)
        {
            return _dbSet.Find(id);
        }

        // Insertar un nuevo elemento
        public void Add(T entity)
        {
            _dbSet.Add(entity);
        }

        // Actualizar un elemento existente
        public void Update(T entity)
        {
            _dbSet.Attach(entity);
            _context.Entry(entity).State = EntityState.Modified;
        }

        // Eliminar un elemento por su ID
        public void Delete(int id)
        {
            T entityToDelete = _dbSet.Find(id);
            _dbSet.Remove(entityToDelete);
        }

        // Guardar los cambios en la base de datos
        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
