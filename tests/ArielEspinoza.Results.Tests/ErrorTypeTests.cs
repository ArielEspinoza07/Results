namespace ArielEspinoza.Results.Tests;

public class ErrorTypeTests
{
    [Theory]
    [InlineData(400)]
    [InlineData(429)]
    [InlineData(599)]
    public void Constructor_ShouldAcceptClientAndServerErrorStatusCodes(int statusCode)
    {
        var type = new ErrorType("Custom", statusCode);

        Assert.Equal(statusCode, type.StatusCode);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(200)]
    [InlineData(302)]
    [InlineData(399)]
    [InlineData(600)]
    public void Constructor_ShouldThrow_WhenStatusCodeIsNotAnErrorStatusCode(int statusCode)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => new ErrorType("Custom", statusCode));

        Assert.Contains("between 400 and 599", ex.Message);
    }

    [Fact]
    public void With_ShouldThrow_WhenStatusCodeIsNotAnErrorStatusCode()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ErrorType.NotFound with { StatusCode = 200 });
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_ShouldThrow_WhenNameIsEmpty(string name)
    {
        Assert.Throws<ArgumentException>(() => new ErrorType(name, 400));
    }
}