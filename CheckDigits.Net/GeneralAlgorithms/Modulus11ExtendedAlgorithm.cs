namespace CheckDigits.Net.GeneralAlgorithms;

/// <summary>
///   Modulus 11 (Extended) algorithm where every digit is weighted by its
///   position in the value, starting from the right-most position, and the
///   check digit being the modulus 11 of the sum of weighted values. Modulus 11
///   allows for 11 possible check "digits" and this algorithm extends the
///   possible check digit characters to include '0'-'9' and 'X' (represents a
///   check value of 10, which is not possible to represent with a single digit
///   character).
/// </summary>
/// <remarks>
///   <para>
///      See <see cref="Modulus11DecimalAlgorithm"/> for a related modulus 11
///      algorithm that restricts check characters to '0'-'9', but at the cost
///      of rejecting one out of every 11 values, or approximately 9.09%.
///   </para>
///   <para>
///      Valid characters are decimal digits (0-9).
///   </para>
///   <para>
///      Check digit calculated by the algorithm is a decimal digit (0-9) or an
///      uppercase 'X'.
///   </para>
///   <para>
///      Assumes that the check digit (if present) is the right-most digit in
///      the input value.
///   </para>
///   <para>
///      Will detect all single-digit transcription errors and all two digit
///      transposition errors.
///   </para>
///   <para>
///      Maximum length allowed is 9 characters for calculating a new check
///      digit and 10 characters for validating a value that contains a check
///      digit.
///   </para>
///   <para>
///      This algorithm implements <see cref="IMaskedCheckDigitAlgorithm"/>
///      and can validate values that contain non-check digit characters (such
///      as spaces or dashes for human readability) when used with an
///      <see cref="ICheckDigitMask"/>. Note that the trailing check digit
///      character is never masked.
///   </para>
/// </remarks>
#pragma warning disable IDE1006 // Naming Styles
public sealed class Modulus11ExtendedAlgorithm : ISingleCheckDigitAlgorithm, IMaskedCheckDigitAlgorithm
#pragma warning restore IDE1006 // Naming Styles
{
   private const Int32 TryCalculateMaxLength = 9;
   private const Int32 ValidateMinLength = 2;
   private const Int32 ValidateMaxLength = 10;

   /// <inheritdoc/>
   public String AlgorithmDescription => Resources.Modulus11ExtendedAlgorithmDescription;

   /// <inheritdoc/>
   public String AlgorithmName => Resources.Modulus11ExtendedAlgorithmName;

   /// <inheritdoc/>
   public Boolean TryCalculateCheckDigit(String value, out Char checkDigit)
   {
      checkDigit = Chars.NUL;
      if (String.IsNullOrEmpty(value) || value.Length > TryCalculateMaxLength)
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

      s += t;

      var mod = (11 - (s % 11)) % 11;
      checkDigit = mod.ToAsciiExtendedDecimalDigit();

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

      Char ch;
      var s = 0;
      var t = 0;
      var processLength = value.Length - 1;
      for (var index = 0; index < processLength; index++)
      {
         ch = value[index];
         if (!ch.IsAsciiDigit())
         {
            return false;
         }

         var currentDigit = ch.MapAsciiDigit();
         t += currentDigit;
         s += t;
      }

      s += t;

      ch = value[^1];
      if (!ch.IsAsciiExtendedDecimalDigit())
      {
         return false;
      }

      var checkDigit = ch.MapAsciiExtendedDecimalDigit();

      s += checkDigit;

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

      Char ch;
      var s = 0;
      var t = 0;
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

      s += t;

      ch = value[^1];
      if (!ch.IsAsciiExtendedDecimalDigit())
      {
         return false;
      }

      var checkDigit = ch.MapAsciiExtendedDecimalDigit();

      s += checkDigit;

      return (s % 11) == 0;
   }
}
