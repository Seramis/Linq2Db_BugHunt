using DAL.Base;
using DAL.Base.EntityFilter;
using LinqToDB;

namespace DAL.Context.Permission;

public class ProtectedEntityAttribute()
	: EntityFilterAttribute(typeof(ProtectedEntityAttribute), nameof(Filter))
{
	private static IQueryable<T> Filter<T>(IQueryable<T> q, IDbConnection dbCtx)
		where T : IEntityWithPermissions
		=> dbCtx.Attributes.UserId is null
			? q
			: q.Where(x => dbCtx
				.GetTable<Entity.Permission>()
				.Where(y => dbCtx.Attributes.UserId == y.SubjectId)
				.Select(y => y.ObjectId)
				.Contains(x.PermissionObjectId)
			);
}
