using LinqToDB;

namespace DAL.Base;

public interface IDbConnection : IDataContext
{
	ContextAttributes Attributes { get; }

	class ContextAttributes
	{
		public int? UserId { get; set; }
	}
}
