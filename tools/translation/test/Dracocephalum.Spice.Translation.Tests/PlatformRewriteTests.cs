using Shouldly;

namespace Dracocephalum.Spice.Translation.Tests;

public class PlatformRewriteTests
{
    // Made up for the test, in the shape the translator gives a table that
    // is filled once: one store of a constant to each place.
    private const string Table =
        """
        public void TABLE(byte* key, int key_len)
        {
            if (first)
            {
                Assign(names, 32, AddrOf("SYSTEM"u8), 6);
                Assign(values, 32, AddrOf("PC"u8), 2);
                Assign(values + 1 * 32, 32, AddrOf("LINUX"u8), 5);
                Assign(values + 2 * 32, 32, AddrOf("GFORTRAN/64BIT"u8), 14);
                Assign(values + 3 * 32, 32, AddrOf("LTL-IEEE"u8), 8);
                Assign(values + 4 * 32, 32, AddrOf("LF"u8), 2);
                Assign(values + 5 * 32, 32, AddrOf("BIG-IEEE LTL-IEEE"u8), 17);
            }
        }
        """;

    [Fact]
    public void Rewrite_WhenTheTableHoldsTheFactsOfThePlatformTranslated_ShouldChooseEachWhenItRuns()
    {
        // Act
        var rewritten = PlatformRewrite.Rewrite(Table.ReplaceLineEndings("\n"));

        // Assert
        rewritten.ShouldContain(
            """
                    if (_io.NewLine == "\r\n")
                    {
                        Assign(values + 4 * 32, 32, AddrOf("CR-LF"u8), 5);
                    }
                    else if (_io.NewLine == "\r")
                    {
                        Assign(values + 4 * 32, 32, AddrOf("CR"u8), 2);
                    }
                    else
                    {
                        Assign(values + 4 * 32, 32, AddrOf("LF"u8), 2);
                    }
            """.ReplaceLineEndings("\n"),
            Case.Sensitive);
        rewritten.ShouldContain("if (BitConverter.IsLittleEndian)\n        {\n            Assign(values + 3 * 32, 32, AddrOf(\"LTL-IEEE\"u8), 8);");
        rewritten.ShouldContain("Assign(values + 3 * 32, 32, AddrOf(\"BIG-IEEE\"u8), 8);");
        rewritten.ShouldContain("if (Environment.Is64BitProcess)\n        {\n            Assign(values + 2 * 32, 32, AddrOf(\"FORTRANIA/64BIT\"u8), 15);");
        rewritten.ShouldNotContain("GFORTRAN");
    }

    [Fact]
    public void Rewrite_WhenACopyNamesItsSystem_ShouldLeaveTheNameAsTheCopyHasIt()
    {
        // Act
        var rewritten = PlatformRewrite.Rewrite(Table.ReplaceLineEndings("\n"));

        // Assert
        rewritten.ShouldContain("Assign(values, 32, AddrOf(\"PC\"u8), 2);");
        rewritten.ShouldContain("Assign(values + 1 * 32, 32, AddrOf(\"LINUX\"u8), 5);");
        rewritten.ShouldNotContain("OperatingSystem.");
    }

    [Fact]
    public void Rewrite_WhenTheCopyIsWindows_ShouldChooseTheSameFactsFromItsOwnValues()
    {
        // Arrange: the Windows copy, whose compiler is Intel's and whose
        // lines end in a carriage return and a line feed.
        var windows = Table.ReplaceLineEndings("\n")
            .Replace("AddrOf(\"LINUX\"u8), 5", "AddrOf(\"MICROSOFT WINDOWS\"u8), 17", StringComparison.Ordinal)
            .Replace("AddrOf(\"GFORTRAN/64BIT\"u8), 14", "AddrOf(\"INTEL FORTRAN/64BIT\"u8), 19", StringComparison.Ordinal)
            .Replace("AddrOf(\"LF\"u8), 2", "AddrOf(\"CR-LF\"u8), 5", StringComparison.Ordinal);

        // Act
        var rewritten = PlatformRewrite.Rewrite(windows);

        // Assert
        rewritten.ShouldContain("Assign(values + 1 * 32, 32, AddrOf(\"MICROSOFT WINDOWS\"u8), 17);");
        rewritten.ShouldContain("if (_io.NewLine == \"\\r\\n\")\n        {\n            Assign(values + 4 * 32, 32, AddrOf(\"CR-LF\"u8), 5);");
        rewritten.ShouldContain("AddrOf(\"FORTRANIA/64BIT\"u8), 15);");
        rewritten.ShouldNotContain("INTEL FORTRAN");
    }

    [Fact]
    public void Rewrite_WhenAValueStandsForNoFactOfThePlatform_ShouldLeaveItAlone()
    {
        // Act
        var rewritten = PlatformRewrite.Rewrite(Table.ReplaceLineEndings("\n"));

        // Assert
        rewritten.ShouldContain("Assign(names, 32, AddrOf(\"SYSTEM\"u8), 6);");
        rewritten.ShouldContain("Assign(values + 5 * 32, 32, AddrOf(\"BIG-IEEE LTL-IEEE\"u8), 17);");
    }

    [Theory]
    [InlineData("Assign(values + 4 * 32, 32, AddrOf(\"LF\"u8), 2);", "")]
    [InlineData("Assign(values + 4 * 32, 32, AddrOf(\"LF\"u8), 2);", "Assign(values + 4 * 32, 32, AddrOf(\"LF\"u8), 2);\n        Assign(values + 4 * 32, 32, AddrOf(\"CR-LF\"u8), 5);")]
    public void Rewrite_WhenAFactIsNotStoredOnce_ShouldRefuseAndSaySo(string store, string replacement)
    {
        // Act & Assert
        Should.Throw<RewriteException>(() => PlatformRewrite.Rewrite(Table.ReplaceLineEndings("\n").Replace(store, replacement, StringComparison.Ordinal)))
            .Message.ShouldContain("stores the line ending");
    }

    [Fact]
    public void Rewrite_WhenConstantsAreInTheLibrarysBlock_ShouldChooseTheSameFactsAndLeaveTheOthersWhereTheyAre()
    {
        // Act
        var rewritten = PlatformRewrite.Rewrite(ToBlockForm(Table));

        // Assert
        rewritten.ShouldContain("if (BitConverter.IsLittleEndian)\n        {\n            Assign(values + 3 * 32, 32, AddrOf(\"LTL-IEEE\"u8), 8);");
        rewritten.ShouldContain("Assign(values + 1 * 32, 32, _text + 8 /* \"LINUX\" */, 5);");
        rewritten.ShouldContain("Assign(names, 32, _text + 8 /* \"SYSTEM\" */, 6);");
        rewritten.ShouldContain("Assign(values + 5 * 32, 32, _text + 8 /* \"BIG-IEEE LTL-IEEE\" */, 17);");
        rewritten.ShouldNotContain("/* \"LF\" */");
    }

    // The fixture as a translation writes it that keeps a library's
    // constants in one block: a place, with the constant noted beside it.
    private static string ToBlockForm(string text) =>
        System.Text.RegularExpressions.Regex.Replace(text.ReplaceLineEndings("\n"), "AddrOf\\((\"[^\"]*\")u8\\)", "_text + 8 /* $1 */");
}
