using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using MES.Application.Library.Enums;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;

namespace MES.Application.Library.ExpressionBuilder
{
    public class ExpressionBuilder
    {

        public static Expression BuildPredicate<Model>(List<Models.SystemModelWithPropetiesForCacheModel> systemModels, Expression parameter, bool status, ExpressionOperatorComparer comparer, object value, SystemModelPropertyRelationType relationType, string columnType, bool makeLambda, params string[] properties)
        {
            Expression resultExpression = null;
            Expression childParameter, predicate;
            Type childType = null;

            if (properties.Count() > 1)
            {
                parameter = Expression.Property(parameter, properties[0]);
                var isCollection = typeof(System.Collections.IEnumerable).IsAssignableFrom(parameter.Type);

                if (isCollection)
                {
                    childType = parameter.Type.GetGenericArguments()[0];
                    childParameter = Expression.Parameter(childType, childType.Name);
                }
                else
                    childParameter = parameter;

                var innerProperties = properties.Skip(1).ToArray();
                predicate = BuildPredicate<Model>(systemModels, childParameter, status, comparer, value, relationType, columnType, true, innerProperties);
                resultExpression = isCollection ? BuildSubQuery(parameter, childType, predicate) : predicate;
            }
            else
                resultExpression = BuildCondition<Model>(systemModels, parameter, properties[0], status, comparer, value, relationType, columnType);

            if (makeLambda)
                return MakeLambda(parameter, resultExpression);

            return resultExpression;
        }

        private static Expression BuildSubQuery(Expression parameter, Type childType, Expression predicate)
        {
            var anyMethod = typeof(Enumerable).GetMethods().Single(m => m.Name == "Any" && m.GetParameters().Length == 2);
            anyMethod = anyMethod.MakeGenericMethod(childType);

            return Expression.Call(anyMethod, parameter, predicate);
        }

        private static Expression BuildCondition<Model>(List<Models.SystemModelWithPropetiesForCacheModel> systemModels, Expression parameter, string property, bool status, ExpressionOperatorComparer comparer, object value, SystemModelPropertyRelationType relationType, string columnType)
        {
            var childProperty = parameter.Type.GetProperty(property);
            var left = Expression.Property(parameter, childProperty);
            var datePart = ExpressionHasDatePart.Day;
            Expression right;
            if (left.Type == typeof(DateTime) || Nullable.GetUnderlyingType(left.Type) == typeof(DateTime))
            {

                var splittedDatetime = value.ToString().Split("/");
                if (splittedDatetime.Length == 1)
                {
                    value = DateTime.Parse($"{splittedDatetime[0]}/1/1");
                    datePart = ExpressionHasDatePart.Year;
                }
                else if (splittedDatetime.Length == 2)
                {
                    value = DateTime.Parse($"{splittedDatetime[0]}/{splittedDatetime[1]}/1");
                    datePart = ExpressionHasDatePart.Month;
                }
                else if (splittedDatetime.Length == 3)
                    value = DateTime.Parse($"{splittedDatetime[0]}/{splittedDatetime[1]}/{splittedDatetime[2]}");

                right = Expression.Constant(value, left.Type);
            }

            else if ((Nullable.GetUnderlyingType(left.Type) ?? left.Type).IsEnum)
            {
                var enumType = Nullable.GetUnderlyingType(left.Type) ?? left.Type;

                right = Expression.Constant(Enum.ToObject(enumType, Convert.ToInt32(value)));

                if (!left.Type.IsEnum)
                    right = Expression.Convert(right, left.Type);
            }

            else if (relationType == SystemModelPropertyRelationType.One)
            {
                PropertyInfo propertyInfo = parameter.Type.GetProperty(property);
                foreach (var prop in typeof(Model).GetProperties().AsParallel())
                    foreach (var attr in prop.GetCustomAttributes(typeof(ForeignKeyAttribute), true))
                    {
                        var attrib = (ForeignKeyAttribute)attr;
                        if (attrib.Name == left.Type.Name)
                        {
                            propertyInfo = prop;
                            break;
                        }
                    }

                left = Expression.Property(parameter, propertyInfo);
                right = Expression.Constant(value);
            }
            else if (left.Type == typeof(bool))
            {
                right = Expression.Constant(Convert.ToBoolean(Convert.ToInt16(value)));
                return Expression.Equal(left, right);
            }
            else if (relationType == SystemModelPropertyRelationType.Many)
                right = Expression.Constant(value);
            else
            {
                if (left.Type == typeof(long))
                    value = Convert.ToInt64(value);
                else if (left.Type == typeof(int))
                    value = Convert.ToInt32(value);
                else if (left.Type == typeof(short))
                    value = Convert.ToInt16(value);
                else if (left.Type == typeof(byte))
                    value = Convert.ToByte(value);

                right = Expression.Convert(Expression.Constant(value), left.Type);
            }


            var predicate = BuildStringCondition<Model>(left, comparer, right, value, datePart);

            if (!status)
                predicate = Expression.Not(predicate);

            return predicate;
        }

