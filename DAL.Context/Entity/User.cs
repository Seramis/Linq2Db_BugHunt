using DAL.Base.EntityBehavior;
using LinqToDB;
using LinqToDB.Mapping;

namespace DAL.Context.Entity;

[Table("user")]
public class User : IBaseEntity, IIdentifiable<int>
{
	[Column("id", DataType  = DataType.Int32, SkipOnUpdate = true)]
	public int Id { get; set; }

	[Association(ThisKey = nameof(Id), OtherKey = nameof(Account.UserId))]
	public Account[] Accounts { get; } = null!;
}
