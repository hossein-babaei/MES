using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces;
using MES.Domain.Base.Interfaces;
using MES.Domain.Commands.System.SystemTranslate;
using MES.Domain.Core.Bus;
using MES.Domain.Core.Commands;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using X.PagedList;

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

    public class Service<DataModel, ViewModel, CreateCommand, EditCommand> : IService<DataModel, ViewModel, CreateCommand, EditCommand>
                                                                                                                                        where DataModel : class
                                                                                                                                        where ViewModel : class
                                                                                                                                        where CreateCommand : Command
                                                                                                                                        where EditCommand : Command
                                                                                {

        private readonly IMediatorHandler _bus;
        private readonly IMapper _autoMapper;
        private readonly IRepository<DataModel> _repository;
        private readonly Command _createCommand;
        private readonly Command _editCommand;


        public Service(IRepository<DataModel> repository, IMediatorHandler bus, IMapper autoMapper, CreateCommand createCommand, EditCommand editCommand)
        {
            _repository = repository;
            _bus = bus;
            _autoMapper = autoMapper;
            _createCommand = createCommand;
            _editCommand = editCommand;
        }

        public Task Create(ViewModel item)
        {
            return _bus.SendCommand((Command)_autoMapper.Map(item, item.GetType(), _createCommand.GetType()));
        }

        public Task Delete(ViewModel item)
        {
            throw new NotImplementedException();
        }

        public Task Delete(long id)
        {
            throw new NotImplementedException();
        }

        public Task Delete(string rowId)
        {
            throw new NotImplementedException();
        }

        public Task Edit(ViewModel item)
        {
            return _bus.SendCommand((Command)_autoMapper.Map(item, item.GetType(), _editCommand.GetType()));
        }

        public async Task<ViewModel> Find(long id)
        {
            return await _repository.Get().AsNoTracking().ProjectTo<ViewModel>(_autoMapper.ConfigurationProvider).Where($"Id = {id}").FirstOrDefaultAsync();
        }

        public async Task<ViewModel> Find(string rowId)
        {
            return await _repository.Get().AsNoTracking().ProjectTo<ViewModel>(_autoMapper.ConfigurationProvider).Where($"RowId = {rowId}").FirstOrDefaultAsync();
        }

        public async Task<List<ViewModel>> Get()
        {
            return await _repository.Get().AsNoTracking().ProjectTo<ViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<IPagedList<ViewModel>> Get(int pageNumber, int pageSize)
        {
            return await _repository.Get().AsNoTracking().ProjectTo<ViewModel>(_autoMapper.ConfigurationProvider).ToPagedListAsync(pageNumber, pageSize);
        }
    }
}
