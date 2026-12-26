namespace CheckDigits.Net.GeneralAlgorithms;

/// <summary>
///   Modulus 10 algorithm where every digit is weighted by its position in the
///   value, starting with weight 2 for the right-most non-check digit position.
/// </summary>
/// <remarks>
///   <para>
///   Valid characters are decimal digits (0-9).
///   </para>
///   <para>
///   Check digit calculated by the algorithm is a decimal digit (0-9).
///   </para>
///   <para>
///   Assumes that the check digit (if present) is the right-most digit in the
///   input value.
///   </para>
///   <para>
///   Maximum length allowed is 9 characters for calculating a new check digit
///   and 10 characters for validating a value that contains a check digit.
///   </para>
///   <para>
///   This algorithm implements <see cref="IMaskedCheckDigitAlgorithm"/>
///   and can validate values that contain non-check digit characters (such as
///   spaces or dashes for human readability) when used with an
///   <see cref="ICheckDigitMask"/>. Note that the trailing check digit
///   character is never masked.
///   </para>
/// </remarks>
#pragma warning disable IDE1006 // Naming Styles
public sealed class Modulus10_2Algorithm : ISingleCheckDigitAlgorithm, IMaskedCheckDigitAlgorithm
#pragma warning restore IDE1006 // Naming Styles
{
   private const Int32 TryCalculateMaxLength = 9;
   private const Int32 ValidateMinLength = 2;
   private const Int32 ValidateMaxLength = 10;
   private const Int32 ValidateMaskedMaxProcessed = 9;

   /// <inheritdoc/>
   public String AlgorithmDescription => Resources.Modulus10_2AlgorithmDescription;

   /// <inheritdoc/>
   public String AlgorithmName => Resources.Modulus10_2AlgorithmName;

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

      s += t;     // double-add of t shifts weights from 1,2,3... to 2,3,4...

      var mod = s % 10;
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

      var s = 0;
      var t = 0;
      var processLength = value.Length - 1;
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

      var checkDigit = s % 10;

      // No need to check for non-digit check digit character explicitly as it
      // would calculate as < 0 or > 9 and return false in that case.
      return value[^1].MapAsciiDigit() == checkDigit;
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

         var ch = value[index];
         if (!ch.IsAsciiDigit())
         {
            return false;
         }

         var currentDigit = ch.MapAsciiDigit();
         t += currentDigit;
         s += t;
         processedDigits++;
      }

      s += t;
      if (processedDigits is 0 or > ValidateMaskedMaxProcessed)
      {
         return false;
      }

      var checkDigit = s % 10;

      // No need to check for non-digit check digit character explicitly as it
      // would calculate as < 0 or > 9 and return false in that case.
      return value[^1].MapAsciiDigit() == checkDigit;
   }
}
