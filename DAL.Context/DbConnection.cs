using DAL.Base;
using DAL.Base.EntityFilter;
using LinqToDB;
using LinqToDB.Data;

namespace DAL.Context;

public class DbConnection : DataConnection, IDbConnection
{
	public IDbConnection.ContextAttributes Attributes { get; set; } = new();

	public DbConnection(DataOptions options)
		: base(options)
	{
		InlineParameters = true;

		MappingSchema.ApplyEntityFilters<DbConnection>();
	}
}
