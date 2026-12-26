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

   public static TheoryData<String> AllAlgorithms =>
   [
      nameof(LuhnAlgorithm),
   ];

   private static IMaskedCheckDigitAlgorithm GetAlgorithm(String algorithmName)
      => algorithmName switch
      {
         nameof(LuhnAlgorithm) => MaskedAlgorithms.Luhn,
      };

   private static ICheckDigitMask GetMask(String algorithmName)
      => algorithmName switch
      {
         nameof(LuhnAlgorithm) => new CreditCardMask(),
      };

   #region Validate Tests
   // ==========================================================================
   // ==========================================================================

   [Theory]
   [MemberData(nameof(AllAlgorithms))]
   public void MaskedCheckDigitValidator_Validate_ShouldPass_WhenValueHasValidCheckDigit(
      String algorithmName)
   {
      // Arrange.
      var algorithm = GetAlgorithm(algorithmName);
      var mask = GetMask(algorithmName);
      var request = new FooRequest
      {
         Bar = algorithmName.ToMaskedValidRequestValue(),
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
      String algorithmName)
   {
      // Arrange.
      var algorithm = GetAlgorithm(algorithmName);
      var mask = GetMask(algorithmName);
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
      String algorithmName)
   {
      // Arrange.
      var algorithm = GetAlgorithm(algorithmName);
      var mask = GetMask(algorithmName);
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
      String algorithmName)
   {
      // Arrange.
      var algorithm = GetAlgorithm(algorithmName);
      var mask = GetMask(algorithmName);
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
      String algorithmName)
   {
      // Arrange.
      var algorithm = GetAlgorithm(algorithmName);
      var mask = GetMask(algorithmName);
      var request = new FooRequest
      {
         Bar = algorithm.GetType().Name.ToMaskedInvalidRequestValue(),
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
