using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CooperativeProcurement.Analyzers.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class MethodCommentAnalyzer : DiagnosticAnalyzer
{
    public const string DiagnosticId = "CP001";
    private const string Category = "Documentation";

    private static readonly DiagnosticDescriptor Rule = new(
        DiagnosticId,
        "Публичные методы должны иметь XML-комментарии",
        "Метод '{0}' не содержит XML-комментарий с тегом summary",
        Category,
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: "Документируйте доступные извне методы с помощью XML-комментариев.");

    public static AnalysisMode Mode { get; set; } = AnalysisMode.Syntactic;

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(AnalyzeMethod, SyntaxKind.MethodDeclaration);
    }

    private static void AnalyzeMethod(SyntaxNodeAnalysisContext context)
    {
        var method = (MethodDeclarationSyntax)context.Node;
        if (Mode == AnalysisMode.Semantic)
        {
            var symbol = context.SemanticModel.GetDeclaredSymbol(method);
            if (symbol is null || symbol.IsOverride || !IsVisible(symbol.DeclaredAccessibility))
                return;

            if (!string.IsNullOrWhiteSpace(symbol.GetDocumentationCommentXml()))
                return;
        }
        else
        {
            var modifiers = method.Modifiers;
            var visible = modifiers.Any(SyntaxKind.PublicKeyword)
                || modifiers.Any(SyntaxKind.ProtectedKeyword)
                || modifiers.Any(SyntaxKind.InternalKeyword);
            if (!visible || modifiers.Any(SyntaxKind.OverrideKeyword) || HasSummary(method))
                return;
        }

        context.ReportDiagnostic(Diagnostic.Create(Rule, method.Identifier.GetLocation(), method.Identifier.ValueText));
    }

    private static bool IsVisible(Accessibility accessibility) => accessibility is
        Accessibility.Public or Accessibility.Protected or Accessibility.Internal
        or Accessibility.ProtectedOrInternal or Accessibility.ProtectedAndInternal;

    private static bool HasSummary(MethodDeclarationSyntax method)
    {
        foreach (var trivia in method.GetLeadingTrivia())
        {
            if (trivia.GetStructure() is not DocumentationCommentTriviaSyntax documentation)
                continue;

            if (documentation.Content.OfType<XmlElementSyntax>()
                .Any(element => element.StartTag.Name.ToString() == "summary"))
                return true;
        }

        return false;
    }
}
