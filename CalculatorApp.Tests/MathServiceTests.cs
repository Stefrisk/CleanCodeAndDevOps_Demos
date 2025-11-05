namespace CalculatorApp.Tests;

public class MathServiceTests
{
    [Fact]
    public void Add_ReturnsSum()
    {
        var sut = new MathService();
        int a = 3;
        int b = 2;
        var expected = 5;
        var actual = sut.Add(a, b);
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Pi_isCloseEnough()
    {
        var sut = new MathService();
        var expected = 3.14;
        var actual = sut.GetPi();
        Assert.Equal(expected, actual, 2);
    }

    [Fact]
    public void Sum_IsInRange()
    {
        var sut = new MathService();
        var actual = sut.Add(2, 3);
        Assert.InRange(actual, 4, 6);
    }
}