using ByteAether.Ulid;
using DAL.Base;
using DAL.Context.EntityFilter;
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

		MappingSchema.SetConvertExpression<Ulid, DataParameter>(x => DataParameter.Binary(null, x.ToByteArray()));
		MappingSchema.SetConvertExpression<Ulid?, DataParameter>(x => DataParameter.Binary(
				null,
				x.HasValue ? x.Value.ToByteArray() : null
			)
		);
		MappingSchema.SetConvertExpression<byte[], Ulid>(x => Ulid.New(x));
		MappingSchema.SetConvertExpression<byte[]?, Ulid?>(x => x != null ? Ulid.New(x) : null);

		MappingSchema.ApplyEntityFilters<DbConnection>();
	}
}
