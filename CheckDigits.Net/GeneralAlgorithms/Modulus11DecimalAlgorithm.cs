namespace CheckDigits.Net.GeneralAlgorithms;

/// <summary>
///   Modulus 11 (Decimal) algorithm where every digit is weighted by its
///   position in the value, starting from the right-most position, and the
///   check digit being the modulus 11 of the sum of weighted values.
/// </summary>
/// <remarks>
///   <para>
///    Calculating modulus 11 of the sum of weighted values results in a check
///    value from 0 to 10 (11 distinct values). Since it is not possible to
///    represent 10 with a single decimal digit, any value with a check value of
///    10 is rejected by this algorithm. Both the Validate and
///    TryCalculateCheckDigit methods will return false if the value results in
///    a check value of 10. This eliminates approximately 9.09% of possible
///    numbers from consideration.
///   </para>
///   <para>
///    This algorithm replaces the depreciated <see cref="NhsAlgorithm"/>.
///   </para>
///   <para>
///    See <see cref="Modulus11ExtendedAlgorithm"/> for a related modulus 11
///    algorithm that allows check values of 10, but at the cost of using a
///    non-decimal digit character for the check digit.
///   </para>
///   <para>
///    Valid characters are decimal digits (0-9).
///   </para>
///   <para>
///    Check digit calculated by the algorithm is a decimal digit (0-9).
///   </para>
///   <para>
///    Assumes that the check digit (if present) is the right-most digit in the
///    input value.
///   </para>
///   <para>
///    Will detect all single-digit transcription errors and all two digit
///   transposition errors.
///   </para>
///   <para>
///    Maximum length allowed is 9 characters for calculating a new check digit
///    and 10 characters for validating a value that contains a check digit.
///   </para>
///   <para>
///    This algorithm implements <see cref="IMaskedCheckDigitAlgorithm"/>
///    and can validate values that contain non-check digit characters (such as
///    spaces or dashes for human readability) when used with an
///    <see cref="ICheckDigitMask"/>. Note that the trailing check digit
///    character is never masked.
///   </para>
/// </remarks>
#pragma warning disable IDE1006 // Naming Styles
public sealed class Modulus11DecimalAlgorithm : ISingleCheckDigitAlgorithm, IMaskedCheckDigitAlgorithm
#pragma warning restore IDE1006 // Naming Styles
{
   private const Int32 TryCalculateMaxLength = 9;
   private const Int32 ValidateMinLength = 2;
   private const Int32 ValidateMaxLength = 10;

   /// <inheritdoc/>
   public String AlgorithmDescription => Resources.Modulus11DecimalAlgorithmDescription;

   /// <inheritdoc/>
   public String AlgorithmName => Resources.Modulus11DecimalAlgorithmName;

   /// <inheritdoc/>
   public Boolean TryCalculateCheckDigit(String value, out Char checkDigit)
   {
      checkDigit = Chars.NUL;
      if (String.IsNullOrEmpty(value) || value.Length > TryCalculateMaxLength)
      {
         return false;
      }

      var s = 0;
      var t = 0;
      var processLength = value.Length;
      for (var index = 0; index < processLength; index++)
      {
         var ch = value[index];
         if (!ch.IsAsciiDigit())
         {
            return false;
         }

         var currentDigit = ch.MapAsciiDigit();
         t += currentDigit;
         s += t;
      }

      s += t;

      var mod = (11 - (s % 11)) % 11;
      if (mod == 10)
      {
         return false;
      }

      checkDigit = mod.ToAsciiDigit();

      return true;
   }

   /// <inheritdoc/>
   public Boolean Validate(String value)
   {
      if (String.IsNullOrEmpty(value)
          || value.Length < ValidateMinLength
          || value.Length > ValidateMaxLength)
      {
         return false;
      }

      // See https://en.wikipedia.org/wiki/ISBN#ISBN-10_check_digit_calculation
      // for use of accumulators s and t instead of multiplying by weights.
      var s = 0;
      var t = 0;
      var processLength = value.Length;
      for (var index = 0; index < processLength; index++)
      {
         var ch = value[index];
         if (!ch.IsAsciiDigit())
         {
            return false;
         }

         var currentDigit = ch.MapAsciiDigit();
         t += currentDigit;
         s += t;
      }

      return (s % 11) == 0;
   }

   /// <inheritdoc/>
   public Boolean Validate(String value, ICheckDigitMask mask)
   {
      if (mask is null)
      {
         throw new ArgumentNullException(nameof(mask), Resources.NullMaskMessage);
      }

      if (String.IsNullOrEmpty(value))
      {
         return false;
      }

      // Process all characters except the check digit character inside loop
      // that handles masked characters.
      var s = 0;
      var t = 0;
      Char ch;
      var processedDigits = 0;
      var processLength = value.Length - 1;
      for (var index = 0; index < processLength; index++)
      {
         if (mask.ExcludeCharacter(index))
         {
            continue;
         }

         ch = value[index];
         if (!ch.IsAsciiDigit())
         {
            return false;
         }

         var currentDigit = ch.MapAsciiDigit();
         t += currentDigit;
         s += t;
         processedDigits++;
      }

      if (processedDigits is 0 or >= ValidateMaxLength)
      {
         return false;
      }

      // Perform final weight accumulation that would not be necessary if entire
      // value was processed inside the loop.
      s += t;

      // Check digit is never masked so handle separately.
      ch = value[^1];
      if (!ch.IsAsciiDigit())
      {
         return false;
      }

      var checkDigit = ch.MapAsciiDigit();
      s += checkDigit;

      return (s % 11) == 0;
   }
}
