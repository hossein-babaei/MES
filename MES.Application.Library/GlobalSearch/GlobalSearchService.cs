using MES.Application.Library.Enums;
using MES.Application.Library.Models;
using MES.Application.Library.StaticContents;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using X.PagedList;

namespace MES.Application.Library.GlobalSearch
{
    public class GlobalSearchService : IGlobalSearchService
    {
        private readonly IDistributedCache _distributedCache;

        public GlobalSearchService(IDistributedCache distributedCache)
        {
            _distributedCache = distributedCache;
        }

        public PagedListRequestModel ProccessRequest(PagedListRequestModel request, string defaultSortColumn, string defaultSortType)
        {
            request.PageNumber ??= 1;
            request.PageSize ??= PagedListDefaults.GetPageSize();
            request.SortBy = string.IsNullOrWhiteSpace(request.SortBy) || request.SortBy.Equals("reset") ? defaultSortColumn : request.SortBy;
            request.SortType = string.IsNullOrWhiteSpace(request.SortType) ? defaultSortType : request.SortType;

            return request;
        }

        public Expression<Func<Model, bool>> MakeExpression<Model>(PagedListRequestModel requestModel, string defaultSortColumn, string defaultSortType)
        {
            requestModel = ProccessRequest(requestModel, defaultSortColumn, defaultSortType);
            ParameterExpression parameterExpression = Expression.Parameter(typeof(Model), typeof(Model).Name);

            string systemModelCache = _distributedCache.GetString(DistributedCacheIds.SystemModels.ToString());
            var systemModels = JsonConvert.DeserializeObject<List<SystemModelWithPropetiesForCacheModel>>(systemModelCache);
            Expression result = Expression.Equal(Expression.Constant("1"), Expression.Constant("1"));

            if (!string.IsNullOrWhiteSpace(requestModel.Input))
                result = CreateExpressionTree<Model>(systemModels, JsonConvert.DeserializeObject<ContainerNodeModel>(requestModel.Input), parameterExpression);

            return Expression.Lambda<Func<Model, bool>>(result, parameterExpression);
        }

        private Expression CreateExpressionTree<Model>(List<SystemModelWithPropetiesForCacheModel> systemModels, ContainerNodeModel searchInputModel, ParameterExpression parameterExpression)
        {
            Expression result = null;
            Expression itemResult = null;


            var @operator = ExpressionOperatorComparer.Contains;
            var AndOrCondition = searchInputModel.Glue;

            foreach (var searchItemModel in searchInputModel.Items)
            {
                @operator = SetOperator(@operator, searchItemModel);

                if (searchItemModel.RelationType == SystemModelPropertyRelationType.Many)
                    itemResult = ExpressionBuilder.ExpressionBuilder.BuildPredicate<Model>(systemModels, parameterExpression, searchItemModel.Status, @operator, searchItemModel.Keyword, searchItemModel.RelationType, searchItemModel.ColumnType, false, searchItemModel.Column, "Id");
                else
                    itemResult = ExpressionBuilder.ExpressionBuilder.BuildPredicate<Model>(systemModels, parameterExpression, searchItemModel.Status, @operator, searchItemModel.Keyword, searchItemModel.RelationType, searchItemModel.ColumnType, false, searchItemModel.Column);

                if (AndOrCondition.Equals(String.Empty))
                    return itemResult;

                else if (AndOrCondition.ToLower().Equals("and"))
                    result = result is null ? itemResult : Expression.And(result, itemResult);

                else if (AndOrCondition.ToLower().Equals("or"))
                    result = result is null ? itemResult : Expression.Or(result, itemResult);
            }

            foreach (var searchContainerModel in searchInputModel.Containers)
            {
                itemResult = CreateExpressionTree<Model>(systemModels, searchContainerModel, parameterExpression);

                if (AndOrCondition.ToLower().Equals("and"))
                    result = result is null ? itemResult : Expression.And(result, itemResult);

                else if (AndOrCondition.ToLower().Equals("or"))
                    result = result is null ? itemResult : Expression.Or(result, itemResult);
            }

            return result;
        }

        private static ExpressionOperatorComparer SetOperator(ExpressionOperatorComparer @operator, ItemsModel searchItemModel)
        {
            switch (searchItemModel.Operator)
            {
                case "%a%":
                    @operator = ExpressionOperatorComparer.Contains;
                    break;
                case "a%":
                    @operator = ExpressionOperatorComparer.StartsWith;
                    break;
                case "%a":
                    @operator = ExpressionOperatorComparer.EndsWith;
                    break;
                case "eq":
                case "=":
                    @operator = ExpressionOperatorComparer.Equals;
                    break;
                case ">":
                    @operator = ExpressionOperatorComparer.GreaterThan;
                    break;
                case "<":
                    @operator = ExpressionOperatorComparer.LessThan;
                    break;
                case ">eq":
                    @operator = ExpressionOperatorComparer.GreaterThanOrEqual;
                    break;
                case "<eq":
                    @operator = ExpressionOperatorComparer.LessThanOrEqual;
                    break;
                case null:
                    @operator = ExpressionOperatorComparer.IsNullOrWhiteSpace;
                    break;
                default:
                    break;
            }

            return @operator;
        }
    }
}
