using Microsoft.EntityFrameworkCore;
using SmartKidsGuard.Core.Contracts.Specifications;
using SmartKidsGuard.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Repository.Repository
{
    internal static class SpecificationEvaluator<T> where T : BaseModel
    {
        public static IQueryable<T> GetQuery(IQueryable<T> innerQuery, ISpecification<T> spec)
        {
            var query = innerQuery;

            if (spec.critria is not null)
            {
                query = query.Where(spec.critria);
            }


            if (spec.OrderBy is not null)
            {
                query = query.OrderBy(spec.OrderBy);
            }
            else if (spec.OrderByDes is not null)
            {
                query = query.OrderByDescending(spec.OrderByDes);
            }

            if (spec.ThenOrder is not null && (spec.OrderBy is not null || spec.OrderByDes is not null))
            {
                query = ((IOrderedQueryable<T>)query).ThenBy(spec.ThenOrder);
            }


            if (spec.IsPaginationEnabled)
            {
                query = query.Skip(spec.Skip).Take(spec.Take);
            }


            query = spec.Includes.Aggregate(query, (currentquery, IncludeExpression) => currentquery.Include(IncludeExpression));
            return query;
        }
    }
}
