using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Base.Interfaces;
using MES.Domain.Core.Bus;
using MES.Domain.Core.Commands;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;
using X.PagedList;
using ComponentModel = System.ComponentModel;

namespace MES.Application.Services
{
    public static class Extension
    {
        public static IQueryable<T> Where<T>(this IQueryable<T> source, string predicate, params object[] values)
        {
            return (IQueryable<T>)Where((IQueryable)source, predicate, values);
        }

        public static IQueryable Where(this IQueryable source, string predicate, params object[] values)
        {
            if (source == null) throw new ArgumentNullException("source");
            if (predicate == null) throw new ArgumentNullException("predicate");
            LambdaExpression lambda = DynamicExpressionParser.ParseLambda(source.ElementType, typeof(bool), predicate, values);
            return source.Provider.CreateQuery(
                Expression.Call(
                    typeof(Queryable), "Where",
                    new Type[] { source.ElementType },
                    source.Expression, Expression.Quote(lambda)));
        }
    }

    public class Service<DataModel, ViewModel, CreateCommand, EditCommand, DeleteCommand> : IService<DataModel, ViewModel, CreateCommand, EditCommand, DeleteCommand>
                                                                                                                                        where DataModel : class
                                                                                                                                        where ViewModel : class
                                                                                                                                        where CreateCommand : Command
                                                                                                                                        where EditCommand : Command
                                                                                                                                        where DeleteCommand : Command
    {
        private readonly IMediatorHandler _bus;
        private readonly IMapper _autoMapper;
        private readonly IRepository<DataModel> _repository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly Command _createCommand;
        private readonly Command _editCommand;
        private readonly Command _deleteCommand;

        private readonly IMemoryCache _memoryCache;

        public Service(IMemoryCache memoryCache, IHttpContextAccessor httpContextAccessor, IRepository<DataModel> repository, IMediatorHandler bus, IMapper autoMapper, CreateCommand createCommand, EditCommand editCommand, DeleteCommand deleteCommand)
        {
            _repository = repository;
            _bus = bus;
            _autoMapper = autoMapper;
            _createCommand = createCommand;
            _editCommand = editCommand;
            _deleteCommand = deleteCommand;
            _httpContextAccessor = httpContextAccessor;
            _memoryCache = memoryCache;
        }

        public async Task<ViewModel> Find(long id)
        {
            return await _repository.Get().AsNoTracking().Where($"Id = {id}").ProjectTo<ViewModel>(_autoMapper.ConfigurationProvider).FirstOrDefaultAsync();
        }

        public async Task<ViewModel> Find(string rowId)
        {
            return await _repository.Get().AsNoTracking().Where($"RowId = \"{rowId}\"").ProjectTo<ViewModel>(_autoMapper.ConfigurationProvider).FirstOrDefaultAsync();
        }

        public async Task<List<ViewModel>> Get()
        {
            return await _repository.Get().AsNoTracking().ProjectTo<ViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<IPagedList<ViewModel>> Get(int pageNumber, int pageSize)
        {
            return await _repository.Get().AsNoTracking().ProjectTo<ViewModel>(_autoMapper.ConfigurationProvider).ToPagedListAsync(pageNumber, pageSize);
        }

        public async Task<List<PresentationNotifierModel>> Create(ViewModel item)
        {
            return await _bus.SendCommand((Command)_autoMapper.Map(item, item.GetType(), _createCommand.GetType()));
        }

        public async Task<List<PresentationNotifierModel>> Update(ViewModel item)
        {
            dynamic dynamicItem = (dynamic)item;
            var id = dynamicItem.Id;

            var memoryCacheData = _memoryCache.Get<ViewModel>($"{_httpContextAccessor.HttpContext.User.Identity.Name}-{item.GetType().Name}-{id}");

            PropertyInfo[] props = typeof(ViewModel).GetProperties();
            foreach (PropertyInfo prop in props)
            {
                var attrs = prop.GetCustomAttributes(true);
                foreach (var attr in attrs)
                {
                    if (attr is ComponentModel.DataAnnotations.DisplayAttribute)
                    {

                    }
                }
                //if (readOnly)
                prop.SetValue(item, typeof(ViewModel).GetProperty(prop.Name).GetValue(memoryCacheData));
            }

            return await _bus.SendCommand((Command)_autoMapper.Map(item, item.GetType(), _editCommand.GetType()));
        }

        //public async Task<List<PresentationNotifierModel>> UpdateRange(IEnumerable<ViewModel> list)
        //{
        //    List<PresentationNotifierModel> messages = new();

        //    foreach (var item in list)
        //        messages.AddRange(await _bus.SendCommand((Command)_autoMapper.Map(item, item.GetType(), _editCommand.GetType())));

        //    return messages;
        //}

        public async Task<List<PresentationNotifierModel>> Delete(ViewModel item)
        {
            return await _bus.SendCommand((Command)_autoMapper.Map(item, item.GetType(), _deleteCommand.GetType()));
        }

        //public async Task<List<PresentationNotifierModel>> DeleteRange(IEnumerable<ViewModel> list)
        //{
        //    List<PresentationNotifierModel> messages = new();

        //    foreach (var item in list)
        //        messages.AddRange(await _bus.SendCommand((Command)_autoMapper.Map(item, item.GetType(), _deleteCommand.GetType())));

        //    return messages;
        //}

        public async Task<List<PresentationNotifierModel>> Delete(long id)
        {
            var item = await _repository.Get().AsNoTracking().Where($"Id = {id}").ProjectTo<ViewModel>(_autoMapper.ConfigurationProvider).FirstOrDefaultAsync();
            return await _bus.SendCommand((Command)_autoMapper.Map(item, item.GetType(), _deleteCommand.GetType()));
        }

        public async Task<List<PresentationNotifierModel>> Delete(string rowId)
        {
            var item = await _repository.Get().AsNoTracking().Where($"RowId = \"{rowId}\"").ProjectTo<ViewModel>(_autoMapper.ConfigurationProvider).FirstOrDefaultAsync();
            return await _bus.SendCommand((Command)_autoMapper.Map(item, item.GetType(), _deleteCommand.GetType()));
        }

        public async Task<ViewModel> GetRaw(string rawSql)
        {
            return await _repository.RawSql(rawSql).AsNoTracking().ProjectTo<ViewModel>(_autoMapper.ConfigurationProvider).FirstOrDefaultAsync();
        }

        public async Task<List<ViewModel>> GetRawList(string rawSql)
        {
            return await _repository.RawSql(rawSql).AsNoTracking().ProjectTo<ViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }
    }
}
