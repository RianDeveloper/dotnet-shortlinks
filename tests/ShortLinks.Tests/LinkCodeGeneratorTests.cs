using ShortLinks.Application;

namespace ShortLinks.Tests;

public sealed class LinkCodeGeneratorTests
{
    private readonly LinkCodeGenerator _generator = new();

    [Theory]
    [InlineData(7)]
    [InlineData(8)]
    [InlineData(12)]
    public void GenerateCode_produces_expected_length(int length)
    {
        var code = _generator.GenerateCode(length);
        Assert.Equal(length, code.Length);
    }

    [Fact]
    public void GenerateCode_uses_alphanumeric_symbols()
    {
        var code = _generator.GenerateCode(64);
        Assert.Matches("^[A-Za-z0-9]+$", code);
    }

    [Fact]
    public void GenerateCode_throws_when_length_is_not_positive()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _generator.GenerateCode(0));
    }
}
