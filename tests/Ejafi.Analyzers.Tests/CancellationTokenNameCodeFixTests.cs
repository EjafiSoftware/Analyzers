using Ejafi.Analyzers.CodeFixes;

namespace Ejafi.Analyzers.Tests;

public sealed class CancellationTokenNameCodeFixTests
{
    [Fact]
    public async Task Fix_RenamesParameterAndItsUses_ByDefault() =>
        await CodeFixVerifier<CancellationTokenNameAnalyzer, CancellationTokenNameCodeFix>.VerifyAsync(
            """
            using System.Threading;

            public class Subject
            {
                public bool Run(CancellationToken {|EJ1004:ct|}) => ct.IsCancellationRequested;

                public bool Call() => Run(ct: default);
            }
            """,
            """
            using System.Threading;

            public class Subject
            {
                public bool Run(CancellationToken cancellationToken) => cancellationToken.IsCancellationRequested;

                public bool Call() => Run(cancellationToken: default);
            }
            """);

    [Fact]
    public async Task Fix_IsNotOffered_WhenNameIsTaken()
    {
        const string Source = """
            using System.Threading;

            public class Subject
            {
                public bool Run(CancellationToken {|EJ1004:ct|})
                {
                    var cancellationToken = ct;
                    return cancellationToken.IsCancellationRequested;
                }
            }
            """;

        await CodeFixVerifier<CancellationTokenNameAnalyzer, CancellationTokenNameCodeFix>.VerifyAsync(Source, Source);
    }
}
