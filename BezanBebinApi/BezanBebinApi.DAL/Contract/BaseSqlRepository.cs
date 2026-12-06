using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using BezanBebinApi.DAL.Model.BaseModels;
using BezanBebinApi.DAL.Model.SqlModels.StageModel;

namespace BezanBebinApi.DAL.Contract;

public abstract class BaseSqlRepository<T> where T : class
{
	public BaseSqlRepository(ApplicationDbContext repositoryContext)
	{
		RepositoryContext = repositoryContext;
	}

	private int defPerPage = 20;

	protected ApplicationDbContext RepositoryContext { get; set; }

	public async Task<IList<T>> FindAll()
	{
		return await RepositoryContext.Set<T>().ToListAsync();
	}

	public async Task<IList<T>> FindAll(Expression<Func<T, object>> join)
	{
		return await RepositoryContext.Set<T>().Include(join).ToListAsync();
	}

	public async Task<IList<T>> FindAll(List<Expression<Func<T, object>>> joins)
	{
		IQueryable<T> result = RepositoryContext.Set<T>();
		foreach (var item in joins)
		{
			result = result.Include(item);
		}
		return await result.ToListAsync();
	}

	public async Task<IList<T>> FindListByCondition(Expression<Func<T, bool>> expression)
	{
		return await RepositoryContext.Set<T>().Where(expression).ToListAsync();
	}
	public async Task<IList<T>> FindListByCondition(Expression<Func<T, object>> join, Expression<Func<T, bool>> expression)
	{
		return await RepositoryContext.Set<T>().Include(join).Where(expression).ToListAsync();
	}
	public async Task<IList<T>> FindListByCondition(List<Expression<Func<T, object>>> joins, Expression<Func<T, bool>> expression)
	{
		IQueryable<T> result = RepositoryContext.Set<T>();
		foreach (var item in joins)
		{
			result = result.Include(item);
		}
		return await result.Where(expression).ToListAsync();
	}

	public async Task<IList<T>> FindListByConditionPagenation(Expression<Func<T, bool>> expression, int? page, int? perPage)
	{
		return await RepositoryContext.Set<T>()
		.Where(expression)
		.Skip(GeneratePage(page, perPage))
		.Take(perPage.HasValue ? perPage.Value : defPerPage)
		.ToListAsync();
	}
	public async Task<IList<T>> FindListByConditionPagenation(Expression<Func<T, object>> join, Expression<Func<T, bool>> expression, int? page, int? perPage)
	{
		return await RepositoryContext.Set<T>().Include(join)
			.Where(expression)
			.Skip(GeneratePage(page, perPage))
			.Take(perPage.HasValue ? perPage.Value : defPerPage)
			.ToListAsync();
	}

	public async Task<IList<T>> FindListByConditionPagenation(List<Expression<Func<T, object>>> joins, Expression<Func<T, bool>> expression, int? page, int? perPage)
	{
		IQueryable<T> result = RepositoryContext.Set<T>();
		foreach (var item in joins)
		{
			result = result.Include(item);
		}
		return await result.Where(expression)
			.Skip(GeneratePage(page, perPage))
			.Take(perPage.HasValue ? perPage.Value : defPerPage)
			.ToListAsync();
	}

	public async Task<IList<T>> FindListByConditionPagenation(IQueryable<T> query, int? page, int? perPage)
	{
		return await query
			.Skip(GeneratePage(page, perPage))
			.Take(perPage.HasValue ? perPage.Value : defPerPage)
			.ToListAsync();
	}
	public async Task<IList<T>> FindListByConditionPagenation(Expression<Func<T, object>> join, IQueryable<T> query, int? page, int? perPage)
	{
		return await query.Include(join)
			.Skip(GeneratePage(page, perPage))
			.Take(perPage.HasValue ? perPage.Value : defPerPage)
			.ToListAsync();
	}

	public async Task<IList<T>> FindListByConditionPagenation(List<Expression<Func<T, object>>> joins, IQueryable<T> query, int? page, int? perPage)
	{
		IQueryable<T> result = query;
		foreach (var item in joins)
		{
			result = result.Include(item);
		}
		return await query
			.Skip(GeneratePage(page, perPage))
			.Take(perPage.HasValue ? perPage.Value : defPerPage)
			.ToListAsync();
	}

	public IQueryable<T> Queryable(Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default)
	{
		return RepositoryContext.Set<T>().Where(expression).AsQueryable();
	}

	public IQueryable<T> Queryable(Expression<Func<T, object>> join, Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default)
	{
		return RepositoryContext.Set<T>().Include(join).Where(expression).AsQueryable();
	}

	public IQueryable<T> Queryable(List<Expression<Func<T, object>>> joins, Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default)
	{
		IQueryable<T> result = RepositoryContext.Set<T>();
		foreach (var item in joins)
		{
			result = result.Include(item);
		}
		return result.Where(expression).AsQueryable();
	}

	public Task<T> FindByCondition(Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default)
	{
		return RepositoryContext.Set<T>().FirstOrDefaultAsync(expression, cancellationToken);
	}

	public Task<T> FindByCondition(List<Expression<Func<T, object>>> joins, Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default)
	{
		IQueryable<T> result = RepositoryContext.Set<T>();
		foreach (var item in joins)
		{
			result = result.Include(item);
		}
		return result.FirstOrDefaultAsync(expression, cancellationToken);
	}

