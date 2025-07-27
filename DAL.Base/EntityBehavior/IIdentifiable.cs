namespace DAL.Base.EntityBehavior;

public interface IIdentifiable<T> : IBaseEntity
{
	T Id { get; set; }
}
