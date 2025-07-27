using ByteAether.Ulid;
using DAL.Base.EntityBehavior;
using LinqToDB;
using LinqToDB.Mapping;

namespace DAL.Context.Entity;

[Table("user")]
public class User : IBaseEntity
{
	[Column("id"        , DataType  = DataType.Binary  , Length   = 2147483647      , SkipOnUpdate = true)] public Ulid      Id        { get; set; } // ulid

	// FIXME: Comment me out and query generation works!
	[Column("username" , CanBeNull = false            , DataType = DataType.VarChar, Length       = 64  )] public string    Username { get; set; } = null!;

	[Association(ThisKey = nameof(Id), OtherKey = nameof(Account.UserId))]
	public Account[] Accounts { get; } = null!;
}
