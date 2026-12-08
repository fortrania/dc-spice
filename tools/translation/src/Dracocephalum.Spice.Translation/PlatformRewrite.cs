using System.Globalization;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace Dracocephalum.Spice.Translation;

/// <summary>
/// Makes each translated copy of <c>ZZPLATFM</c> report what no copy of
/// NAIF's can know. The routine is a table of facts about a platform,
/// stored once, and the toolkit has a copy for each platform, of which the
/// translation takes Linux's as the base and Windows' and the Intel Mac's as
/// its variants: the library runs the one for the system its context is on.
/// The system and the operating system are each copy's own. The compiler,
/// the byte order and the line ending become a choice made when the routine
/// runs: the compiler is Fortrania, the byte order the machine's, and the
/// line ending the one the program writes, so that the toolkit's own check
/// on text files agrees with what the program writes.
/// </summary>
/// <remarks>
/// The values chosen between are the toolkit's own names. What this knows of
/// the toolkit stays here, in a tool, and what it writes is machine-made like
/// the rest of the translation.
/// </remarks>
internal static class PlatformRewrite
{
    /// <summary>The routine's name, which each of its copies' files is of.</summary>
    public const string Unit = "ZZPLATFM";

    /// <summary>What the rewrite changes, in words, for the file's header.</summary>
    public const string Description = "it reports the compiler as Fortrania, the byte order of the machine it runs on and the line ending its program writes, and not those of the platform its sources were written for.";

    // Each fact, by the values a copy of NAIF's may store for it, and what
    // is stored in its place: the first value whose condition holds, the
    // last one otherwise.
    private static readonly (string Fact, string[] Stored, (string Condition, string Value)[] Choices)[] Facts =
    [
        ("the compiler", ["GFORTRAN/64BIT", "INTEL FORTRAN/64BIT"], [("Environment.Is64BitProcess", "FORTRANIA/64BIT"), (string.Empty, "FORTRANIA/32BIT")]),
        ("the byte order", ["LTL-IEEE"], [("BitConverter.IsLittleEndian", "LTL-IEEE"), (string.Empty, "BIG-IEEE")]),
        ("the line ending", ["LF", "CR-LF"], [("_io.NewLine == \"\\r\\n\"", "CR-LF"), ("_io.NewLine == \"\\r\"", "CR"), (string.Empty, "LF")]),
    ];

    /// <summary>Gives the text of a copy of the routine with each fact chosen when it runs.</summary>
    /// <param name="text">A translated copy of the routine.</param>
    /// <returns>The rewritten routine.</returns>
    /// <exception cref="RewriteException">A fact is not stored once, as every copy translated stores it.</exception>
    public static string Rewrite(string text)
    {
        var source = SourceText.From(text);
        var root = CSharpSyntaxTree.ParseText(source).GetRoot();
        var changes = new List<TextChange>();

        foreach (var (fact, stored, choices) in Facts)
        {
            var stores = root.DescendantNodes().OfType<ExpressionStatementSyntax>().Where(statement => IsStoreOfAny(statement, stored)).ToList();
            if (stores.Count != 1)
            {
                throw new RewriteException(string.Create(
                    CultureInfo.InvariantCulture,
                    $"ZZPLATFM stores {fact} {stores.Count} times, as {string.Join(" or ", stored.Select(value => $"'{value}'"))}, where every copy translated stores it once; the rewrite has to be told about the change."));
            }

            var statement = stores[0];
            var arguments = ((InvocationExpressionSyntax)statement.Expression).ArgumentList.Arguments;
            var indent = statement.GetLeadingTrivia().LastOrDefault(trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia)).ToString();
            changes.Add(new TextChange(statement.Span, WriteChoice(choices, arguments[0].ToString(), arguments[1].ToString(), indent)));
        }

        return source.WithChanges(changes).ToString();
    }

    // Whether a statement is Assign(target, length, the address of one of
    // the literals, n).
    private static bool IsStoreOfAny(ExpressionStatementSyntax statement, string[] literals) =>
        statement.Expression is InvocationExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.ValueText: "Assign" } } call
        && call.ArgumentList.Arguments.Count == 4
        && call.ArgumentList.Arguments[2].Expression.ReadTextConstant() is { } constant
        && literals.Contains(constant, StringComparer.Ordinal);

    private static string WriteChoice((string Condition, string Value)[] choices, string target, string length, string indent)
    {
        var text = new StringBuilder();
        for (var index = 0; index < choices.Length; index++)
        {
            var (condition, value) = choices[index];
            var opening = condition.Length == 0 ? "else" : index == 0 ? $"if ({condition})" : $"else if ({condition})";
            text.Append(index == 0 ? string.Empty : "\n" + indent).Append(opening).Append('\n')
                .Append(indent).Append("{\n")
                .Append(indent).Append(CultureInfo.InvariantCulture, $"    Assign({target}, {length}, AddrOf(\"{value}\"u8), {Encoding.ASCII.GetByteCount(value)});\n")
                .Append(indent).Append('}');
        }

        return text.ToString();
    }
}
