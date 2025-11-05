namespace CalculatorApp.Tests;

public class StringServiceTests
{
    [Fact]
    public void Greet_IsExact()
    {
        var sut = new StringService();
        var expected = "Hello World";
        var actual = sut.Greet();
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Echo_IgnoresCase()
    {
        var sut = new StringService();
        string expected = "test";
        var actual = sut.Echo("TEST");
        Assert.Equal(expected, actual, true);
    }

    [Fact]
    public void Greet_ContainsHello()
    {
        var sut = new StringService();
        var actual = sut.Greet();
        Assert.Contains("Hello", actual);
    }

    [Fact]
    public void Greet_EndsWithWorld()
    {
        var sut = new StringService();
        var actual = sut.Greet();
        Assert.EndsWith("World", actual);
    }

    [Fact]
    public void Echo_MatchesPattern()
    {
        var sut = new StringService();
        var actual = sut.Echo("Test_123");
        Assert.Matches(@"^\w+$", actual);
    }
}