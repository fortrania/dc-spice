using System.Globalization;

namespace Dracocephalum.Spice.Translation;

/// <summary>
/// Keeps the toolkit's part of the version in <c>libraries/Toolkit.props</c>,
/// the build properties every library built on the toolkit shares, its
/// version first, in step with the sources translated. Only that part is
/// written: the rest of the file is this repository's own and is changed by
/// hand.
/// </summary>
internal static class ToolkitProps
{
    /// <summary>The file's name; it lies in the folder of the libraries.</summary>
    public const string FileName = "Toolkit.props";

    private const string Start = "<ToolkitVersion>";
    private const string End = "</ToolkitVersion>";

    /// <summary>Finds the file in a folder or the nearest folder above it.</summary>
    /// <param name="folder">The folder to look from.</param>
    /// <returns>The file's path, or null where there is none.</returns>
    public static string? Find(string folder)
    {
        for (var current = Path.GetFullPath(folder); current is not null; current = Path.GetDirectoryName(current))
        {
            var path = Path.Combine(current, FileName);
            if (File.Exists(path))
            {
                return path;
            }
        }

        return null;
    }

    /// <summary>Gives the file's text with the toolkit's part of the version set, and all else as it was.</summary>
    /// <param name="text">The file's text.</param>
    /// <param name="number">The toolkit's number, 67 for N0067.</param>
    /// <returns>The text, equal to the one given where the number was already that.</returns>
    /// <exception cref="RewriteException">The file has no property for the toolkit's part.</exception>
    public static string WithToolkitVersion(string text, int number)
    {
        var start = text.IndexOf(Start, StringComparison.Ordinal);
        var end = start < 0 ? -1 : text.IndexOf(End, start, StringComparison.Ordinal);
        if (end < 0)
        {
            throw new RewriteException($"{FileName} has no ToolkitVersion property to keep the toolkit's version in.");
        }

        start += Start.Length;
        return string.Concat(text.AsSpan(0, start), number.ToString(CultureInfo.InvariantCulture), text.AsSpan(end));
    }
}
