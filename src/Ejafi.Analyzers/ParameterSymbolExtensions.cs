using Microsoft.CodeAnalysis;

namespace Ejafi.Analyzers;

internal static class ParameterSymbolExtensions
{
    extension(IParameterSymbol parameter)
    {
        public bool IsCancellationToken => parameter.Type.IsNamed("System.Threading", "CancellationToken");
    }
}
