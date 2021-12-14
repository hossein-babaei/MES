using MES.Application.Library.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;


namespace MES.Domain.Base.Interfaces
{
    public interface IRepository<T> where T : class
    {
        delegate bool Validation(CommandType commandType, T entity);
        IQueryable<T> Get();
        IQueryable<T> Get(Expression<Func<T, bool>> expression);
        IQueryable<T> RawSql(string sql);
        void Add(T entity);
        void AddRange(IEnumerable<T> entities);
        void Update(T entity);
        void Delete(T entity);
        void DeleteRange(IEnumerable<T> entities);
    }
}
