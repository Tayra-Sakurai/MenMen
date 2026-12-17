// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;

namespace Purirun.Expressions
{
    public static class ExpressionExtractor
    {
        public static void SetByExpression<TParent, TProperty>(
            Expression<Func<TParent, TProperty>> selector,
            TParent instance,
            TProperty newValue)
        {
            PropertyInfo propertyInfo = GetPropertyInfo(selector);

            if (!propertyInfo.CanWrite)
                throw new InvalidOperationException(
                    $"Property {propertyInfo.Name} on {typeof(TParent).Name} is read-only.");

            propertyInfo.SetValue(instance, newValue);
        }

        public static PropertyInfo GetPropertyInfo<TModel, TProperty>(
            Expression<Func<TModel, TProperty>> selector)
        {
            Expression body = selector.Body;

            if (body is UnaryExpression { NodeType: ExpressionType.Convert or ExpressionType.ConvertChecked, Operand: Expression operand })
                body = operand;

            if (body is not MemberExpression { Member: PropertyInfo propertyInfo })
                throw new ArgumentException("The expression is not a selector.", nameof(selector));

            return propertyInfo;
        }
    }
}
