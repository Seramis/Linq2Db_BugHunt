using DAL.Base.EntityFilter;

namespace DAL.Base.EntityBehavior;

[EntityFilter(typeof(IUserOwned<>), nameof(Filter))]
public interface IUserOwned<out TOwner>
	where TOwner : IIdentifiable<int>
{
	TOwner[] GetOwnerUsers();

	private static IQueryable<T> Filter<T>(IQueryable<T> q, IDbConnection dbCtx)
		where T : IUserOwned<IIdentifiable<int>>
		=> dbCtx.Attributes.UserId == null
			? q
			: q.Where(x => x.GetOwnerUsers().Any(y => y.Id == dbCtx.Attributes.UserId));
}
