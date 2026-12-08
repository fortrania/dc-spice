using Shouldly;

namespace Dracocephalum.Spice.Translation.Tests;

public sealed class ToolkitVersionTests : IDisposable
{
    // A routine of TKVRSN's shape, written for the test: a comment that
    // names a version, a text of another form stored first, then the
    // version.
    private const string Routine =
        """
              SUBROUTINE VERSION ( ITEM, VERSTR )
        C     VERSTR = 'N0001' would be the version, were this no comment.
              CHARACTER*(*) ITEM
              CHARACTER*(*) VERSTR
              VERSTR = 'Unknown item.'
              IF ( ITEM .EQ. 'TOOLKIT' ) THEN
                 verstr  =  'N0068'
              END IF
              END
        """;

    private readonly string _folder = Path.Combine(AppContext.BaseDirectory, "version-" + Guid.NewGuid().ToString("N"));

    public ToolkitVersionTests() => Directory.CreateDirectory(_folder);

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    [Fact]
    public void Read_WhenTheRoutineStoresAVersion_ShouldGiveTheOneOfTheToolkitsForm()
    {
        // Act
        var version = ToolkitVersion.Read(Routine);

        // Assert
        version.ShouldBe("N0068");
    }

    [Fact]
    public void Read_WhenTheRoutineStoresNoVersion_ShouldRefuse()
    {
        // Act & Assert
        Should.Throw<RewriteException>(() => ToolkitVersion.Read("      VERSTR = 'Unknown item.'\n      END\n"));
    }

    [Fact]
    public void ToNumber_WhenGivenAVersion_ShouldGiveItsNumber()
    {
        // Act & Assert
        ToolkitVersion.ToNumber("N0067").ShouldBe(67);
    }

    [Fact]
    public void FindRoutineFile_WhenTheSourceIsOfAnotherLibrary_ShouldFindTheRoutineBesideIt()
    {
        // Arrange
        var library = Directory.CreateDirectory(Path.Combine(_folder, "src", "spicelib")).FullName;
        var other = Directory.CreateDirectory(Path.Combine(_folder, "src", "testutil")).FullName;
        var routine = Path.Combine(library, "tkvrsn.f");
        var source = Path.Combine(other, "example.f");
        File.WriteAllText(routine, Routine);

        // Act
        var found = ToolkitVersion.FindRoutineFile(source);

        // Assert
        found.ShouldBe(routine);
    }

    [Fact]
    public void FindRoutineFile_WhenNoneLiesAbove_ShouldGiveNull()
    {
        // Act & Assert
        ToolkitVersion.FindRoutineFile(Path.Combine(_folder, "src", "testutil", "example.f")).ShouldBeNull();
    }
}
