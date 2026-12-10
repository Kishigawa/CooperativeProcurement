using System.Collections.Immutable;
using System.Text.Json;
using CooperativeProcurement.Analyzers.Analyzers;
using Microsoft.Build.Locator;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.MSBuild;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CooperativeProcurement.Analyzers;

internal static class Program
{
    private static async Task<int> Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        var solutionPath = args.Length > 0 ? Path.GetFullPath(args[0]) : FindSolution();
        if (solutionPath is null || !File.Exists(solutionPath))
        {
            Console.Error.WriteLine("Не найден файл CooperativeProcurement.sln. Передайте путь первым аргументом.");
            return 1;
        }

        MSBuildLocator.RegisterDefaults();
        using var workspace = MSBuildWorkspace.Create();
        workspace.WorkspaceFailed += (_, e) => Console.Error.WriteLine(e.Diagnostic.Message);
        var solution = await workspace.OpenSolutionAsync(solutionPath);

        Console.WriteLine("Выберите режим проверки XML-комментариев:");
        Console.WriteLine("1 - Синтаксический (через trivia)");
        Console.WriteLine("2 - Семантический (через SemanticModel)");
        Console.Write("Ваш выбор [1]: ");
        var choice = Console.ReadLine();
        MethodCommentAnalyzer.Mode = choice == "2" ? AnalysisMode.Semantic : AnalysisMode.Syntactic;
        Console.WriteLine($"Режим: {MethodCommentAnalyzer.Mode}");
        await RunCustomAnalyzers(solution);

        var classes = new List<ClassResult>();
        var ifResults = new List<IfResult>();
        var attributes = new List<AttributeResult>();
        var methodResults = new List<MethodResult>();
        var documentResults = new List<object>();

        foreach (var project in solution.Projects)
            foreach (var document in project.Documents)
            {
                if (document.Name.EndsWith(".g.cs", StringComparison.OrdinalIgnoreCase) || document.Name.EndsWith(".designer.cs", StringComparison.OrdinalIgnoreCase)) continue;
                var tree = await document.GetSyntaxTreeAsync();
                if (tree is null) continue;
                var root = await tree.GetRootAsync();
                var walker = new SyntaxTreeWalker();
                walker.Visit(root);
                documentResults.Add(new { Project = project.Name, File = document.FilePath, walker.NodeCount, walker.TokenCount });
                var modelWalker = new ModelWalker(project.Name, document.FilePath ?? document.Name);
                modelWalker.Visit(root);
                classes.AddRange(modelWalker.Classes);
                var ifWalker = new IfWalker();
                ifWalker.Visit(root);
                ifResults.AddRange(ifWalker.Results.Select(x => x with { File = document.Name }));
                var attrWalker = new AttributeWalker();
                attrWalker.Visit(root);
                attributes.AddRange(attrWalker.Results.Select(x => x with { File = document.Name }));
                var complexityWalker = new ComplexityWalker();
                complexityWalker.Visit(root);
                methodResults.AddRange(complexityWalker.Results.Select(x => x with { File = document.Name }));
            }

        Console.WriteLine($"Загружено проектов: {solution.Projects.Count()}");
        Console.WriteLine($"Найдено классов: {classes.Count}");
        Console.WriteLine($"Найдено if-конструкций: {ifResults.Count}");
        Console.WriteLine($"Методов с атрибутами: {attributes.Count}");
        Console.WriteLine($"Проанализировано методов: {methodResults.Count}");
        Console.WriteLine("\nКлассы проекта:");
        foreach (var c in classes.OrderBy(x => x.Namespace).ThenBy(x => x.Name))
            Console.WriteLine($"{c.FullName}: методов {c.Methods}, свойств {c.Properties}, полей {c.Fields}, базовый тип {c.BaseType}");
        Console.WriteLine("\nНайденные HTTP-методы:");
        foreach (var a in attributes.Where(x => x.Attribute.StartsWith("Http", StringComparison.Ordinal)))
            Console.WriteLine($"{a.Class}.{a.Method} - [{a.Attribute}], {a.File}:{a.Line}");
        Console.WriteLine("\nЦикломатическая сложность:");
        foreach (var m in methodResults.OrderByDescending(x => x.Complexity).Take(20))
            Console.WriteLine($"{m.Class}.{m.Method}: {m.Complexity}, строк операторов {m.StatementCount}, {m.File}");

