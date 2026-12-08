using Microsoft.CodeAnalysis.CSharp;
using Shouldly;

namespace Dracocephalum.Spice.Translation.Tests;

public class TextConstantExtensionsTests
{
    [Theory]
    [InlineData("AddrOf(\"PC\"u8)", "PC")]
    [InlineData("_text + 1234 /* \"PC\" */", "PC")]
    [InlineData("_text /* \"SPICE(INCOMPATIBLEEOL)\" */", "SPICE(INCOMPATIBLEEOL)")]
    [InlineData("_text + 8 /* \" \" */", " ")]
    public void ReadTextConstant_WhenAnExpressionIsTheAddressOfAConstant_ShouldGiveTheConstantInEitherForm(string expression, string expected)
    {
        // Arrange: as an argument, where a note stands before the comma.
        var parsed = SyntaxFactory.ParseExpression($"Assign(target, 32, {expression}, 2)");
        var argument = ((Microsoft.CodeAnalysis.CSharp.Syntax.InvocationExpressionSyntax)parsed).ArgumentList.Arguments[2].Expression;

        // Act
        var constant = argument.ReadTextConstant();

        // Assert
        constant.ShouldBe(expected);
    }

    [Theory]
    [InlineData("_text + 1234")]
    [InlineData("_text + 1234 /* not a constant */")]
    [InlineData("Other(\"PC\"u8)")]
    [InlineData("name")]
    public void ReadTextConstant_WhenAnExpressionIsNotOne_ShouldGiveNothing(string expression)
    {
        // Arrange
        var parsed = SyntaxFactory.ParseExpression($"Assign(target, 32, {expression}, 2)");
        var argument = ((Microsoft.CodeAnalysis.CSharp.Syntax.InvocationExpressionSyntax)parsed).ArgumentList.Arguments[2].Expression;

        // Act
        var constant = argument.ReadTextConstant();

        // Assert
        constant.ShouldBeNull();
    }
}
