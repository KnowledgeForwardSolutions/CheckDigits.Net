namespace CheckDigits.Net.DataAnnotations;

#pragma warning disable CS8603 // Possible null reference return.

/// <summary>
///   Specifies that a string property or field must contain a valid check
///   digit sequence as defined by the specified
///   <typeparamref name="TAlgorithm"/> when applying the specified
///   <typeparamref name="TMask"/>.
/// </summary>
/// <typeparam name="TAlgorithm">
///   The algorithm used to validate the check digit sequence. TAlgorithm must
///   implement <see cref="IMaskedCheckDigitAlgorithm"/> and have a parameterless
///   constructor. The <see cref="IMaskedCheckDigitAlgorithm.Validate(String, ICheckDigitMask)"/>
///   method must be stateless and thread-safe.
/// </typeparam>
/// <typeparam name="TMask">
///   The mask used to include or exclude characters from the check digit
///   calculation. TMask must implement <see cref="ICheckDigitMask"/> and have
///   a parameterless constructor. The methods
///   <see cref="ICheckDigitMask.ExcludeCharacter(Int32)"/> and
///   <see cref="ICheckDigitMask.IncludeCharacter(Int32)"/> must be stateless
///   and thread-safe.
/// </typeparam>
/// <remarks>
///   <para>
///      Validation passes if the value is <see langword="null"/> or
///      <see cref="String.Empty"/> or if the value contains a valid check digit
///      sequence according to the specified algorithm.
///   </para>
///   <para>
///      Validation fails if the non-null, non-empty string value does not
///      contain a valid check digit sequence according to the specified
///      algorithm.
///   </para>
///   <para>
///      Validation fails if the value is not of type <see cref="String"/>.
///   </para>
/// </remarks>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public class MaskedCheckDigitAttribute<TAlgorithm, TMask> : ValidationAttribute
   where TAlgorithm : IMaskedCheckDigitAlgorithm, new()
   where TMask : ICheckDigitMask, new()
{
   private readonly TAlgorithm _algorithm = new();
   private readonly TMask _mask = new();

   /// <inheritdoc/>
   protected override ValidationResult IsValid(Object? value, ValidationContext validationContext)
   {
      if (value is null)
      {
         return ValidationResult.Success;
      }

      if (value is not String str)
      {
#pragma warning disable CA1305 // Specify IFormatProvider
#pragma warning disable CA1863 // Cache a CompositeFormat
         return new ValidationResult(String.Format(Messages.InvalidPropertyType, validationContext?.DisplayName ?? String.Empty));
#pragma warning restore CA1863
#pragma warning restore CA1305
      }

      return String.IsNullOrEmpty(str) || _algorithm.Validate(str, _mask)
         ? ValidationResult.Success
         : new ValidationResult(
            FormatErrorMessage(validationContext?.DisplayName ?? String.Empty),
            [validationContext?.MemberName ?? String.Empty]);
   }
}
