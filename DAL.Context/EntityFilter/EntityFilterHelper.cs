using System.Linq.Expressions;
using System.Reflection;
using DAL.Base.EntityFilter;

namespace DAL.Context.EntityFilter;

internal static class EntityFilterHelper
{
	private const BindingFlags BindingFlags
		= System.Reflection.BindingFlags.Static
		| System.Reflection.BindingFlags.Public
		| System.Reflection.BindingFlags.NonPublic;

	public static Func<IQueryable<TEntity>, TContext, IQueryable<TEntity>>? GetEntityFilter<TEntity, TContext>()
	{
		var filters = FindAllFilterAttributes(typeof(TEntity))
			.Select(GetLambda<TEntity, TContext>)
			.ToArray();

		return filters.Any()
			? (q, dbCtx) => filters.Aggregate(q, (currQ, nextFunc) => nextFunc(currQ, dbCtx))
			: null;
	}

	private static List<EntityFilterAttribute> FindAllFilterAttributes(Type entityType)
	{
		var relevantTypes = new HashSet<Type>();
		var processQueue = new Queue<Type>();
		processQueue.Enqueue(entityType);

		while (processQueue.TryDequeue(out var processType))
		{
			if (processType.BaseType != null)
			{
				processQueue.Enqueue(processType.BaseType);
			}

			foreach (var iFace in processType.GetInterfaces())
			{
				processQueue.Enqueue(iFace);
			}

			relevantTypes.Add(processType);
		}

		return relevantTypes
			.SelectMany(x => x.GetCustomAttributes<EntityFilterAttribute>(true))
			.ToList();
	}

	private static Func<IQueryable<TEntity>, TContext, IQueryable<TEntity>> GetLambda<TEntity, TContext>(
		EntityFilterAttribute entityFilter
	)
	{
		var methodInfo = entityFilter.ProviderType
				.GetMethods(BindingFlags)
				.FirstOrDefault(m => m.Name == entityFilter.PropertyName && m.IsGenericMethodDefinition)
			?? throw new ArgumentException(
				$"Method '{entityFilter.PropertyName}' not found in type '{entityFilter.ProviderType.FullName}' or is not a generic method definition."
			);

		// Make the generic method concrete with TEntity
		if (methodInfo.IsGenericMethod)
		{
			methodInfo = methodInfo.MakeGenericMethod(typeof(TEntity));
		}

		var qParam = Expression.Parameter(typeof(IQueryable<TEntity>), "q");
		var dbCtxParam = Expression.Parameter(typeof(TContext), "dbCtx");

		var methodCall = Expression.Call(
			null, // Static method, no instance
			methodInfo,
			qParam,
			dbCtxParam
		);

		var lambda =
			Expression.Lambda<Func<IQueryable<TEntity>, TContext, IQueryable<TEntity>>>(
				methodCall,
				qParam,
				dbCtxParam
			);

		return lambda.Compile();
	}
}