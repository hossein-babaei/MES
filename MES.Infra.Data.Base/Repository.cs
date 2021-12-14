using MES.Application.Library.Enums;
using MES.Domain.Base.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace MES.Infra.Data.Base
{
    public class Repository<T> : IRepository<T> where T : class
    {


        protected readonly DbFactory _dbFactory;
        private DbSet<T> _dbSet;

        private delegate bool Validation(CommandType commandType, T entity);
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

        public virtual void Add(T entity)
        {
            if (_validation.Invoke(CommandType.Insert, entity))
                DbSet.Add(entity);
        }

        public virtual void Update(T entity)
        {
            if (_validation.Invoke(CommandType.Update, entity))
                DbSet.Update(entity);
        }

        public virtual void Delete(T entity)
        {
            if (_validation.Invoke(CommandType.Delete, entity))
                DbSet.Remove(entity);
        }

        public virtual void DeleteRange(IEnumerable<T> entities)
        {
            foreach (var entity in entities)
                if (!_validation.Invoke(CommandType.Delete, entity))
                    return;

            DbSet.RemoveRange(entities);
        }

        public virtual void AddRange(IEnumerable<T> entities)
        {
            foreach (var entity in entities)
                if (!_validation.Invoke(CommandType.Insert, entity))
                    return;

            DbSet.AddRange(entities);
        }
    }
}
