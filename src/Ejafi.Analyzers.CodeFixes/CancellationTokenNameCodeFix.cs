using System.Collections.Immutable;
using System.Composition;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Rename;

namespace Ejafi.Analyzers.CodeFixes;

[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(CancellationTokenNameCodeFix))]
[Shared]
internal sealed class CancellationTokenNameCodeFix : CodeFixProvider
{
    private const string Title = $"Rename to {CancellationTokenNameAnalyzer.ExpectedName}";

    public override ImmutableArray<string> FixableDiagnosticIds => [CancellationTokenNameAnalyzer.Id];

    public override FixAllProvider? GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken);
        if (root?.FindNode(context.Span) is ParameterSyntax { Parent.Parent: { } owner } parameter && !IsNameTaken(owner))
        {
            context.RegisterCodeFix(
                CodeAction.Create(Title, cancellationToken => RenameAsync(context.Document, parameter, cancellationToken), Title),
                context.Diagnostics);
        }
    }

    private static bool IsNameTaken(SyntaxNode owner) =>
        owner
            .DescendantTokens()
            .Any(token => token.IsKind(SyntaxKind.IdentifierToken) && token.ValueText == CancellationTokenNameAnalyzer.ExpectedName);

    private static async Task<Solution> RenameAsync(Document document, ParameterSyntax parameter, CancellationToken cancellationToken)
    {
        var solution = document.Project.Solution;
        var model = await document.GetSemanticModelAsync(cancellationToken);
        var symbol = model?.GetDeclaredSymbol(parameter, cancellationToken);
        return symbol is null
            ? solution
            : await Renamer.RenameSymbolAsync(solution, symbol, new SymbolRenameOptions(), CancellationTokenNameAnalyzer.ExpectedName, cancellationToken);
    }
}
