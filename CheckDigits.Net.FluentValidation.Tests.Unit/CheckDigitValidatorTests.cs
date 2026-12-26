// Ignore Spelling: Validator

namespace CheckDigits.Net.FluentValidation.Tests.Unit;

public class CheckDigitValidatorTests
{
   private const String _customMessage = "Card number must have a valid check digit.";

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
            .WithMessage(_customMessage);
      }
   }

#pragma warning disable CS0618 // Type or member is obsolete
   public static TheoryData<String> AllAlgorithms =>
   [
      nameof(AlphanumericMod97_10Algorithm),
      nameof(AbaRtnAlgorithm),
      nameof(CusipAlgorithm),
      nameof(DammAlgorithm),
      nameof(FigiAlgorithm),
      nameof(IbanAlgorithm),
      nameof(Icao9303Algorithm),
      nameof(Icao9303MachineReadableVisaAlgorithm),
      nameof(Icao9303SizeTD1Algorithm),
      nameof(Icao9303SizeTD2Algorithm),
      nameof(Icao9303SizeTD3Algorithm),
      nameof(IsanAlgorithm),
      nameof(IsinAlgorithm),
      nameof(Iso6346Algorithm),
      nameof(Iso7064CustomDanishAlgorithm),
      nameof(Iso7064CustomLettersAlgorithm),
      nameof(Iso7064CustomNumericSupplementalAlgorithm),
      nameof(Iso7064Mod11_10Algorithm),
      nameof(Iso7064Mod11_2Algorithm),
      nameof(Iso7064Mod1271_36Algorithm),
      nameof(Iso7064Mod27_26Algorithm),
      nameof(Iso7064Mod37_2Algorithm),
      nameof(Iso7064Mod37_36Algorithm),
      nameof(Iso7064Mod661_26Algorithm),
      nameof(Iso7064Mod97_10Algorithm),
      nameof(LuhnAlgorithm),
      nameof(Modulus10_13Algorithm),
      nameof(Modulus10_1Algorithm),
      nameof(Modulus10_2Algorithm),
      nameof(Modulus11Algorithm),
      nameof(NcdAlgorithm),
      nameof(NhsAlgorithm),
      nameof(NpiAlgorithm),
      nameof(SedolAlgorithm),
      nameof(VerhoeffAlgorithm),
      nameof(VinAlgorithm),
   ];
#pragma warning restore CS0618 // Type or member is obsolete

   private static ICheckDigitAlgorithm GetAlgorithm(String algorithmName)
