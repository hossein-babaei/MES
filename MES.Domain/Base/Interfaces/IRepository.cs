using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace MES.Domain.Base.Interfaces
{
    public interface IRepository<T> where T : class
    {
        delegate bool Validation();
        IQueryable<T> Get();
        IQueryable<T> Get(Expression<Func<T, bool>> expression);
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
    }
}
