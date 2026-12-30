using System.Diagnostics;
using System.Text.Json;
using System.Security.Cryptography;
using System.Text;
using DSLKIT.GrammarExamples.MsSql;
using Microsoft.SqlServer.TransactSql.ScriptDom;

if (args.Length < 3 || args.Length > 4 || (args.Length == 4 && args[3] != "--check-negative"))
    throw new ArgumentException("Usage: SqlCorpusAudit <corpus-dir> <corpus-label> <output-jsonl> [--check-negative]");
var checkNegative = args.Length == 4;
var root = Path.GetFullPath(args[0]);
var label = args[1];
using var output = new StreamWriter(args[2]) { AutoFlush = true };
var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
var parser = new TSql160Parser(true);
var grammar = ModernMsSqlGrammarExample.BuildGrammar(SqlDialect.SqlServer);
var contextual = grammar.ContextualKeywords;
Console.WriteLine($"Contextual keywords: {contextual?.Count ?? 0}");
if (contextual != null)
    File.WriteAllLines(args[2] + ".fallbacks.txt", contextual.Keys.Select(t => t.Name).Order());
var conflicts = ModernMsSqlGrammarExample.BuildGrammar(SqlDialect.SqlServer).ActionAndGotoTable.Conflicts;
Console.WriteLine($"conflicts={conflicts.Count}; unresolved={conflicts.Count(c=>c.Resolution==null)}");
File.WriteAllText(args[2]+".conflicts.json",JsonSerializer.Serialize(conflicts,options));
var seen = new HashSet<string>();
void Emit(object data) => output.WriteLine(JsonSerializer.Serialize(data, options));
void TestSql(string file, string kind, string sql, int offset, string statementType, bool quotedIdentifiers)
{
    var sha = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(sql.Trim())));
    var sw = Stopwatch.StartNew();
    try
    {
        var result = ModernMsSqlGrammarExample.ParseDocument(sql, SqlDialect.SqlServer);
        Emit(new { corpus=label, file, kind, offset, statementType, quotedIdentifiers, sha, duplicate=kind=="statement"&&!seen.Add(sha), valid=true, accepted=result.IsSuccess, error=result.Error, milliseconds=sw.ElapsedMilliseconds, sql=kind=="statement"?sql:null });
    }
    catch(Exception e)
    {
        Emit(new { corpus=label, file, kind, offset, statementType, quotedIdentifiers, sha, duplicate=kind=="statement"&&!seen.Add(sha), valid=true, accepted=false, exception=e.GetType().Name, message=e.Message, milliseconds=sw.ElapsedMilliseconds, sql=kind=="statement"?sql:null });
    }
}
foreach(var path in Directory.EnumerateFiles(root,"*.sql",SearchOption.AllDirectories).Order())
{
    var file = Path.GetRelativePath(root,path);
    var sql=File.ReadAllText(path);
    var parsed=parser.Parse(new StringReader(sql),out var errors);
    bool quoted=true;
    if(errors.Count>0)
    {
        var alt = new TSql160Parser(false).Parse(new StringReader(sql),out var otherErrors);
        if(otherErrors.Count==0){parsed=alt;errors=otherErrors;quoted=false;}
    }
    if(errors.Count>0 || parsed is not TSqlScript script)
    {
        var newer = new TSql170Parser(true).Parse(new StringReader(sql),out var newerErrors);
        Emit(new { corpus=label, file, kind="file", valid=false, accepted=(bool?)null, negativeAccepted=checkNegative?(bool?)ModernMsSqlGrammarExample.ParseDocument(sql,SqlDialect.SqlServer).IsSuccess:null, oracleErrors=errors.Select(e=>new {e.Number,e.Offset,e.Line,e.Column,e.Message}), valid170=newerErrors.Count==0, length=sql.Length });
        continue;
    }
    TestSql(file,"file",sql,0,"Script",quoted);
    foreach(var stmt in script.Batches.SelectMany(b=>b.Statements))
    {
        if(stmt.StartOffset<0 || stmt.FragmentLength<=0 || stmt.StartOffset+stmt.FragmentLength>sql.Length) continue;
        var statement=sql.Substring(stmt.StartOffset,stmt.FragmentLength);
        var probe=new TSql160Parser(quoted).Parse(new StringReader(statement),out var statementErrors);
        if(statementErrors.Count>0 || probe is not TSqlScript ss || ss.Batches.Sum(b=>b.Statements.Count)!=1)
        {
            Emit(new {corpus=label,file,kind="statement",offset=stmt.StartOffset,statementType=stmt.GetType().Name,valid=false,accepted=(bool?)null,oracleErrors=statementErrors.Select(e=>new{e.Number,e.Offset,e.Message}),sql=statement});
            continue;
        }
        TestSql(file,"statement",statement,stmt.StartOffset,stmt.GetType().Name,quoted);
    }
    Console.WriteLine(file);
}
