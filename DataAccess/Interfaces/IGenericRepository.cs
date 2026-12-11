using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        List<T> GetAll();
        T? GetById(object id);
        T? GetByIds(params object[] ids);
        int Add(T entity);
        int Update(T entity);
        int Delete(T entity);
    }
}
