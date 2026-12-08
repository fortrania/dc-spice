// SPDX-License-Identifier: Apache-2.0
using System.Text;
using Dracocephalum.Fortrania.Runtime;
using Shouldly;

namespace Dracocephalum.Spice.Toolkit.Tests;

/// <summary>
/// Holds the translation, as it is committed, to compiling and running on
/// whatever machine builds it: a routine that only computes, and one that
/// stores text. What the toolkit computes is checked by its own test
/// program, which the test runner of <c>tools/translation</c> runs.
/// </summary>
public sealed unsafe class SpiceLibTests : IDisposable
{
    // No routine here opens a file, so the context is given no provider.
    private readonly FortranIO _io = new(new FortranIOOptions(), FortranHeap.Native, []);
    private readonly FortranContext _context;

    public SpiceLibTests() => _context = new FortranContext(new FortranContextOptions(), FortranHeap.Native, _io);

    public void Dispose()
    {
        _context.Dispose();
        _io.Dispose();
    }

    [Fact]
    public void VNORM_WhenGivenAVector_ShouldGiveItsLength()
    {
        // Arrange
        var sut = _context.GetOrCreate<SpiceLib>();
        var vector = stackalloc double[] { 3.0, 4.0, 12.0 };

        // Act
        var length = sut.VNORM(vector);

        // Assert
        length.ShouldBe(13.0, 1e-12);
    }

    [Fact]
    public void TKVRSN_WhenAskedForTheToolkit_ShouldGiveTheVersionThatWasTranslated()
    {
        // Arrange
        var sut = _context.GetOrCreate<SpiceLib>();
        var version = stackalloc byte[8];

        // Act
        fixed (byte* item = "TOOLKIT"u8)
        {
            sut.TKVRSN(item, 7, version, 8);
        }

        // Assert: a text shorter than its variable is followed by blanks.
        Encoding.ASCII.GetString(version, 8).ShouldBe("N0067   ");
    }
}
