using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Ejafi.Analyzers;

internal static class SyntaxNodeExtensions
{
    extension(SyntaxNode node)
    {
        public IEnumerable<string> Identifiers =>
            node
                .DescendantTokens()
                .Where(token => token.IsKind(SyntaxKind.IdentifierToken))
                .Select(token => token.ValueText);
    }
}
