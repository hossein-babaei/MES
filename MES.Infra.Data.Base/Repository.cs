using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Base.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace MES.Infra.Data.Base
{
    public class Repository<T> : IRepository<T> where T : class
    {


        protected readonly DbFactory _dbFactory;
        private DbSet<T> _dbSet;

        private delegate List<PresentationNotifierModel> Validation(CommandType commandType, T entity);
        protected IRepository<T>.Validation _validation;

        protected DbSet<T> DbSet
        {
            get => _dbSet ?? (_dbSet = _dbFactory.DbContext.Set<T>());
        }

        public Repository(DbFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public virtual IQueryable<T> Get()
        {
            return DbSet.AsQueryable();
        }

        public virtual IQueryable<T> Get(Expression<Func<T, bool>> expression)
        {
            return DbSet.Where(expression);
        }

        public virtual IQueryable<T> RawSql(string sql)
        {
            return DbSet.FromSqlRaw(sql);
        }

        public virtual List<PresentationNotifierModel> Add(T entity)
        {
            List<PresentationNotifierModel> presentationNotifierModelList = new();

            presentationNotifierModelList = _validation.Invoke(CommandType.Insert, entity);
            if (!presentationNotifierModelList.Any())
                DbSet.Add(entity);

            return presentationNotifierModelList;
        }

        public virtual List<PresentationNotifierModel> Update(T entity)
        {
            List<PresentationNotifierModel> presentationNotifierModelList = new();

            PropertyInfo[] props = typeof(T).GetProperties();
            foreach (PropertyInfo prop in props)
            {
                object[] attrs = prop.GetCustomAttributes(true);
                foreach (object attr in attrs)
                {

                }
            }

            presentationNotifierModelList = _validation.Invoke(CommandType.Update, entity);
            
            if (!presentationNotifierModelList.Any())
                DbSet.Update(entity);

            return presentationNotifierModelList;
        }

        public virtual List<PresentationNotifierModel> Delete(T entity)
        {
            List<PresentationNotifierModel> presentationNotifierModelList = new();

                       presentationNotifierModelList = _validation.Invoke(CommandType.Delete, entity);

            if(!presentationNotifierModelList.Any())
                DbSet.Remove(entity);

            return presentationNotifierModelList;
        }

        public virtual List<PresentationNotifierModel> DeleteRange(IEnumerable<T> entities)
        {
            List<PresentationNotifierModel> presentationNotifierModelList = new();

            foreach (var entity in entities)
                presentationNotifierModelList.AddRange(_validation.Invoke(CommandType.Delete, entity));

            if (!presentationNotifierModelList.Any())
                DbSet.RemoveRange(entities);

            return presentationNotifierModelList;
        }

        public virtual List<PresentationNotifierModel> AddRange(IEnumerable<T> entities)
        {
            List<PresentationNotifierModel> presentationNotifierModelList = new();

            foreach (var entity in entities)
                presentationNotifierModelList.AddRange(_validation.Invoke(CommandType.Insert, entity));

            if (!presentationNotifierModelList.Any())
                DbSet.AddRange(entities);

            return presentationNotifierModelList;
        }
    }
}