        var output = new { Projects = solution.Projects.Count(), Documents = documentResults, Classes = classes, IfStatements = ifResults, AttributedMethods = attributes, MethodComplexity = methodResults };
        var json = JsonSerializer.Serialize(output, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(Path.Combine(Path.GetDirectoryName(solutionPath)!, "analysis_results.json"), json);
        Console.WriteLine("\nРезультат сохранен в analysis_results.json");
        return 0;
    }

    private static async Task RunCustomAnalyzers(Solution solution)
    {
        Console.WriteLine("\nПроверка XML-комментариев и пользовательских правил:");
        var analyzers = ImmutableArray.Create<DiagnosticAnalyzer>(
            new MethodCommentAnalyzer(),
            new CustomAnalyzer());

        foreach (var project in solution.Projects)
        {
            var compilation = await project.GetCompilationAsync();
            if (compilation is null)
                continue;

            var diagnostics = await compilation.WithAnalyzers(analyzers).GetAnalyzerDiagnosticsAsync();
            Console.WriteLine($"Проект {project.Name}: найдено замечаний {diagnostics.Length}");
            foreach (var diagnostic in diagnostics.OrderBy(d => d.Location.SourceTree?.FilePath)
                         .ThenBy(d => d.Location.GetLineSpan().StartLinePosition.Line))
            {
                var line = diagnostic.Location.GetLineSpan().StartLinePosition.Line + 1;
                var file = Path.GetFileName(diagnostic.Location.SourceTree?.FilePath ?? "");
                Console.WriteLine($"  {diagnostic.Id}: {diagnostic.GetMessage()} ({file}:{line})");
            }
        }
    }

    private static string? FindSolution()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var candidate = Path.Combine(directory.FullName, "CooperativeProcurement.sln");
            if (File.Exists(candidate)) return candidate;
            directory = directory.Parent;
        }
        return Directory.GetFiles(Directory.GetCurrentDirectory(), "CooperativeProcurement.sln", SearchOption.AllDirectories).FirstOrDefault();
    }
}

internal sealed class SyntaxTreeWalker : CSharpSyntaxWalker
{
    public int NodeCount { get; private set; }
    public int TokenCount { get; private set; }
    public override void DefaultVisit(SyntaxNode node) { NodeCount++; base.DefaultVisit(node); }
    public override void VisitToken(SyntaxToken token) { TokenCount++; base.VisitToken(token); }
}

internal sealed class ModelWalker(string project, string file) : CSharpSyntaxWalker
{
    private string _namespace = "global";
    public List<ClassResult> Classes { get; } = new();
    public override void VisitNamespaceDeclaration(NamespaceDeclarationSyntax node) { var old = _namespace; _namespace = node.Name.ToString(); base.VisitNamespaceDeclaration(node); _namespace = old; }
    public override void VisitFileScopedNamespaceDeclaration(FileScopedNamespaceDeclarationSyntax node) { var old = _namespace; _namespace = node.Name.ToString(); base.VisitFileScopedNamespaceDeclaration(node); _namespace = old; }
    public override void VisitClassDeclaration(ClassDeclarationSyntax node)
    {
        var types = node.BaseList?.Types.Select(x => x.ToString()).ToList() ?? new();
        Classes.Add(new ClassResult(project, file, _namespace, node.Identifier.Text, string.Join(".", _namespace, node.Identifier.Text), types.FirstOrDefault() ?? "object", types.Skip(1).ToList(), node.Members.OfType<MethodDeclarationSyntax>().Count(), node.Members.OfType<PropertyDeclarationSyntax>().Count(), node.Members.OfType<FieldDeclarationSyntax>().Sum(x => x.Declaration.Variables.Count), node.GetLocation().GetLineSpan().StartLinePosition.Line + 1));
        base.VisitClassDeclaration(node);
    }
}

