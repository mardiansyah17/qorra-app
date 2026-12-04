using DbClient.Core;
using DbClient.Core.Models;
using DbClient.Drivers.Sqlite;
using Microsoft.Data.Sqlite;

namespace DbClient.Tests.Core;

public sealed class SqlCompletionEdgeTests : IAsyncLifetime
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"dbclient-completion-edge-{Guid.NewGuid():N}.db");
    private DatabaseConnection _session = null!;
    private SchemaCatalog _catalog = null!;

    public async ValueTask InitializeAsync()
    {
        var create = new SqliteConnectionStringBuilder { DataSource = _path, Mode = SqliteOpenMode.ReadWriteCreate, Pooling = false };
        await using (var conn = new SqliteConnection(create.ConnectionString))
        {
            await conn.OpenAsync();
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = """
                CREATE TABLE customers (id INTEGER PRIMARY KEY, name TEXT, email TEXT);
                CREATE TABLE orders (id INTEGER PRIMARY KEY, customer_id INTEGER REFERENCES customers (id), total REAL);
                """;
            await cmd.ExecuteNonQueryAsync();
        }
        _session = await new SqliteDriver().OpenAsync(new ConnectionProfile { Kind = DatabaseKind.Sqlite, Database = _path }, null, default);
        _catalog = new SchemaCatalog(_session);
    }

    public async ValueTask DisposeAsync()
    {
        await _session.DisposeAsync();
        File.Delete(_path);
    }

    private async Task<IReadOnlyList<CompletionItem>> At(string sqlWithCaret)
    {
        var caret = sqlWithCaret.IndexOf('|');
        var sql = sqlWithCaret.Remove(caret, 1);
        var result = await SqlCompletion.CompleteAsync(sql, caret, _catalog, TestContext.Current.CancellationToken);
        return result is null ? [] : SqlCompletion.Filter(result.Items, result.Prefix);
    }

    [Fact]
    public async Task BlockCommentBeforeTheTable_StillResolvesItsAlias() =>
        Assert.Contains("email", (await At("SELECT * FROM /* x */ customers c WHERE c.|")).Where(i => i.Kind == CompletionKind.Column).Select(i => i.Label));

    [Fact]
    public async Task LineCommentAfterFrom_StillListsTables() =>
        Assert.Contains("orders", (await At("SELECT * FROM -- pick\n|")).Where(i => i.Kind == CompletionKind.Table).Select(i => i.Label));
}
