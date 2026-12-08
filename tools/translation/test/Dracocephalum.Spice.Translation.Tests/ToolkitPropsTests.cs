using Shouldly;

namespace Dracocephalum.Spice.Translation.Tests;

public class ToolkitPropsTests
{
    private const string Text =
        """
        <Project>
          <PropertyGroup>
            <ToolkitVersion>67</ToolkitVersion>
            <ApiVersion>2</ApiVersion>
            <ReleaseNumber>5</ReleaseNumber>
          </PropertyGroup>
        </Project>
        """;

    [Fact]
    public void WithToolkitVersion_WhenTheNumberChanged_ShouldWriteItAndKeepAllElse()
    {
        // Act
        var text = ToolkitProps.WithToolkitVersion(Text, 68);

        // Assert
        text.ShouldBe(Text.Replace("<ToolkitVersion>67<", "<ToolkitVersion>68<", StringComparison.Ordinal));
    }

    [Fact]
    public void WithToolkitVersion_WhenTheNumberIsTheSame_ShouldChangeNothing()
    {
        // Act & Assert
        ToolkitProps.WithToolkitVersion(Text, 67).ShouldBe(Text);
    }

    [Fact]
    public void WithToolkitVersion_WhenTheFileHasNoToolkitVersion_ShouldRefuse()
    {
        // Act & Assert
        Should.Throw<RewriteException>(() => ToolkitProps.WithToolkitVersion("<Project />\n", 67));
    }
}