internal sealed class IfWalker : CSharpSyntaxWalker
{
    private string _class = ""; private string _method = "";
    public List<IfResult> Results { get; } = new();
    public override void VisitClassDeclaration(ClassDeclarationSyntax node) { var old = _class; _class = node.Identifier.Text; base.VisitClassDeclaration(node); _class = old; }
    public override void VisitMethodDeclaration(MethodDeclarationSyntax node) { var old = _method; _method = node.Identifier.Text; base.VisitMethodDeclaration(node); _method = old; }
    public override void VisitIfStatement(IfStatementSyntax node) { var span = node.GetLocation().GetLineSpan(); Results.Add(new(_class, _method, "", span.StartLinePosition.Line + 1, node.Condition.ToString())); base.VisitIfStatement(node); }
}

internal sealed class AttributeWalker : CSharpSyntaxWalker
{
    private string _class = ""; public List<AttributeResult> Results { get; } = new();
    public override void VisitClassDeclaration(ClassDeclarationSyntax node) { var old = _class; _class = node.Identifier.Text; base.VisitClassDeclaration(node); _class = old; }
    public override void VisitMethodDeclaration(MethodDeclarationSyntax node) { foreach (var a in node.AttributeLists.SelectMany(x => x.Attributes)) { var span = node.GetLocation().GetLineSpan(); Results.Add(new(_class, node.Identifier.Text, "", span.StartLinePosition.Line + 1, a.Name.ToString())); } base.VisitMethodDeclaration(node); }
}

internal sealed class ComplexityWalker : CSharpSyntaxWalker
{
    private string _class = ""; public List<MethodResult> Results { get; } = new();
    public override void VisitClassDeclaration(ClassDeclarationSyntax node) { var old = _class; _class = node.Identifier.Text; base.VisitClassDeclaration(node); _class = old; }
    public override void VisitMethodDeclaration(MethodDeclarationSyntax node) { var counter = new ComplexityCounter(); counter.Visit(node); Results.Add(new(_class, node.Identifier.Text, "", counter.Value, node.Body?.Statements.Count ?? 0)); base.VisitMethodDeclaration(node); }
}

internal sealed class ComplexityCounter : CSharpSyntaxWalker
{
    public int Value { get; private set; } = 1;
    public override void VisitIfStatement(IfStatementSyntax n) { Value++; base.VisitIfStatement(n); }
    public override void VisitForStatement(ForStatementSyntax n) { Value++; base.VisitForStatement(n); }
    public override void VisitForEachStatement(ForEachStatementSyntax n) { Value++; base.VisitForEachStatement(n); }
    public override void VisitWhileStatement(WhileStatementSyntax n) { Value++; base.VisitWhileStatement(n); }
    public override void VisitDoStatement(DoStatementSyntax n) { Value++; base.VisitDoStatement(n); }
    public override void VisitConditionalExpression(ConditionalExpressionSyntax n) { Value++; base.VisitConditionalExpression(n); }
    public override void VisitCaseSwitchLabel(CaseSwitchLabelSyntax n) { Value++; base.VisitCaseSwitchLabel(n); }
    public override void VisitBinaryExpression(BinaryExpressionSyntax n) { if (n.IsKind(SyntaxKind.LogicalAndExpression) || n.IsKind(SyntaxKind.LogicalOrExpression)) Value++; base.VisitBinaryExpression(n); }
}

internal sealed record ClassResult(string Project, string File, string Namespace, string Name, string FullName, string BaseType, List<string> Interfaces, int Methods, int Properties, int Fields, int Line);
internal sealed record IfResult(string Class, string Method, string File, int Line, string Condition);
internal sealed record AttributeResult(string Class, string Method, string File, int Line, string Attribute);
internal sealed record MethodResult(string Class, string Method, string File, int Complexity, int StatementCount);
