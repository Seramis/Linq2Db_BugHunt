using DAL.Base.EntityBehavior;
using LinqToDB;
using LinqToDB.Mapping;

namespace DAL.Context.Entity;

[Table("account")]
public class Account : IBaseEntity, IIdentifiable<int>, IUserOwned<User>
{
	[Column("id", DataType  = DataType.Int32, SkipOnUpdate = true)]
	public int Id { get; set; }

	[Column("user_id", DataType  = DataType.Int32)]
	public int UserId { get; set; }

	[Association(CanBeNull = false, ThisKey = nameof(UserId), OtherKey = nameof(Entity.User.Id))]
	public User User { get; } = null!;

	[Association(ThisKey = nameof(UserId), OtherKey = nameof(Entity.User.Id), CanBeNull = false)]
	public User[] GetOwnerUsers() => null!;
}
