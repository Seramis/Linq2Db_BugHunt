using ByteAether.Ulid;
using DAL.Context;
using DAL.Context.Entity;
using LinqToDB;
using LinqToDB.Common;

Console.WriteLine("Hello, World!");

Configuration.Linq.GuardGrouping = false;
Configuration.Linq.DoNotClearOrderBys = true;

var dbConn = new DbConnection(
	new(
		new()
		{
			ProviderName = "SQLite",
			ConnectionString = "Data Source=:memory:"
		}
	)
);

dbConn.CreateTable<User>();
dbConn.CreateTable<Account>();
dbConn.CreateTable<Permission>();

dbConn.Attributes.UserId = Ulid.New();

var q = dbConn.GetTable<Account>()
	.Take(1)
	.Select(x => new
	{
		aId = x.Id,
		pId = x.PermissionObjectId
	});

Console.WriteLine(q.ToSqlQuery().Sql);
Console.WriteLine("===");

_ = q.ToList();
Console.WriteLine(dbConn.LastQuery);
