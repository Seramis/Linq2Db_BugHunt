using ByteAether.Ulid;
using LinqToDB;

namespace DAL.Base;

public interface IDbConnection : IDataContext
{
	ContextAttributes Attributes { get; }

	class ContextAttributes
	{
		public Ulid? UserId { get; set; }
	}
}
