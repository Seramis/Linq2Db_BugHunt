using ByteAether.Ulid;
using DAL.Base.EntityBehavior;
using LinqToDB;
using LinqToDB.Mapping;

namespace DAL.Context.Entity;

[Table("permission")]
public class Permission : IBaseEntity
{
	[Column("id"        , DataType = DataType.Binary, Length = 2147483647, SkipOnUpdate = true)] public Ulid Id        { get; set; } // ulid
	[Column("subject_id", DataType = DataType.Binary, Length = 2147483647                     )] public Ulid SubjectId { get; set; } // ulid
	[Column("object_id" , DataType = DataType.Binary, Length = 2147483647                     )] public Ulid ObjectId  { get; set; } // ulid
}
