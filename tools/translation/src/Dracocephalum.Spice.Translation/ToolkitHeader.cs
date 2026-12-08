namespace Dracocephalum.Spice.Translation;

/// <summary>
/// Adds to a translated file what NAIF's rules ask of code made from the
/// toolkit: that it is a machine translation, of which routine and version,
/// that it is not a product of NASA, Caltech/JPL or NAIF and NAIF does not
/// support it, and which terms apply. The lines go inside the file's auto-generated block, after
/// what the translator wrote there, so that the block still opens the file
/// and says that the file is generated.
/// </summary>
internal static class ToolkitHeader
{
    /// <summary>
    /// The tag every translated file carries, which says whose terms apply
    /// to it: NAIF's rules, which have no identifier of SPDX's own. It is
    /// the one <c>.agentics.yaml</c> declares for the toolkit's component.
    /// </summary>
    public const string Tag = "LicenseRef-NAIF-Rules";

    private const string Marker = "// Machine translation";
    private const string End = "// </auto-generated>";

    /// <summary>
    /// Gives a translated file's text with the header added, or the text as
    /// it is where the header is there already, so that running twice
    /// changes nothing.
    /// </summary>
    /// <param name="text">The text of a file the translator wrote.</param>
    /// <param name="version">The version of the toolkit translated, as its sources give it: N0067.</param>
    /// <param name="unit">The program unit the file translates; null for a file of the library's own, which the header calls part of the toolkit.</param>
    /// <param name="source">The name of the FORTRAN file the unit was read from.</param>
    /// <param name="changes">
    /// What a later step changed in the file, in words, for the reader; the
    /// toolkit's terms ask for a changed routine to say so. Null where
    /// nothing was changed.
    /// </param>
    /// <returns>The text with the header.</returns>
    /// <exception cref="RewriteException">The text has no auto-generated block to put the header in.</exception>
    public static string AddTo(string text, string version, string? unit, string? source, string? changes = null)
    {
        if (text.Contains(Marker, StringComparison.Ordinal))
        {
            return text;
        }

        var end = text.IndexOf(End, StringComparison.Ordinal);
        if (end < 0)
        {
            throw new RewriteException("The file has no auto-generated block to put the toolkit's header in.");
        }

        var lines = new List<string>
        {
            "// SPDX-License-Identifier: " + Tag,
            unit is not null
                ? $"// Machine translation of {unit}, from {source}, of NASA's SPICE Toolkit {version}."
                : $"// Machine translation of part of NASA's SPICE Toolkit {version}.",
            "// It is not a product of NASA, of Caltech/JPL or of NAIF, the Navigation and",
            "// Ancillary Information Facility that maintains the toolkit, and NAIF does",
            "// not support it: questions about it go to the repository it is kept in,",
            "// and not to NASA or NAIF. The toolkit's rules apply to it, and not the",
            "// licence of that repository; see the LICENSE.md that comes with it.",
        };

        if (changes is not null)
        {
            lines.Add("// Changed after translation by Dracocephalum.Spice.Translation: " + changes);
        }

        return text.Insert(end, string.Concat(lines.Select(line => line + "\n")));
    }
}