#pragma warning disable CS0618 // Type or member is obsolete
      => algorithmName switch
      {
         nameof(AlphanumericMod97_10Algorithm) => Algorithms.AlphanumericMod97_10,
         nameof(AbaRtnAlgorithm) => Algorithms.AbaRtn,
         nameof(CusipAlgorithm) => Algorithms.Cusip,
         nameof(DammAlgorithm) => Algorithms.Damm,
         nameof(FigiAlgorithm) => Algorithms.Figi,
         nameof(IbanAlgorithm) => Algorithms.Iban,
         nameof(Icao9303Algorithm) => Algorithms.Icao9303,
         nameof(Icao9303MachineReadableVisaAlgorithm) => Algorithms.Icao9303MachineReadableVisa,
         nameof(Icao9303SizeTD1Algorithm) => Algorithms.Icao9303SizeTD1,
         nameof(Icao9303SizeTD2Algorithm) => Algorithms.Icao9303SizeTD2,
         nameof(Icao9303SizeTD3Algorithm) => Algorithms.Icao9303SizeTD3,
         nameof(IsanAlgorithm) => Algorithms.Isan,
         nameof(IsinAlgorithm) => Algorithms.Isin,
         nameof(Iso6346Algorithm) => Algorithms.Iso6346,
         nameof(Iso7064CustomDanishAlgorithm) => new Iso7064CustomDanishAlgorithm(),
         nameof(Iso7064CustomLettersAlgorithm) => new Iso7064CustomLettersAlgorithm(),
         nameof(Iso7064CustomNumericSupplementalAlgorithm) => new Iso7064CustomNumericSupplementalAlgorithm(),
         nameof(Iso7064Mod11_10Algorithm) => Algorithms.Iso7064Mod11_10,
         nameof(Iso7064Mod11_2Algorithm) => Algorithms.Iso7064Mod11_2,
         nameof(Iso7064Mod1271_36Algorithm) => Algorithms.Iso7064Mod1271_36,
         nameof(Iso7064Mod27_26Algorithm) => Algorithms.Iso7064Mod27_26,
         nameof(Iso7064Mod37_2Algorithm) => Algorithms.Iso7064Mod37_2,
         nameof(Iso7064Mod37_36Algorithm) => Algorithms.Iso7064Mod37_36,
         nameof(Iso7064Mod661_26Algorithm) => Algorithms.Iso7064Mod661_26,
         nameof(Iso7064Mod97_10Algorithm) => Algorithms.Iso7064Mod97_10,
         nameof(LuhnAlgorithm) => Algorithms.Luhn,
         nameof(Modulus10_13Algorithm) => Algorithms.Modulus10_13,
         nameof(Modulus10_1Algorithm) => Algorithms.Modulus10_1,
         nameof(Modulus10_2Algorithm) => Algorithms.Modulus10_2,
         nameof(Modulus11Algorithm) => Algorithms.Modulus11,
         nameof(NcdAlgorithm) => Algorithms.Ncd,
         nameof(NhsAlgorithm) => Algorithms.Nhs,
         nameof(NpiAlgorithm) => Algorithms.Npi,
         nameof(SedolAlgorithm) => Algorithms.Sedol,
         nameof(VerhoeffAlgorithm) => Algorithms.Verhoeff,
         nameof(VinAlgorithm) => Algorithms.Vin,
      };
#pragma warning restore CS0618 // Type or member is obsolete

   //#pragma warning disable CS0618 // Type or member is obsolete
   //   public static IEnumerable<TheoryDataRow<ICheckDigitAlgorithm>> AllAlgorithms =>
   //   [
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.AbaRtn),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.AlphanumericMod97_10),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Cusip),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Damm),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Figi),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Iban),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Icao9303),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Icao9303MachineReadableVisa),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Icao9303SizeTD1),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Icao9303SizeTD2),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Icao9303SizeTD3),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Isan),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Isin),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Iso6346),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(new Iso7064CustomDanishAlgorithm()),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(new Iso7064CustomLettersAlgorithm()),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(new Iso7064CustomNumericSupplementalAlgorithm()),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Iso7064Mod11_10),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Iso7064Mod11_2),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Iso7064Mod1271_36),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Iso7064Mod27_26),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Iso7064Mod37_2),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Iso7064Mod37_36),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Iso7064Mod661_26),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Iso7064Mod97_10),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Luhn),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Modulus10_13),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Modulus10_1),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Modulus10_2),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Modulus11),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Ncd),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Nhs),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Npi),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Sedol),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Verhoeff),
   //      new TheoryDataRow<ICheckDigitAlgorithm>(Algorithms.Vin),
   //   ];
   //#pragma warning restore CS0618 // Type or member is obsolete

   #region Validate Tests
   // ==========================================================================
   // ==========================================================================

   [Theory]
   [MemberData(nameof(AllAlgorithms))]
   public void CheckDigitValidator_Validate_ShouldPass_WhenValueHasValidCheckDigit(
      String algorithmName)
   {
      // Arrange.
      var algorithm = GetAlgorithm(algorithmName);
      var request = new FooRequest
      {
         Bar = algorithmName.ToValidRequestValue(),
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
      String algorithmName)
   {
      // Arrange.
      var algorithm = GetAlgorithm(algorithmName);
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
      String algorithmName)
   {
      // Arrange.
      var algorithm = GetAlgorithm(algorithmName);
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
      String algorithmName)
   {
      // Arrange.
      var algorithm = GetAlgorithm(algorithmName);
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
      String algorithmName)
   {
      // Arrange.
      var algorithm = GetAlgorithm(algorithmName);
      var request = new FooRequest
      {
         Bar = algorithmName.ToInvalidRequestValue(),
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
         .Which.ErrorMessage.Should().Be(_customMessage);
   }

   #endregion
}
