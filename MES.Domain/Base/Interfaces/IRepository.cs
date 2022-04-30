using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;


namespace MES.Domain.Base.Interfaces
{
    public interface IRepository<T> where T : class
    {
        delegate List<PresentationNotifierModel> Validation(CommandType commandType, T entity);
        IQueryable<T> Get();
        IQueryable<T> Get(Expression<Func<T, bool>> expression);
        IQueryable<T> RawSql(string sql);
        List<PresentationNotifierModel> Add(T entity);
        List<PresentationNotifierModel> AddRange(IEnumerable<T> entities);
        List<PresentationNotifierModel> Update(T entity);
        List<PresentationNotifierModel> Delete(T entity);
        List<PresentationNotifierModel> DeleteRange(IEnumerable<T> entities);
    }
}
