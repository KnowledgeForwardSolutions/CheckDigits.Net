// Ignore Spelling: Luhn

namespace CheckDigits.Net.Tests.Unit.Utility;

public class Int32ExtensionsTests
{
   #region Icao9303NextWeight Tests
   // ==========================================================================
   // ==========================================================================

   [Theory]
   [InlineData(7, 3)]
   [InlineData(3, 1)]
   [InlineData(1, 7)]
   public void Int32Extensions_Icao9303NextWeight_ShouldReturnExpectedValue_WhenValueIsValid(
      Int32 current,
      Int32 expected)
      => current.Icao9303NextWeight().Should().Be(expected);

   #endregion

   #region LuhnDoubledOddPositionInteger Tests
   // ==========================================================================
   // ==========================================================================

   [Theory]
   [InlineData(0, 0)]
   [InlineData(1, 2)]
   [InlineData(2, 4)]
   [InlineData(3, 6)]
   [InlineData(4, 8)]
   [InlineData(5, 1)]
   [InlineData(6, 3)]
   [InlineData(7, 5)]
   [InlineData(8, 7)]
   [InlineData(9, 9)]
   public void Int32Extensions_LuhnDoubledOddPositionInteger_ShouldReturnExpectedValue_WhenInputIsBetween0And9(
      Int32 num,
      Int32 expected)
      => num.LuhnDoubledOddPositionInteger().Should().Be(expected);

   #endregion

   #region OnesDigit Tests
   // ==========================================================================
   // ==========================================================================

   [Theory]
   [InlineData(0, 0)]
   [InlineData(1, 1)]
   [InlineData(2, 2)]
   [InlineData(3, 3)]
   [InlineData(4, 4)]
   [InlineData(5, 5)]
   [InlineData(6, 6)]
   [InlineData(7, 7)]
   [InlineData(8, 8)]
   [InlineData(9, 9)]
   [InlineData(91, 1)]
   [InlineData(82, 2)]
   [InlineData(73, 3)]
   [InlineData(64, 4)]
   [InlineData(55, 5)]
   [InlineData(46, 6)]
   [InlineData(37, 7)]
   [InlineData(28, 8)]
   [InlineData(19, 9)]
   [InlineData(10, 0)]
   public void Int32Extensions_OnesDigit_ShouldReturnExpectedValue(
      Int32 num,
      Int32 expected)
      => num.OnesDigit().Should().Be(expected);

   #endregion

   #region SumIndividualDigits Tests
   // ==========================================================================
   // ==========================================================================

   [Theory]
   [InlineData(0, 0)]
   [InlineData(9, 9)]
   [InlineData(10, 1)]
   [InlineData(15, 6)]
   [InlineData(20, 2)]
   [InlineData(29, 11)]
   [InlineData(95, 14)]
   [InlineData(99, 18)]
   public void Int32Extensions_SumIndividualDigits_ShouldReturnExpectedValue_WhenValueIsBetween0And99(
      Int32 num,
      Int32 expected)
      => num.SumIndividualDigits().Should().Be(expected);

   #endregion

   #region TensDigit Tests
   // ==========================================================================
   // ==========================================================================

   [Theory]
   [InlineData(0, 0)]
   [InlineData(10, 1)]
   [InlineData(28, 2)]
   [InlineData(37, 3)]
   [InlineData(46, 4)]
   [InlineData(55, 5)]
   [InlineData(64, 6)]
   [InlineData(73, 7)]
   [InlineData(82, 8)]
   [InlineData(91, 9)]
   public void Int32Extensions_TensDigit_ShouldReturnExpectedValue(
      Int32 num,
      Int32 expected)
      => num.TensDigit().Should().Be(expected);

   #endregion

   #region ToAsciiDigit Tests
   // ==========================================================================
   // ==========================================================================

   [Theory]
   [InlineData(0, '0')]
   [InlineData(1, '1')]
   [InlineData(2, '2')]
   [InlineData(3, '3')]
   [InlineData(4, '4')]
   [InlineData(5, '5')]
   [InlineData(6, '6')]
   [InlineData(7, '7')]
   [InlineData(8, '8')]
   [InlineData(9, '9')]
   public void Int32Extensions_ToAsciiDigit_ShouldReturnExpectedCharacter_WhenInputIsZeroToNine(Int32 num, Char expected)
      => num.ToAsciiDigit().Should().Be(expected);

   [Theory]
   [InlineData(-5)]
   [InlineData(15)]
   public void Int32Extensions_ToAsciiDigit_ShouldReturnNonDigitCharacter_WhenInputIsNotZeroToNine(Int32 num)
      => num.ToAsciiDigit().Should().NotBeInRange('0', '9');

   #endregion

   #region ToAsciiExtendedDecimalDigit Tests
   // ==========================================================================
   // ==========================================================================

   [Theory]
   [InlineData(0, '0')]
   [InlineData(1, '1')]
   [InlineData(2, '2')]
   [InlineData(3, '3')]
   [InlineData(4, '4')]
   [InlineData(5, '5')]
   [InlineData(6, '6')]
   [InlineData(7, '7')]
   [InlineData(8, '8')]
   [InlineData(9, '9')]
   [InlineData(10, 'X')]
   public void Int32Extensions_ToAsciiExtendedDecimalDigit_ShouldReturnExpectedCharacter_WhenInputIsZeroToTen(Int32 num, Char expected)
      => num.ToAsciiExtendedDecimalDigit().Should().Be(expected);

   [Theory]
   [InlineData(-5)]
   [InlineData(15)]
   public void Int32Extensions_ToAsciiExtendedDecimalDigit_ShouldReturnNonDigitCharacter_WhenInputIsNotZeroToTen(Int32 num)
      => num.ToAsciiExtendedDecimalDigit().Should().NotBeInRange('0', '9')
         .And.NotBe('X');

   #endregion

   #region ToAsciiUppercaseAlpha Tests
   // ==========================================================================
   // ==========================================================================

   [Theory]
   [InlineData(0, 'A')]
   [InlineData(1, 'B')]
   [InlineData(2, 'C')]
   [InlineData(3, 'D')]
   [InlineData(4, 'E')]
   [InlineData(5, 'F')]
   [InlineData(6, 'G')]
   [InlineData(7, 'H')]
   [InlineData(8, 'I')]
   [InlineData(9, 'J')]
   [InlineData(10, 'K')]
   [InlineData(11, 'L')]
   [InlineData(12, 'M')]
   [InlineData(13, 'N')]
   [InlineData(14, 'O')]
   [InlineData(15, 'P')]
   [InlineData(16, 'Q')]
   [InlineData(17, 'R')]
   [InlineData(18, 'S')]
   [InlineData(19, 'T')]
   [InlineData(20, 'U')]
   [InlineData(21, 'V')]
   [InlineData(22, 'W')]
   [InlineData(23, 'X')]
   [InlineData(24, 'Y')]
   [InlineData(25, 'Z')]
   public void Int32Extensions_ToAsciiUppercaseAlpha_ShouldReturnExpectedCharacter_WhenInputIsZeroTo25(Int32 num, Char expected)
      => num.ToAsciiUppercaseAlpha().Should().Be(expected);

   [Theory]
   [InlineData(-5)]
   [InlineData(26)]
   public void Int32Extensions_ToAsciiUppercaseAlpha_ShouldReturnNonDigitCharacter_WhenInputIsNotZeroTo25(Int32 num)
      => num.ToAsciiUppercaseAlpha().Should().NotBeInRange('0', '9')
         .And.NotBe('X');

   #endregion
}
