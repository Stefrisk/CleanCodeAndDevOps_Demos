namespace CalculatorApp.Tests;

public class AdvancedCalculatorTheoryTests
{
    [Theory]
    [InlineData("Daniel", true)]
    [InlineData("StudentCalc", false)]
    [InlineData("TI-84 Plus", true)]
    public void OwnerName_IsScientificPropMatches(string owner, bool expectedScientific)
    {
        //Arrange
        var sut = new AdvancedCalculator
        {
            Owner = owner,
            IsScientific = expectedScientific
        };

        //Act
        var actual = sut.IsScientific;

        //Assert
        Assert.Equal(expectedScientific, actual);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithInvalidOwner_CreatesInstanceButOwnerIsInvalid(string invalidOwner)
    {
        // Arrange & Act
        var sut = new AdvancedCalculator { Owner = invalidOwner };

        // Assert - required doesn't validate content, only presence
        Assert.Equal(invalidOwner, sut.Owner);
    }
}