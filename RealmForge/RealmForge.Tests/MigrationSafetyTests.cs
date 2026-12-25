using System.Reflection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using RealmForge.Infrastructure.Persistence;

namespace RealmForge.Tests;

///	<summary>
///	The hosted database already has rows: a migration that adds a required column without a default fails there (the
///	API applies the migrations at startup and does not start). The tests in CI run on an empty database, which hides it.
///	</summary>
public class MigrationSafetyTests
{
	//	The first migrations checked: the older ones were applied long ago
	private const string Since = "20261103200706";

	///	<summary>Checks that required columns added to existing tables have a default.</summary>
	[Fact]
	public void Required_columns_added_to_existing_tables_have_a_default()
	{
		var missing = typeof(RealmForgeDbContext).Assembly.GetTypes()
			.Where(t => t.IsSubclassOf(typeof(Migration)) && !t.IsAbstract)
			.Select(t => (Type: t, Id: t.GetCustomAttribute<MigrationAttribute>()?.Id ?? string.Empty))
			.Where(m => string.CompareOrdinal(m.Id, Since) >= 0)
			.SelectMany(m => ((Migration)Activator.CreateInstance(m.Type)!).UpOperations
				.OfType<AddColumnOperation>()
				.Where(c => !c.IsNullable && c.DefaultValue is null && c.DefaultValueSql is null && c.ComputedColumnSql is null)
				.Select(c => $"{m.Id}: {c.Table}.{c.Name}"))
			.ToList();
		Assert.True(missing.Count == 0, "Required columns without a default: " + string.Join(", ", missing));
	}

	//	A package bump (Identity, EF Core) or an entity change that alters the model needs a new migration: the snapshot
	//	must still match. Same check as `dotnet ef migrations has-pending-model-changes`; no connection is opened.
	[Fact]
	public void Model_has_no_changes_missing_from_the_migrations()
	{
		//	The API stores Identity with schema version 3 (passkeys): IdentityDbContext reads it from the app's services
		var services = new ServiceCollection()
			.Configure<IdentityOptions>(identity => identity.Stores.SchemaVersion = IdentitySchemaVersions.Version3)
			.BuildServiceProvider();
		var options = new DbContextOptionsBuilder<RealmForgeDbContext>()
			.UseNpgsql("Host=localhost;Database=model_check")
			.UseApplicationServiceProvider(services)
			.Options;
		using var context = new RealmForgeDbContext(options);
		Assert.False(context.Database.HasPendingModelChanges(), "The model has changes not covered by a migration.");
	}
}
