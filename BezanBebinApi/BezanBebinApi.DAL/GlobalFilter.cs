using System;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using BezanBebinApi.DAL.Model.BaseModels;

namespace BezanBebinApi.DAL;

public static class GlobalFiltersManager
{
    public static void ApplySoftDeleteQueryFilters(this ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model
                     .GetEntityTypes()
                     .Where(eType => typeof(BaseModelSql).IsAssignableFrom(eType.ClrType)))
        {
            entityType.AddSoftDeleteQueryFilter();
        }
    }

    private static void AddSoftDeleteQueryFilter(this IMutableEntityType entityData)
    {
        var methodToCall = typeof(GlobalFiltersManager)
            .GetMethod(nameof(GetSoftDeleteFilter), BindingFlags.NonPublic | BindingFlags.Static)
            ?.MakeGenericMethod(entityData.ClrType);
        var filter = methodToCall?.Invoke(null, Array.Empty<object>());
        entityData.SetQueryFilter((LambdaExpression)filter!);
    }

    private static LambdaExpression GetSoftDeleteFilter<TEntity>() where TEntity : BaseModelSql
    {
        return (Expression<Func<TEntity, bool>>)(entity => !entity.IsDeleted);
    }
}
