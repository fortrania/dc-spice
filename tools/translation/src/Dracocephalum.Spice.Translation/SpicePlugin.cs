using Dracocephalum.Fortrania.Plugins;

namespace Dracocephalum.Spice.Translation;

/// <summary>
/// What the toolkit's translation needs beyond translating, done as a
/// plugin of Fortrania's while each project of the toolkit is translated:
/// before the files are written, the header NAIF's rules ask for in every
/// one, and the rewrites of the few routines that hold facts of the platform
/// the sources were written for; once they are written, the reports of how
/// the translation lays out its memory, and the toolkit's part of the
/// repository's version.
/// </summary>
/// <remarks>
/// The project that builds a part of the toolkit refers to this one as a
/// plugin, and Fortrania loads it in the translator's process. A file not
/// as a rewrite expects stops the translation with an error at that file,
/// before anything is written: the sources or the translator changed in a
/// way the rewrite has to be told about.
/// </remarks>
public sealed class SpicePlugin : ITranslationPlugin
{
    // The routines whose files are changed before they are written, by
    // name, with what changes each and what its header says of the change.
    // A routine translated for several platforms is a file for each, every
    // one of the routine and changed alike; the file of its name that
    // chooses between them is of no routine, and is left as it is.
    private static readonly Dictionary<string, (Func<string, string> Rewrite, string Description)> Rewrites =
        new(StringComparer.Ordinal)
        {
            [PlatformRewrite.Unit] = (PlatformRewrite.Rewrite, PlatformRewrite.Description),
            [CharacterBaseRewrite.Unit] = (CharacterBaseRewrite.Rewrite, CharacterBaseRewrite.Description),
        };

    // The toolkit's version as the sources translated give it, read before
    // the files are written and kept in the repository's version once they
    // are.
    private string? _toolkitVersion;

    /// <inheritdoc/>
    public void BeforeWrite(TranslationContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _toolkitVersion = context.GeneratedFiles.Count == 0 ? null : ReadToolkitVersion(context);
        if (_toolkitVersion is not { } version)
        {
            return;
        }

        foreach (var file in context.GeneratedFiles)
        {
            try
            {
                var source = file.SourceFile is { } path ? Path.GetFileName(path) : null;
                file.Text = file.Unit is { } unit && Rewrites.TryGetValue(unit, out var rewrite)
                    ? ToolkitHeader.AddTo(rewrite.Rewrite(file.Text), version, file.Unit, source, rewrite.Description)
                    : ToolkitHeader.AddTo(file.Text, version, file.Unit, source);
            }
            catch (RewriteException exception)
            {
                context.Error(exception.Message, file.Path);
            }
        }
    }

    /// <inheritdoc/>
    /// <remarks>
    /// The reports go into the folder of the translated files, which git
    /// ignores with them, and what they sum up to into the build's output.
    /// </remarks>
    public void AfterWrite(TranslationContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (context.Result is not { } result || context.GeneratedFiles.Count == 0)
        {
            return;
        }

        // A file lies in a folder of its source, inside the folder of the
        // translation's files.
        var folder = Path.GetDirectoryName(Path.GetDirectoryName(context.GeneratedFiles[0].Path)) ?? Directory.GetCurrentDirectory();
        foreach (var line in LayoutReport.Write(result, folder))
        {
            Console.WriteLine(line);
        }

        if (_toolkitVersion is { } version)
        {
            KeepVersion(context, folder, version);
        }
    }

    // Reads the version from TKVRSN, found from the first file translated
    // from a source; every project of the toolkit's has its sources in the
    // same tree as the library's.
    private static string? ReadToolkitVersion(TranslationContext context)
    {
        var sourceFile = context.GeneratedFiles.Select(file => file.SourceFile).OfType<string>().FirstOrDefault();
        if ((sourceFile is null ? null : ToolkitVersion.FindRoutineFile(sourceFile)) is not { } routineFile)
        {
            context.Error("No file of TKVRSN, spicelib/tkvrsn.f, lies above the sources translated, to read the toolkit's version from.");
            return null;
        }

        try
        {
            return ToolkitVersion.Read(File.ReadAllText(routineFile));
        }
        catch (RewriteException exception)
        {
            context.Error(exception.Message, routineFile);
            return null;
        }
    }

    // Writes the toolkit's number into the repository's version where it
    // differs. The build that is running read the file before the
    // translation began, so it still carries the number the file had: it is
    // stopped with an error, so that no assembly is made with a version
    // that disagrees with its sources, and the next build, which reads the
    // file as written, translates again and goes through.
    private static void KeepVersion(TranslationContext context, string folder, string version)
    {
        if (ToolkitProps.Find(folder) is not { } path)
        {
            context.Error($"No {ToolkitProps.FileName} lies above {folder}, to keep the toolkit's version in.");
            return;
        }

        try
        {
            var text = File.ReadAllText(path);
            var number = ToolkitVersion.ToNumber(version);
            var kept = ToolkitProps.WithToolkitVersion(text, number);
            if (!string.Equals(kept, text, StringComparison.Ordinal))
            {
                File.WriteAllText(path, kept);
                context.Error($"The sources are of toolkit {version}, and {ToolkitProps.FileName} now says {number}. This build read the version before, so it stops here: build again. By the repository's rule, the rest of a new toolkit's version starts again at 0.0, which is set by hand.", path);
            }
        }
        catch (RewriteException exception)
        {
            context.Error(exception.Message, path);
        }
    }
}
