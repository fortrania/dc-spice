using System.Globalization;

namespace Dracocephalum.Spice.Translation;

/// <summary>
/// Reads which toolkit a translation is made from, as its sources say it
/// themselves: <c>TKVRSN</c>, the routine a program calls to learn the
/// toolkit's version, stores it as a text constant, N0067 for the toolkit
/// translated today. The header of every translated file names it, and the
/// version of what this repository publishes begins with its number, so
/// that neither can disagree with the sources.
/// </summary>
internal static class ToolkitVersion
{
    // Where TKVRSN lies, from the folder that holds the toolkit's libraries
    // and programs, each in a folder of its own.
    private static readonly string RoutinePath = Path.Combine("spicelib", "tkvrsn.f");

    /// <summary>
    /// Finds the file of <c>TKVRSN</c> from that of any routine of the
    /// toolkit's, the test program's included, by the folders above it.
    /// </summary>
    /// <param name="sourceFile">The path of a FORTRAN file of the toolkit's.</param>
    /// <returns>The path of the routine's file, or null where none lies above the file given.</returns>
    public static string? FindRoutineFile(string sourceFile)
    {
        for (var folder = Path.GetDirectoryName(Path.GetFullPath(sourceFile)); folder is not null; folder = Path.GetDirectoryName(folder))
        {
            var path = Path.Combine(folder, RoutinePath);
            if (File.Exists(path))
            {
                return path;
            }
        }

        return null;
    }

    /// <summary>Reads the version <c>TKVRSN</c> gives.</summary>
    /// <param name="text">The FORTRAN text of the routine.</param>
    /// <returns>The version as the toolkit writes it, N and four digits: N0067.</returns>
    /// <exception cref="RewriteException">The routine stores no version of that form.</exception>
    public static string Read(string text)
    {
        // The routine stores the version into VERSTR where asked for the
        // toolkit's, and a text of another form where asked for an item it
        // does not know: the version is the one stored of the toolkit's form.
        foreach (var line in text.ReplaceLineEndings("\n").Split('\n'))
        {
            if (line.Length == 0 || line[0] is 'C' or 'c' or '*' or '!')
            {
                continue;
            }

            var statement = line.AsSpan().Trim();
            if (!statement.StartsWith("VERSTR", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var value = statement["VERSTR".Length..].TrimStart();
            if (value is not ['=', .. var assigned])
            {
                continue;
            }

            value = assigned.TrimStart();
            if (value is ['\'', .. var quoted] && quoted.IndexOf('\'') is var end and > 0 && IsVersion(quoted[..end]))
            {
                return quoted[..end].ToString();
            }
        }

        throw new RewriteException("TKVRSN stores no version of the toolkit's form, N and four digits, to name the toolkit translated by.");
    }

    /// <summary>Gives the number of a version of the toolkit's: 67 for N0067.</summary>
    /// <param name="version">A version as <see cref="Read"/> gives it.</param>
    /// <returns>The number.</returns>
    public static int ToNumber(string version) => int.Parse(version.AsSpan(1), NumberStyles.None, CultureInfo.InvariantCulture);

    private static bool IsVersion(ReadOnlySpan<char> text) =>
        text is ['N', var first, var second, var third, var fourth]
        && char.IsAsciiDigit(first) && char.IsAsciiDigit(second) && char.IsAsciiDigit(third) && char.IsAsciiDigit(fourth);
}
