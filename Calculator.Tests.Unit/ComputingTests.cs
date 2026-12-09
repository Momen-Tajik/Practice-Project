using Calculator.Tests.Unit.Class_Fixture;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator.Tests.Unit
{
    public class ComputingTests : IClassFixture<ComputingClassFixture>
    {

        Computing computing;

        public ComputingTests(ComputingClassFixture c)
        {
            computing = c.computing;
        }

        [Fact(DisplayName = "Example")]
        public void OddOrEven_Should_Return_Odd_When_Input_Is_OddValue()
        {
            var result = computing.OddOrEven(455);

            Assert.Equal("Odd", result);
            result.Should().Be("Odd");
        }

        [Theory]
        [InlineData(546)]
        [InlineData(548)]
        public void OddOrEven_Should_Return_Even_When_Input_Is_EvenValue(int value)
        {
            var result = computing.OddOrEven(value);

            Assert.Equal("Even", result);
        }


        [Fact]
        public void CalculateAge_WhenBirthDateIsNegative_ShouldReturnZero()
        {
            // Arrange
            int birthDate = -10;
            int currentDate = 2026;

            // Act
            var result = computing.CalculateAge(birthDate, currentDate);

            // Assert
            result.Should().Be(0);
        }

        [Theory]
        [InlineData(0, 2026)]
        [InlineData(2000, 0)]
        [InlineData(0, 0)]
        public void CalculateAge_WhenDatesAreZero_ShouldThrowArgumentException(
            int birthDate, int currentDate)
        {
            // Act
            var act = new Action(() => {  computing.CalculateAge(birthDate,currentDate); });

            // Assert
            act.Should().Throw<ArgumentException>();
        }

        [Theory]
        [InlineData(2003, 2026, 23)]
        [InlineData(1995, 2026, 31)]
        [InlineData(2020, 2026, 6)]
        public void CalculateAge_WhenDatesAreValid_ShouldReturnCorrectAge(int birthDate, int currentDate, int expected)
        {
            // Act
            var result = computing.CalculateAge(birthDate, currentDate);

            // Assert
            result.Should().Be(expected);
        }

        //[Fact]
        //public void IsPrime_Should_Return_False_When_Value_is_Less_Than_2() 
        //{
        //    int value = 0;
        //    var result = computing.IsPrime(value);
        //    result.Should().BeFalse();
        //}

        //[Fact]
        //public void IsPrime_Should_Return_False_When_Remaining_is_Zero()
        //{
        //    int value = 66;
        //    var result = computing.IsPrime(value);
        //    result.Should().BeFalse();
        //}

        //[Fact]
        //public void IsPrime_Should_Return_True_When_Value_is_Valid()
        //{
        //    int value = 29;
        //    var result = computing.IsPrime(value);
        //    result.Should().BeTrue();
        //}

        [Theory]
        [InlineData(-5, false)]
        [InlineData(0, false)]
        [InlineData(1, false)]
        [InlineData(2, true)]
        [InlineData(3, true)]
        [InlineData(4, false)]
        [InlineData(66, false)]
        [InlineData(29, true)]
        [InlineData(97, true)]
        [InlineData(100, false)]
        public void IsPrime_Should_Return_Correct_Result(int value, bool expected)
        {
            // Act
            var result = computing.IsPrime(value);

            // Assert
            result.Should().Be(expected);
        }
    }
}