        private static Expression BuildStringCondition<Model>(Expression left, ExpressionOperatorComparer comparer, Expression right, object value, ExpressionHasDatePart datePart)
        {
            var compareMethod = left.Type.GetMethods().FirstOrDefault(m => m.Name.Equals(Enum.GetName(typeof(ExpressionOperatorComparer), comparer)) && m.GetParameters().Count() == 1);

            if (left.Type == typeof(DateTime) || Nullable.GetUnderlyingType(left.Type) == typeof(DateTime))
            {
                if (comparer == ExpressionOperatorComparer.GreaterThan)
                    return Expression.GreaterThan(left, right);
                else if (comparer == ExpressionOperatorComparer.GreaterThanOrEqual)
                    return Expression.GreaterThanOrEqual(left, right);
                else if (comparer == ExpressionOperatorComparer.LessThan)
                    return Expression.LessThan(left, right);
                else if (comparer == ExpressionOperatorComparer.LessThanOrEqual)
                    return Expression.LessThanOrEqual(left, right);
                else if (comparer == ExpressionOperatorComparer.IsNullOrWhiteSpace)
                    return Expression.Equal(left, null);
                else if (comparer == ExpressionOperatorComparer.Equals)
                {

                    var leftEq = Expression.GreaterThanOrEqual(left, right);

                    if (datePart == ExpressionHasDatePart.Day)
                        value = ((DateTime)value).AddDays(1);
                    else if (datePart == ExpressionHasDatePart.Month)
                        value = ((DateTime)value).AddMonths(1);
                    else if (datePart == ExpressionHasDatePart.Year)
                        value = ((DateTime)value).AddYears(1);

                    var rightEq = Expression.LessThan(left, Expression.Constant(value, left.Type));
                    return Expression.And(leftEq, rightEq);
                }
            }
            else if ((Nullable.GetUnderlyingType(left.Type) ?? left.Type).IsEnum)
            {
                return Expression.Equal(left, right);

            }
            else if (value.ToString().Contains("||"))
            {
                Expression result = null;

                foreach (var item in value.ToString().Split("||", StringSplitOptions.RemoveEmptyEntries))
                {
                    Expression r = Expression.Equal(left, Expression.Convert(Expression.Constant(Convert.ToInt64(item)), left.Type));
                    result = result is null ? r : Expression.Or(result, r);
                }
                return result;
            }

            if (comparer == ExpressionOperatorComparer.IsNullOrWhiteSpace)
                return Expression.Call(typeof(string), "IsNullOrWhiteSpace", null, left);
            else if (comparer == ExpressionOperatorComparer.GreaterThan)
                return Expression.GreaterThan(left, right);
            else if (comparer == ExpressionOperatorComparer.GreaterThanOrEqual)
                return Expression.GreaterThanOrEqual(left, right);
            else if (comparer == ExpressionOperatorComparer.LessThan)
                return Expression.LessThan(left, right);
            else if (comparer == ExpressionOperatorComparer.LessThanOrEqual)
                return Expression.LessThanOrEqual(left, right);
            else if (comparer == ExpressionOperatorComparer.NotEqual)
                return Expression.NotEqual(left, right);
            else if (comparer == ExpressionOperatorComparer.Equals)
                return Expression.Equal(left, right);

            return Expression.Call(left, compareMethod, right);
        }

        private static Expression MakeLambda(Expression parameter, Expression predicate)
        {
            var resultParameterVisitor = new ParameterVisitor();
            resultParameterVisitor.Visit(parameter);
            var resultParameter = resultParameterVisitor.Parameter;
            return Expression.Lambda(predicate, (ParameterExpression)resultParameter);
        }

        private class ParameterVisitor : ExpressionVisitor
        {
            public Expression Parameter
            {
                get;
                private set;
            }
            protected override Expression VisitParameter(ParameterExpression node)
            {
                Parameter = node;
                return node;
            }
        }

    }
}
