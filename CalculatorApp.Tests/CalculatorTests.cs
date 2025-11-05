namespace CalculatorApp.Tests;

public class CalculatorTests
{
    private readonly Calculator _sut = new();
    
    [Fact]
    public void Add_TwoPlusTwo_ReturnsFour()
    {
        //Arrange - förbered testdata och objekt
        // var sut = new Calculator();
        
        int a = 2;
        int b = 2;
        int expected = 4;

        //Act
        int actual = _sut.Add(a, b);

        //Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Subtract_FiveMinusThree_ReturnsTwo()
    {
        //Arrange
        // var sut = new Calculator();
        int a = 5;
        int b = 3;
        int expected = 2;

        //Act
        int actual = _sut.Subtract(a, b);

        //Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Multiply_ThreeTimesFour_ReturnsTwelve()
    {
        //Arrange
        // Calculator sut = new();
        int a = 3;
        int b = 4;
        int expected = 12;

        //Act
        int actual = _sut.Multiply(a, b);

        //Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Divide_SixDividedByTwo_ReturnsThree()
    {
        //Arrange
        // var sut = new Calculator();
        int a = 6;
        int b = 2;
        double expected = 3;

        //Act
        double actual = _sut.Divide(a, b);

        //Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Divide_ByZero_ThrowsDivideByZeroException()
    {
        //Arrange
        // var sut = new Calculator();
        int a = 5;
        int b = 0;
       
        //Assert
        Assert.Throws<DivideByZeroException>(() => _sut.Divide(a, b));
    }

    [Theory]
    [InlineData(3, 2, 5)]
    [InlineData(1, 2, 3)]
    [InlineData(57, 13, 70)]
    public void CanAdd(int a, int b, int sum)
    {
        //Arrange
        var expected = sum;

        //Act
        var actual = _sut.Add(a, b);

        //Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(10, 2, 5)]
    [InlineData(9, 3, 3)]
    [InlineData(7, 1, 7)]
    //It is preferable to test this in a separate test method
    [InlineData(5, 0, double.NaN)]
    public void CanDivide(int a, int b, double expected)
    {
        if (b == 0 || expected is Double.NaN)
        {
            Assert.Throws<DivideByZeroException>(() => _sut.Divide(a, b));
        }
        else
        {
            var result = _sut.Divide(a, b);
            Assert.Equal(expected, result);
        }
    }        
}