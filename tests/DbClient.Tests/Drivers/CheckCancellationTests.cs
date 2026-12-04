using System.Data.Common;
using DbClient.Core;
using Microsoft.Data.Sqlite;

namespace DbClient.Tests.Drivers;

public sealed class CheckCancellationTests
{
    private sealed class ServerError : DbException
    {
        public ServerError() : base("Operation cancelled by user.") { }
    }

    [Fact]
    public async Task ProviderErrorAfterCancel_SurfacesAsOperationCanceled()
    {
        var ct = TestContext.Current.CancellationToken;
        var raw = new SqliteConnection("Data Source=:memory:");
        await raw.OpenAsync(ct);
        using var cts = new CancellationTokenSource();
        var dialect = new SqlDialect("SELECT 'main'", "", "", "", "", "", n => n, (source, _, _, _) => source, (p, _) => p)
        {
            Check = (_, _, _) =>
            {
                cts.Cancel();
                throw new ServerError();
            },
        };
        await using var session = new DatabaseConnection(raw, "test", dialect);

        var error = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => session.CheckAsync("SELECT 1", cts.Token));

        Assert.IsType<ServerError>(error.InnerException);
        Assert.Equal("main", Assert.Single(await session.GetSchemasAsync(ct)));
    }
}
