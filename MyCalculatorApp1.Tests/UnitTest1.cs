using Xunit;
using MyCalculatorApp1;

namespace MyCalculatorApp1.Tests
{
    public class UnitTest1
    {
        [Fact]
        public void Sum_TwoNumbers_ReturnsCorrectResult()
        {
            // Arrange 
            Calculator calc = new Calculator();
            // Act 
            int result = calc.Sum(2, 3);
            // Assert 
            Assert.Equal(5, result);
        }
    }
}