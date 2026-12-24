using System.Collections.Immutable;
using System.Composition;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Editing;
using Microsoft.CodeAnalysis.Formatting;

namespace Ejafi.Analyzers.CodeFixes;

[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(AwaitDereferenceCodeFix))]
[Shared]
internal sealed class AwaitDereferenceCodeFix : CodeFixProvider
{
    private const string Title = "Await on its own line";
    private const string LocalName = "result";
    private const int FirstSuffix = 2;

    public override ImmutableArray<string> FixableDiagnosticIds => [AwaitDereferenceAnalyzer.Id];

    public override FixAllProvider? GetFixAllProvider() => null;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken);
        if (root?.FindNode(context.Span, getInnermostNodeForTie: true) is AwaitExpressionSyntax awaitExpression
            && awaitExpression.FirstAncestorOrSelf<StatementSyntax>() is { Parent: BlockSyntax } statement
            && CanRunFirst(awaitExpression, statement))
        {
            context.RegisterCodeFix(
                CodeAction.Create(Title, cancellationToken => MoveAwaitAsync(context.Document, awaitExpression, statement, cancellationToken), Title),
                context.Diagnostics);
        }
    }

    private static bool CanRunFirst(AwaitExpressionSyntax awaitExpression, StatementSyntax statement) =>
        statement is ReturnStatementSyntax or ExpressionStatementSyntax or LocalDeclarationStatementSyntax { Declaration.Variables.Count: 1 }
        && awaitExpression
            .Ancestors()
            .TakeWhile(ancestor => ancestor != statement)
            .All(ancestor => IsAlwaysEvaluated(ancestor, awaitExpression))
        && !statement
            .DescendantNodes()
            .Any(node => node.Span.End <= awaitExpression.SpanStart && HasSideEffects(node));

    private static bool IsAlwaysEvaluated(SyntaxNode ancestor, AwaitExpressionSyntax awaitExpression) =>
        ancestor switch
        {
            AnonymousFunctionExpressionSyntax or QueryExpressionSyntax => false,
            ConditionalExpressionSyntax conditional => conditional.Condition.Contains(awaitExpression),
            ConditionalAccessExpressionSyntax access => access.Expression.Contains(awaitExpression),
            SwitchExpressionSyntax dispatch => dispatch.GoverningExpression.Contains(awaitExpression),
            BinaryExpressionSyntax { RawKind: (int)SyntaxKind.LogicalAndExpression or (int)SyntaxKind.LogicalOrExpression or (int)SyntaxKind.CoalesceExpression } binary =>
                binary.Left.Contains(awaitExpression),
            AssignmentExpressionSyntax { RawKind: (int)SyntaxKind.CoalesceAssignmentExpression } => false,
            _ => true
        };

    private static bool HasSideEffects(SyntaxNode node) =>
        node is InvocationExpressionSyntax
            or BaseObjectCreationExpressionSyntax
            or AwaitExpressionSyntax
            or AssignmentExpressionSyntax
            or PostfixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.PostIncrementExpression or (int)SyntaxKind.PostDecrementExpression }
            or PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.PreIncrementExpression or (int)SyntaxKind.PreDecrementExpression };

    private static string PickLocalName(StatementSyntax statement)
    {
        var scope = statement.FirstAncestorOrSelf<MemberDeclarationSyntax>() ?? statement.SyntaxTree.GetRoot();
        var taken = new HashSet<string>(scope.Identifiers);
        return taken.Contains(LocalName)
            ? Enumerable.Range(FirstSuffix, taken.Count)
                .Select(number => LocalName + number)
                .First(name => !taken.Contains(name))
            : LocalName;
    }

    private static async Task<Document> MoveAwaitAsync(
        Document document,
        AwaitExpressionSyntax awaitExpression,
        StatementSyntax statement,
        CancellationToken cancellationToken)
    {
        var localName = PickLocalName(statement);
        var editor = await DocumentEditor.CreateAsync(document, cancellationToken);
        var local = editor.Generator
            .LocalDeclarationStatement(localName, awaitExpression.WithoutTrivia())
            .WithLeadingTrivia(statement.GetLeadingTrivia())
            .WithAdditionalAnnotations(Formatter.Annotation);
        var rewritten = statement
            .ReplaceNode(FindOutermostParentheses(awaitExpression), SyntaxFactory.IdentifierName(localName))
            .WithLeadingTrivia()
            .WithAdditionalAnnotations(Formatter.Annotation);
        editor.InsertBefore(statement, local);
        editor.ReplaceNode(statement, rewritten);
        return await FormatAsync(editor.GetChangedDocument(), FindLineEnding(editor.OriginalRoot), cancellationToken);
    }

    private static async Task<Document> FormatAsync(Document document, string? lineEnding, CancellationToken cancellationToken)
    {
        var options = await document.GetOptionsAsync(cancellationToken);
        return await Formatter.FormatAsync(
            document,
            Formatter.Annotation,
            lineEnding is null ? options : options.WithChangedOption(FormattingOptions.NewLine, LanguageNames.CSharp, lineEnding),
            cancellationToken);
    }

    private static string? FindLineEnding(SyntaxNode root) =>
        root
            .DescendantTrivia()
            .Where(trivia => trivia.IsKind(SyntaxKind.EndOfLineTrivia))
            .Select(trivia => trivia.ToString())
            .FirstOrDefault();

    private static ExpressionSyntax FindOutermostParentheses(ExpressionSyntax expression) =>
        expression.Parent is ParenthesizedExpressionSyntax parentheses
            ? FindOutermostParentheses(parentheses)
            : expression;
}
