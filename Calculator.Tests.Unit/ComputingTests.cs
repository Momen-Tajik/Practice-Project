using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator.Tests.Unit
{
    public class ComputingTests
    {
        [Fact(DisplayName = "Example")]

        public void OddOrEven_Should_Return_Odd_When_Input_Is_OddValue()
        {
            var computing = new Computing();
            var result = computing.OddOrEven(455);

            Assert.Equal("Odd",result);
        }

        [Theory]
        [InlineData(546)]
        [InlineData(547)]
        [InlineData(548)]
        [InlineData(549)]
        public void OddOrEven_Should_Return_Even_When_Input_Is_EvenValue(int value)
        {
            var computing = new Computing();
            var result = computing.OddOrEven(value);

            Assert.Equal("Even", result);
        }
    }
}