	public Task<T> FindByCondition(Expression<Func<T, object>> join, Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default)
	{
		return RepositoryContext.Set<T>().Include(join).FirstOrDefaultAsync(expression, cancellationToken);
	}

	public async Task<T> FindByConditionDesc(Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default)
	{
		var parameter = Expression.Parameter(typeof(T), "x");
		var property = Expression.Property(parameter, "CreatedOn");
		var lambda = Expression.Lambda<Func<T, DateTime>>(property, parameter);
		var result = RepositoryContext.Set<T>().Where(expression).OrderByDescending(lambda.Compile()).Take(1).FirstOrDefault();
		return result;
	}

	public async Task<T> FindByConditionDesc(List<Expression<Func<T, object>>> joins, Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default)
	{
		var parameter = Expression.Parameter(typeof(T), "x");
		var property = Expression.Property(parameter, "CreatedOn");
		var lambda = Expression.Lambda<Func<T, DateTime>>(property, parameter);
		IQueryable<T> result = RepositoryContext.Set<T>();
		foreach (var item in joins)
		{
			result = result.Include(item);
		}
		return result.Where(expression).OrderByDescending(lambda.Compile()).Take(1).FirstOrDefault();
	}

	public async Task<T> FindByConditionDesc(Expression<Func<T, object>> join, Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default)
	{
		var parameter = Expression.Parameter(typeof(T), "x");
		var property = Expression.Property(parameter, "CreatedOn");
		var lambda = Expression.Lambda<Func<T, DateTime>>(property, parameter);
		var result = RepositoryContext.Set<T>().Include(join).Where(expression).OrderByDescending(lambda.Compile()).Take(1).FirstOrDefault();
		return result;
	}

	public async Task<bool> Create(T entity, CancellationToken cancellationToken = default)
	{
		if (entity is BaseModelSql)
		{
			var entityWithDeleted = entity as BaseModelSql;
			entityWithDeleted.CreatedOn = DateTime.Now.ToUniversalTime();
		}
		RepositoryContext.Entry(entity).State = EntityState.Added;
		await RepositoryContext.Set<T>().AddAsync(entity, cancellationToken);
		var status = await RepositoryContext.SaveChangesAsync();
		if (status == -1)
		{
			return false;
		}
		return true;
	}

	public async Task AddRange(List<T> entity, CancellationToken cancellationToken = default)
	{
		await RepositoryContext.Set<T>().AddRangeAsync(entity, cancellationToken);
		await RepositoryContext.SaveChangesAsync();

	}

	public async Task<bool> Update(T entity, CancellationToken cancellationToken = default)
	{
		RepositoryContext.Entry(entity).State = EntityState.Detached;
		RepositoryContext.Entry(entity).State = EntityState.Modified;
		if (entity is BaseModelSql)
		{
			var entityWithDeleted = entity as BaseModelSql;
			entityWithDeleted.ModifiedOn = DateTime.Now.ToUniversalTime();
		}
		RepositoryContext.Set<T>().Update(entity) /*.Property("IntId").IsModified = false*/;
		var status = await RepositoryContext.SaveChangesAsync();
		if (status == -1)
		{
			return false;
		}
		return true;
	}

	public bool HardDelete(T entity)
	{
		RepositoryContext.Set<T>().Remove(entity);
		var status = RepositoryContext.SaveChanges();
		if (status == 1) return true;
		return false;

	}

	public bool SoftDelete(T entity)
	{
		if (entity is BaseModelSql)
		{
			var entityWithDeleted = entity as BaseModelSql;
			entityWithDeleted.IsDeleted = true;
			entityWithDeleted.IsAvailable = false;
			entityWithDeleted.IsActive = false;
		}
		else
		{
			throw new InvalidOperationException("The entity does not support soft delete.");
		}
		if (entity is Category)
		{
			var entityWithDeleted = entity as Category;
			entityWithDeleted.Show = false;
		}

		if (RepositoryContext.Entry(entity).State == EntityState.Detached)
		{
			RepositoryContext.Entry(entity).State = EntityState.Detached;
			RepositoryContext.Entry(entity).State = EntityState.Modified;
			RepositoryContext.Set<T>().Update(entity);
		}
		var status = RepositoryContext.SaveChanges();
		if (status == 1) return true;
		return false;
	}

	public int GetALlFilteredByCount(Expression<Func<T, bool>> expression)
	{
		var pi = typeof(T).GetProperty("Id", BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
		return RepositoryContext.Set<T>().Where(expression).Select(a => pi.GetValue(a, null)).Count();
	}


	public int GetAllCount()
	{
		var pi = typeof(T).GetProperty("Id", BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
		return RepositoryContext.Set<T>().Count();
	}

	private int GeneratePage(int? page, int? perPage)
	{
		return page.HasValue ? (page.Value - 1) * (perPage.HasValue ? perPage.Value : defPerPage) : 0;
	}


	public Task<bool> Any(Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default)
	{
		return RepositoryContext.Set<T>().AnyAsync(expression, cancellationToken);
	}

	public Task<bool> Any(List<Expression<Func<T, object>>> joins, Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default)
	{
		IQueryable<T> result = RepositoryContext.Set<T>();
		foreach (var item in joins)
		{
			result = result.Include(item);
		}
		return result.AnyAsync(expression, cancellationToken);
	}

	public Task<bool> Any(Expression<Func<T, object>> join, Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default)
	{
		return RepositoryContext.Set<T>().Include(join).AnyAsync(expression, cancellationToken);
	}
}