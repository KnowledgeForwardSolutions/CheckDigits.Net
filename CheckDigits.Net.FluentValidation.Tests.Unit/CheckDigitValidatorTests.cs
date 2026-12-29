// Ignore Spelling: Validator

namespace CheckDigits.Net.FluentValidation.Tests.Unit;

public class CheckDigitValidatorTests
{
   private const String CustomMessage = "Card number must have a valid check digit.";

   public class PaymentRequest
   {
      public String CardNumber { get; set; } = null!;
   }

   public class PaymentRequestValidator : AbstractValidator<PaymentRequest>
   {
      public PaymentRequestValidator()
      {
         RuleFor(x => x.CardNumber)
            .CheckDigit(Algorithms.Luhn)
            .WithMessage(CustomMessage);
      }
   }

#pragma warning disable CS0618 // Type or member is obsolete
   #pragma warning disable xUnit1047  // Type not serializable
   public static IEnumerable<TheoryDataRow<ICheckDigitAlgorithm>> AllAlgorithms =>
   [
      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.AbaRtn),
         new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.AlphanumericMod97_10),
         new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Cusip),
         new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Damm),
         new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Figi),
         new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Iban),
         new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Icao9303),
         new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Icao9303MachineReadableVisa),
         new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Icao9303SizeTD1),
         new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Icao9303SizeTD2),
         new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Icao9303SizeTD3),
         new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Isan),
         new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Isin),
         new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Iso6346),
         new TheoryDataRow<ICheckDigitAlgorithm>(new Iso7064CustomDanishAlgorithm()),
         new TheoryDataRow<ICheckDigitAlgorithm>(new Iso7064CustomLettersAlgorithm()),
         new TheoryDataRow<ICheckDigitAlgorithm>(new Iso7064CustomNumericSupplementalAlgorithm()),
         new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Iso7064Mod11_10),
         new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Iso7064Mod11_2),
         new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Iso7064Mod1271_36),
         new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Iso7064Mod27_26),
         new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Iso7064Mod37_2),
         new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Iso7064Mod37_36),
         new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Iso7064Mod661_26),
         new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Iso7064Mod97_10),
         new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Luhn),
         new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Modulus10_13),
         new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Modulus10_1),
         new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Modulus10_2),
         new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Modulus11),
         new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Ncd),
         new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Nhs),
         new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Npi),
         new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Sedol),
         new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Verhoeff),
         new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Vin),
      ];
#pragma warning restore xUnit1047  // Type not serializable
      #pragma warning restore CS0618 // Type or member is obsolete

   #region Validate Tests
   // ==========================================================================
   // ==========================================================================

   [Theory]
   [MemberData(nameof(AllAlgorithms))]
   public void CheckDigitValidator_Validate_ShouldPass_WhenValueHasValidCheckDigit(
      ICheckDigitAlgorithm algorithm)
   {
      // Arrange.
      var request = new FooRequest
      {
         Bar = algorithm.ToValidRequestValue(),
      };
      var validator = new FooValidator(algorithm);

      // Act.
      var result = validator.Validate(request);

      // Assert.
      result.IsValid.Should().BeTrue();
   }

   [Theory]
   [MemberData(nameof(AllAlgorithms))]
   public void CheckDigitValidator_Validate_ShouldPass_WhenValueIsNull(
      ICheckDigitAlgorithm algorithm)
   {
      // Arrange.
      var request = new FooRequest
      {
         Bar = null!,
      };
      var validator = new FooValidator(algorithm);

      // Act.
      var result = validator.Validate(request);

      // Assert.
      result.IsValid.Should().BeTrue();
   }

   [Theory]
   [MemberData(nameof(AllAlgorithms))]
   public void CheckDigitValidator_Validate_ShouldPass_WhenValueIsStringEmpty(
      ICheckDigitAlgorithm algorithm)
   {
      // Arrange.
      var request = new FooRequest
      {
         Bar = String.Empty,
      };
      var validator = new FooValidator(algorithm);

      // Act.
      var result = validator.Validate(request);

      // Assert.
      result.IsValid.Should().BeTrue();
   }

   [Theory]
   [MemberData(nameof(AllAlgorithms))]
   public void CheckDigitValidator_Validate_ShouldPass_WhenValueIsWhiteSpace(
      ICheckDigitAlgorithm algorithm)
   {
      // Arrange.
      var request = new FooRequest
      {
         Bar = "\t",
      };
      var validator = new FooValidator(algorithm);

      // Act.
      var result = validator.Validate(request);

      // Assert.
      result.IsValid.Should().BeTrue();
   }

   [Theory]
   [MemberData(nameof(AllAlgorithms))]
   public void CheckDigitValidator_Validate_ShouldFail_WhenValueHasInvalidCheckDigit(
      ICheckDigitAlgorithm algorithm)
   {
      // Arrange.
      var request = new FooRequest
      {
         Bar = algorithm.ToInvalidRequestValue(),
      };
      var validator = new FooValidator(algorithm);
      var expectedMessage = $"Bar must have valid {algorithm.AlgorithmName} check digit(s).";

      // Act.
      var result = validator.Validate(request);

      // Assert.
      result.IsValid.Should().BeFalse();
      result.Errors.Should().ContainSingle()
         .Which.ErrorMessage.Should().Be(expectedMessage);
   }

   [Fact]
   public void CheckDigitValidator_Validate_ShouldUseCustomErrorMessage_WhenSpecified()
   {
      // Arrange.
      var request = new PaymentRequest
      {
         CardNumber = "1234567890123456", // Invalid Luhn check digit.
      };
      var validator = new PaymentRequestValidator();

      // Act.
      var result = validator.Validate(request);

      // Assert.
      result.IsValid.Should().BeFalse();
      result.Errors.Should().ContainSingle()
         .Which.ErrorMessage.Should().Be(CustomMessage);
   }

   #endregion
}
