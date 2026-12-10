
using Clean_arch.Domain.Shared;
using FluentAssertions;

namespace Clean_arch.Domain.Test.Unit.Shared
{
    public class MoneyTests
    {
        [Fact]
        public void CreateMoney_WhenValueIsValid_ShouldCreateMoney()
        {
            // arrange
            var money = new Money(1000);

            // assert
            money.RialValue.Should().Be(1000);
        }

        [Fact]
        public void CreateMoney_WhenValueIsNegative_ShouldThrowException()
        {
            // arrange
            var result = () => new Money(-100);

            // assert
            result.Should()
                .ThrowExactly<ArgumentOutOfRangeException>()
                .WithMessage("Money cannot be negative.*");
        }

        [Fact]
        public void Zero_ShouldReturnZeroMoney()
        {
            // arrange
            var money = Money.Zero;

            // assert
            money.RialValue.Should().Be(0);
        }

        [Fact]
        public void FromToman_ShouldConvertTomanToRial()
        {
            // arrange
            var money = Money.FromToman(1000);

            // assert
            money.RialValue.Should().Be(10000);
        }

        [Fact]
        public void FromRial_ShouldCreateMoneyInRial()
        {
            // arrange
            var money = Money.FromRial(1000);

            // assert
            money.RialValue.Should().Be(1000);
        }

        [Fact]
        public void AddMoney_ShouldReturnSumOfTwoMoney()
        {
            // arrange
            var money1 = Money.FromRial(1000);
            var money2 = Money.FromRial(2000);

            // act
            var result = money1 + money2;

            // assert
            result.RialValue.Should().Be(3000);
        }

        [Fact]
        public void SubtractMoney_ShouldReturnDifferenceOfTwoMoney()
        {
            // arrange
            var money1 = Money.FromRial(3000);
            var money2 = Money.FromRial(1000);

            // act
            var result = money1 - money2;

            // assert
            result.RialValue.Should().Be(2000);
        }

        [Fact]
        public void SubtractMoney_WhenResultIsNegative_ShouldThrowException()
        {
            // arrange
            var money1 = Money.FromRial(1000);
            var money2 = Money.FromRial(2000);

            // act
            var result = () => money1 - money2;

            // assert
            result.Should().ThrowExactly<ArgumentOutOfRangeException>();
        }

        [Fact]
        public void MultiplyMoney_ShouldReturnMultipliedValue()
        {
            // arrange
            var money = Money.FromRial(1000);

            // act
            var result = money * 3;

            // assert
            result.RialValue.Should().Be(3000);
        }

        [Fact]
        public void MultiplyMoney_WhenCountIsNegative_ShouldThrowException()
        {
            // arrange
            var money = Money.FromRial(1000);

            // act
            var result = () => money * -2;

            // assert
            result.Should().ThrowExactly<ArgumentOutOfRangeException>();
        }

        [Fact]
        public void ToToman_ShouldConvertRialToToman()
        {
            // arrange
            var money = Money.FromRial(10000);

            // act
            var result = money.ToToman();

            // assert
            result.Should().Be(1000);
        }

        [Fact]
        public void ToRial_ShouldReturnRialValue()
        {
            // arrange
            var money = Money.FromRial(1000);

            // act
            var result = money.ToRial();

            // assert
            result.Should().Be(1000);
        }

        [Fact]
        public void Money_WhenValuesAreEqual_ShouldBeEqual()
        {
            // arrange
            var money1 = Money.FromRial(1000);
            var money2 = Money.FromRial(1000);

            // assert
            money1.Should().Be(money2);
        }

        [Fact]
        public void Money_WhenValuesAreDifferent_ShouldNotBeEqual()
        {
            // arrange
            var money1 = Money.FromRial(1000);
            var money2 = Money.FromRial(2000);

            // assert
            money1.Should().NotBe(money2);
        }

        [Fact]
        public void ToString_ShouldReturnFormattedMoney()
        {
            // arrange
            var money = Money.FromRial(1000000);

            // act
            var result = money.ToString();

            // assert
            result.Should().Be("1,000,000 ریال");
        }
    }
}
