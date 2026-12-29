// Ignore Spelling: Validator

namespace CheckDigits.Net.FluentValidation.Tests.Unit;

public class MaskedCheckDigitValidatorTests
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
            .MaskedCheckDigit(new LuhnAlgorithm(), new CreditCardMask())
            .WithMessage(CustomMessage);
      }
   }

   public class RejectAllValidator : AbstractValidator<PaymentRequest>
   {
      public RejectAllValidator()
      {
         RuleFor(x => x.CardNumber)
            .MaskedCheckDigit(new LuhnAlgorithm(), new RejectAllMask())
            .WithMessage(CustomMessage);
      }
   }

   public static IEnumerable<TheoryDataRow<IMaskedCheckDigitAlgorithm>> AllAlgorithms =>
   [
#pragma warning disable xUnit1047  // Type not serializable
      new TheoryDataRow<IMaskedCheckDigitAlgorithm>(MaskedAlgorithms.Luhn),
#pragma warning restore xUnit1047  // Type not serializable
   ];

   private static ICheckDigitMask GetMask(IMaskedCheckDigitAlgorithm algorithm)
      => algorithm switch
      {
         LuhnAlgorithm => new CreditCardMask(),
      };

   #region Validate Tests
   // ==========================================================================
   // ==========================================================================

   [Theory]
   [MemberData(nameof(AllAlgorithms))]
   public void MaskedCheckDigitValidator_Validate_ShouldPass_WhenValueHasValidCheckDigit(
      IMaskedCheckDigitAlgorithm algorithm)
   {
      // Arrange.
      var mask = GetMask(algorithm);
      var request = new FooRequest
      {
         Bar = algorithm.ToMaskedValidRequestValue(),
      };
      var validator = new MaskedFooValidator(algorithm, mask);

      // Act.
      var result = validator.Validate(request);

      // Assert.
      result.IsValid.Should().BeTrue();
   }

   [Theory]
   [MemberData(nameof(AllAlgorithms))]
   public void MaskedCheckDigitValidator_Validate_ShouldPass_WhenValueIsNull(
      IMaskedCheckDigitAlgorithm algorithm)
   {
      // Arrange.
      var mask = GetMask(algorithm);
      var request = new FooRequest
      {
         Bar = null!,
      };
      var validator = new MaskedFooValidator(algorithm, mask);

      // Act.
      var result = validator.Validate(request);

      // Assert.
      result.IsValid.Should().BeTrue();
   }

   [Theory]
   [MemberData(nameof(AllAlgorithms))]
   public void MaskedCheckDigitValidator_Validate_ShouldPass_WhenValueIsStringEmpty(
      IMaskedCheckDigitAlgorithm algorithm)
   {
      // Arrange.
      var mask = GetMask(algorithm);
      var request = new FooRequest
      {
         Bar = String.Empty,
      };
      var validator = new MaskedFooValidator(algorithm, mask);

      // Act.
      var result = validator.Validate(request);

      // Assert.
      result.IsValid.Should().BeTrue();
   }

   [Theory]
   [MemberData(nameof(AllAlgorithms))]
   public void MaskedCheckDigitValidator_Validate_ShouldPass_WhenValueIsWhiteSpace(
      IMaskedCheckDigitAlgorithm algorithm)
   {
      // Arrange.
      var mask = GetMask(algorithm);
      var request = new FooRequest
      {
         Bar = "\t",
      };
      var validator = new MaskedFooValidator(algorithm, mask);

      // Act.
      var result = validator.Validate(request);

      // Assert.
      result.IsValid.Should().BeTrue();
   }

   [Theory]
   [MemberData(nameof(AllAlgorithms))]
   public void MaskedCheckDigitValidator_Validate_ShouldFail_WhenValueHasInvalidCheckDigit(
      IMaskedCheckDigitAlgorithm algorithm)
   {
      // Arrange.
      var mask = GetMask(algorithm);
      var request = new FooRequest
      {
         Bar = algorithm.ToMaskedInvalidRequestValue(),
      };
      var validator = new MaskedFooValidator(algorithm, mask);
      var expectedMessage = $"Bar must have valid {algorithm.AlgorithmName} check digit(s).";

      // Act.
      var result = validator.Validate(request);

      // Assert.
      result.IsValid.Should().BeFalse();
      result.Errors.Should().ContainSingle()
         .Which.ErrorMessage.Should().Be(expectedMessage);
   }

   [Fact]
   public void MaskedCheckDigitValidator_Validate_ShouldUseCustomErrorMessage_WhenSpecified()
   {
      // Arrange.
      var request = new PaymentRequest
      {
         CardNumber = "1234 5678 9012 3456", // Invalid Luhn check digit.
      };
      var validator = new PaymentRequestValidator();

      // Act.
      var result = validator.Validate(request);

      // Assert.
      result.IsValid.Should().BeFalse();
      result.Errors.Should().ContainSingle()
         .Which.ErrorMessage.Should().Be(CustomMessage);
   }

   [Fact]
   public void MaskedCheckDigitValidator_Validate_ShouldFail_WhenMaskRejectsAllCharacters()
   {
      // Arrange.
      var request = new PaymentRequest
      {
         CardNumber = "1234 5678 9012 3456", // Invalid Luhn check digit.
      };
      var validator = new RejectAllValidator();

      // Act.
      var result = validator.Validate(request);

      // Assert.
      result.IsValid.Should().BeFalse();
      result.Errors.Should().ContainSingle()
         .Which.ErrorMessage.Should().Be(CustomMessage);
   }

   #endregion
}
