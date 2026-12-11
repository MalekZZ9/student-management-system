using DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {

        private readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public List<T> GetAll()
        {
            return _dbSet.ToList();
        }

        public T? GetById(object id)
        {
            return _dbSet.Find(id);
        }

        public T? GetByIds(params object[] ids)
        {
            return _dbSet.Find(ids);
        }

        public int Add(T entity)
        {
            _dbSet.Add(entity);
            return _context.SaveChanges();
        }

        public int Update(T entity)
        {
            _dbSet.Update(entity);
            return _context.SaveChanges();
        }

        public int Delete(T entity)
        {
            _dbSet.Remove(entity);
            return _context.SaveChanges();
        }

    }
}
