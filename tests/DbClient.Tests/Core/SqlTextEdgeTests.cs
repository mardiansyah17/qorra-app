using DbClient.Core;
using DbClient.Core.Models;

namespace DbClient.Tests.Core;

public sealed class SqlTextEdgeTests
{
    private static string Q(string name) => "\"" + name + "\"";

    private static string[] Split(string sql) => SqlScript.Split(sql).Select(s => s.Text(sql)).ToArray();

    [Fact]
    public void Split_CaseExpressionsSeparatedByCommaStayBalanced()
    {
        const string body = "CREATE PROCEDURE p() BEGIN SELECT CASE WHEN a THEN 1 END, CASE WHEN b THEN 2 END; SELECT 3; END";
        Assert.Equal([body, "SELECT 4"], Split(body + "; SELECT 4"));
    }

    [Fact]
    public void Split_NestedArrayBracketsDoNotSwallowTheNextStatement() =>
        Assert.Equal(["SELECT ARRAY[[1,2],[3,4]]", "SELECT 2"], Split("SELECT ARRAY[[1,2],[3,4]]; SELECT 2"));

    [Fact]
    public void Split_EscapeStringsHonorBackslashQuotes() =>
        Assert.Equal(["SELECT E'it\\'s'", "SELECT 2"], Split("SELECT E'it\\'s'; SELECT 2"));

    [Fact]
    public void Split_PlainStringsKeepBackslashLiteral() =>
        Assert.Equal(["SELECT 'C:\\'", "SELECT 2"], Split("SELECT 'C:\\'; SELECT 2"));

    [Fact]
    public void Split_DollarInsideIdentifierIsNotADollarQuote() =>
        Assert.Equal(["SELECT a$b$ FROM t", "SELECT 2"], Split("SELECT a$b$ FROM t; SELECT 2"));

    [Fact]
    public void Split_DelimiterColumnInsideStatementIsNotADirective() =>
        Assert.Equal(["SELECT a FROM t WHERE\n  delimiter = ','", "SELECT 2"], Split("SELECT a FROM t WHERE\n  delimiter = ','; SELECT 2"));

    [Fact]
    public void Split_EndCaseClosesTheCaseBlock()
    {
        const string proc = "CREATE PROCEDURE p() BEGIN CASE WHEN 1 THEN SELECT 1; END CASE; END";
        Assert.Equal([proc, "SELECT 2"], Split(proc + "; SELECT 2"));
    }

    [Theory]
    [InlineData("UPDATE t SET a = ARRAY[[1,2],[3,4]] WHERE id = 1", null)]
    [InlineData("WITH s AS (SELECT 1 AS id) INSERT INTO t (id) SELECT id FROM s ON CONFLICT (id) DO UPDATE SET n = 1", null)]
    [InlineData("WITH c AS (SELECT 1) SELECT * FROM t FOR UPDATE", null)]
    [InlineData("WITH x AS (SELECT 1) UPDATE t SET a = 1", "UPDATE")]
    public void UnfilteredWrite_LooksAtTheMainStatement(string sql, string? expected) => Assert.Equal(expected, SqlScript.UnfilteredWrite(sql));

    [Theory]
    [InlineData("select @@rowcount", "SELECT @@rowcount")]
    [InlineData("select * from t where tags @> x", "SELECT *\nFROM t\nWHERE tags @> x")]
    [InlineData("select data #>> '{a}' from t", "SELECT data #>> '{a}'\nFROM t")]
    [InlineData("select N'x', E'y'", "SELECT N'x',\n    E'y'")]
    [InlineData("SELECT $action, a FROM t", "SELECT $action,\n    a\nFROM t")]
    public void Format_KeepsSigilsOperatorsAndStringPrefixesTogether(string sql, string expected) => Assert.Equal(expected, SqlFormatter.Format(sql));

    [Fact]
    public void Score_RejectsNonSubsequencesAndKeepsSubsequences()
    {
        Assert.Null(SqlCompletion.Score("zq", "customers"));
        Assert.NotNull(SqlCompletion.Score("cmr", "customers"));
    }

    [Fact]
    public void MySql_DroppingTheOnlyKeyColumn_DoesNotDropTheKeyAgain()
    {
        var id = new ColumnDef("id", "int", false, null);
        var name = new ColumnDef("name", "varchar(40)", true, null);
        var sql = TableDdl.Build(DatabaseKind.MySql, Q, "s", "t", new TableChanges("t", [new(id, null), new(name, name)])
        {
            PrimaryKey = [],
            PrimaryKeyName = "PRIMARY",
            Existing = new TableState([new IndexInfo("PRIMARY", ["id"], true, true, true)], [], [], []),
        });
        Assert.Equal(["ALTER TABLE \"s\".\"t\" DROP COLUMN \"id\""], sql);
    }
}
