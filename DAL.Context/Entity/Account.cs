using System.Linq.Expressions;
using ByteAether.Ulid;
using DAL.Base.EntityBehavior;
using DAL.Context.Permission;
using LinqToDB;
using LinqToDB.Mapping;

namespace DAL.Context.Entity;

[ProtectedEntity]
[Table("account")]
public class Account : IBaseEntity, IEntityWithPermissions
{
	[Column("id"        , DataType  = DataType.Binary  , Length   = 2147483647      , SkipOnUpdate = true)] public Ulid      Id        { get; set; } // ulid
	[Column("user_id"   , DataType  = DataType.Binary  , Length   = 2147483647                           )] public Ulid      UserId    { get; set; } // ulid

	[Association(CanBeNull = false, ThisKey = nameof(UserId), OtherKey = nameof(Entity.User.Id))]
	public User User { get; } = null!;

	[ExpressionMethod(nameof(PermissionObjectIdExpression))]
	public Ulid PermissionObjectId => PermissionObjectIdExpression().Compile()(this);

	public static Expression<Func<Account, Ulid>> PermissionObjectIdExpression()
		=> x => x.UserId;
}
