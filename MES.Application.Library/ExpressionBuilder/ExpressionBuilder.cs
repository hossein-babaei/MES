using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using MES.Application.Library.Enums;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;

namespace MES.Application.Library.ExpressionBuilder
{
    public enum OperatorComparer
    {
        Contains,
        StartsWith,
        EndsWith,
        Equals = ExpressionType.Equal,
        GreaterThan = ExpressionType.GreaterThan,
        GreaterThanOrEqual = ExpressionType.GreaterThanOrEqual,
        LessThan = ExpressionType.LessThan,
        LessThanOrEqual = ExpressionType.LessThanOrEqual,
        NotEqual = ExpressionType.NotEqual,
        IsNullOrWhiteSpace
    }

    public enum HasDatePart
    {
        Year,
        Month,
        Day
    }

    public class ExpressionBuilder
    {
        public static Expression BuildPredicate<Model>(List<Models.SystemModelWithPropetiesForCacheModel> systemModels, Expression parameter, OperatorComparer comparer, object value, SystemModelPropertyRelationType relationType, string columnType, params string[] properties)
        {
            Expression resultExpression = null;
            Expression childParameter, predicate;
            Type childType = null;

            if (properties.Count() > 1)
            {
                parameter = Expression.Property(parameter, properties[0]);
                var isCollection = value.GetType().IsAssignableFrom(parameter.Type);

                if (isCollection)
                {
                    childType = parameter.Type.GetGenericArguments()[0];
                    childParameter = Expression.Parameter(childType, childType.Name);
                }
                else
                    childParameter = parameter;

                var innerProperties = properties.Skip(1).ToArray();
                predicate = BuildPredicate<Model>(systemModels, childParameter, comparer, value, relationType, columnType, innerProperties);

                if (isCollection)
                    resultExpression = BuildSubQuery<Model>(parameter, childType, predicate);
                else
                    resultExpression = predicate;
            }
            else
                resultExpression = BuildCondition<Model>(systemModels, parameter, properties[0], comparer, value, relationType, columnType);

            return resultExpression;
        }

        private static Expression BuildSubQuery<Model>(Expression parameter, Type childType, Expression predicate)
        {
            var anyMethod = typeof(Model).GetMethods().Single(m => m.Name == "Any" && m.GetParameters().Length == 2);
            anyMethod = anyMethod.MakeGenericMethod(childType);
            predicate = Expression.Call(anyMethod, parameter, predicate);
            return predicate;
        }

        private static Expression BuildCondition<Model>(List<Models.SystemModelWithPropetiesForCacheModel> systemModels, Expression parameter, string property, OperatorComparer comparer, object value, SystemModelPropertyRelationType relationType, string columnType)
        {
            try
            {
                var childProperty = parameter.Type.GetProperty(property);
                var left = Expression.Property(parameter, childProperty);
                var datePart = HasDatePart.Day;
                Expression right;
                if (left.Type == typeof(DateTime))
                {
                    var splittedDatetime = value.ToString().Split("/");
                    if (splittedDatetime.Length == 1)
                    {
                        value = DateTime.Parse($"{splittedDatetime[0]}/1/1");
                        datePart = HasDatePart.Year;
                    }
                    else if (splittedDatetime.Length == 2)
                    {
                        value = DateTime.Parse($"{splittedDatetime[0]}/{splittedDatetime[1]}/1");
                        datePart = HasDatePart.Month;
                    }
                    else if (splittedDatetime.Length == 3)
                        value = DateTime.Parse($"{splittedDatetime[0]}/{splittedDatetime[1]}/{splittedDatetime[2]}");

                    right = Expression.Constant(value);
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
                else

                    right = Expression.Convert(Expression.Constant(value), left.Type);

                var predicate = BuildStringCondition<Model>(left, comparer, right, value, datePart);
                return predicate;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex.InnerException);
            }

        }

        private static Expression BuildStringCondition<Model>(Expression left, OperatorComparer comparer, Expression right, object value, HasDatePart datePart)
        {
            try
            {
                var compareMethod = left.Type.GetMethods().FirstOrDefault(m => m.Name.Equals(Enum.GetName(typeof(OperatorComparer), comparer)) && m.GetParameters().Count() == 1);

                if (left.Type == typeof(DateTime))
                {
                    if (comparer == OperatorComparer.GreaterThan)
                        return Expression.GreaterThan(left, right);
                    else if (comparer == OperatorComparer.GreaterThanOrEqual)
                        return Expression.GreaterThanOrEqual(left, right);
                    else if (comparer == OperatorComparer.LessThan)
                        return Expression.LessThan(left, right);
                    else if (comparer == OperatorComparer.LessThanOrEqual)
                        return Expression.LessThanOrEqual(left, right);
                    else if (comparer == OperatorComparer.IsNullOrWhiteSpace)
                        return Expression.Equal(left, null);
                    else if (comparer == OperatorComparer.Equals)
                    {

                        var leftEq = Expression.GreaterThanOrEqual(left, right);

                        if (datePart == HasDatePart.Day)
                            value = ((DateTime)value).AddDays(1);
                        else if (datePart == HasDatePart.Month)
                            value = ((DateTime)value).AddMonths(1);
                        else if (datePart == HasDatePart.Year)
                            value = ((DateTime)value).AddYears(1);

                        var rightEq = Expression.LessThan(left, Expression.Constant(value));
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
                        Expression r = Expression.Equal(left, Expression.Convert(Expression.Constant(Convert.ToInt64(item)), typeof(long?)));
                        result = result is null ? r : Expression.Or(result, r);
                    }
                    return result;
                }

                if (comparer == OperatorComparer.IsNullOrWhiteSpace)
                    return Expression.Call(typeof(string), "IsNullOrWhiteSpace", null, left);
                else if (comparer == OperatorComparer.GreaterThan)
                    return Expression.GreaterThan(left, right);
                else if (comparer == OperatorComparer.GreaterThanOrEqual)
                    return Expression.GreaterThanOrEqual(left, right);
                else if (comparer == OperatorComparer.LessThan)
                    return Expression.LessThan(left, right);
                else if (comparer == OperatorComparer.LessThanOrEqual)
                    return Expression.LessThanOrEqual(left, right);
                else if (comparer == OperatorComparer.NotEqual)
                    return Expression.NotEqual(left, right);

                return Expression.Call(left, compareMethod, right);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message, ex.InnerException);
            }

        }

    }
}
