using ByteAether.Ulid;

namespace DAL.Context.Permission;

public interface IEntityWithPermissions
{
	Ulid PermissionObjectId { get; }
}
