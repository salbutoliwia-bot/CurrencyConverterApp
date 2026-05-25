
using System;
using Xunit;
using CurrencyConverterApp;

namespace CurrencyConverterApp.Tests
{
    public class CurrencyConverterTests
    {
        private readonly CurrencyConverter _converter;

        public CurrencyConverterTests()
        {
            _converter = new CurrencyConverter();
        }

        [Fact]
        public void Convert_UsdToEur_ReturnsCorrectValue()
        {
            // Arrange
            decimal amount = 100;

            // Act
            decimal result = _converter.Convert(amount, "USD", "EUR");

            // Assert
            Assert.Equal(91.00m, result);
        }

        [Fact]
        public void Convert_EurToPln_ReturnsCorrectValue()
        {
            decimal result = _converter.Convert(50, "EUR", "PLN");

            Assert.Equal(219.78m, result);
        }

        [Fact]
        public void Convert_SameCurrency_ReturnsSameAmount()
        {
            decimal result = _converter.Convert(200, "PLN", "PLN");

            Assert.Equal(200, result);
        }

        [Fact]
        public void Convert_NegativeAmount_ThrowsException()
        {
            Assert.Throws<InvalidOperationException>(() =>
                _converter.Convert(-10, "USD", "EUR"));
        }

        [Fact]
        public void Convert_UnsupportedSourceCurrency_ThrowsException()
        {
            Assert.Throws<InvalidOperationException>(() =>
                _converter.Convert(100, "ABC", "EUR"));
        }

        [Fact]
        public void Convert_UnsupportedTargetCurrency_ThrowsException()
        {
            Assert.Throws<InvalidOperationException>(() =>
                _converter.Convert(100, "USD", "XYZ"));
        }

        [Theory]
        [InlineData(100, "USD", "EUR", 91.00)]
        [InlineData(100, "USD", "PLN", 400.00)]
        [InlineData(100, "GBP", "USD", 128.21)]
        public void Convert_ValidData_ReturnsExpectedResult(
            decimal amount,
            string source,
            string target,
            decimal expected)
        {
            decimal result = _converter.Convert(amount, source, target);

            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("", "EUR")]
        [InlineData("USD", "")]
        public void Convert_EmptyCurrency_ThrowsException(string source, string target)
        {
            Assert.Throws<InvalidOperationException>(() =>
                _converter.Convert(100, source, target));
        }
    }
}
