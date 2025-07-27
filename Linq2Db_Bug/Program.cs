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

// Enable this line, and it will fail
// Filter is defined in IUserOwned.Filter<T> and applied through [EntityFilter] attribute
//dbConn.Attributes.UserId = 123;

var q = dbConn.GetTable<Account>()
	.Take(1)
	.Select(x => x.GetOwnerUsers());

_ = q.ToList();

Console.WriteLine(dbConn.LastQuery);
