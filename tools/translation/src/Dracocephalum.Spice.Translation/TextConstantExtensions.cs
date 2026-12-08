using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Dracocephalum.Spice.Translation;

/// <summary>
/// Reads which character constant a translated expression is the address
/// of, in either form the translation has: the constant written where it
/// is used, <c>AddrOf("PC"u8)</c>, which is also what a rewrite writes; or
/// a place in the library's block of constants with the constant noted
/// beside it, <c>_text + 1234 /* "PC" */</c>.
/// </summary>
internal static class TextConstantExtensions
{
    private const string NoteStart = "/* \"";
    private const string NoteEnd = "\" */";

    /// <summary>Gives the constant an expression is the address of, or null where it is not one.</summary>
    /// <remarks>
    /// A note is read as it stands, which is the constant itself for one
    /// without a quotation mark or a backslash; no rewrite here looks for
    /// one that has either.
    /// </remarks>
    public static string? ReadTextConstant(this ExpressionSyntax expression)
    {
        if (expression is InvocationExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.ValueText: "AddrOf" } } address)
        {
            return address.ArgumentList.Arguments is [{ Expression: LiteralExpressionSyntax value }] ? value.Token.ValueText : null;
        }

        foreach (var trivia in expression.GetTrailingTrivia())
        {
            var note = trivia.ToString();
            if (trivia.IsKind(SyntaxKind.MultiLineCommentTrivia)
                && note.StartsWith(NoteStart, StringComparison.Ordinal)
                && note.EndsWith(NoteEnd, StringComparison.Ordinal)
                && note.Length >= NoteStart.Length + NoteEnd.Length)
            {
                return note[NoteStart.Length..^NoteEnd.Length];
            }
        }

        return null;
    }
}
