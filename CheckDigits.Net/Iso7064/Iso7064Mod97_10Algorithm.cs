namespace CheckDigits.Net.Iso7064;

/// <summary>
///   ISO/IEC 7064 MOD 97-10 check digit algorithm. Pure system algorithm with
///   modulus 97 and radix 10.
/// </summary>
/// <remarks>
///   <para>
///      Valid characters are decimal digits (0-9).
///   </para>
///   <para>
///      Check characters calculated by the algorithm are decimal digits (0-9).
///   </para>
///   <para>
///      Assumes that the check characters (if present) are the two right-most
///      characters in the input value.
///   </para>
///   <para>
///      Will detect all single character transcription errors, nearly all two
///      character transposition errors, jump transposition errors, and circular
///      shift errors and a high proportion of double character transcription
///      errors (two separate single character transcription errors in the same
///      value).
///   </para>
///   <para>
///      This algorithm implements <see cref="IMaskedCheckDigitAlgorithm"/>
///      and can validate values that contain non-check digit characters (such
///      as spaces or dashes included for human readability) when used with an
///      <see cref="ICheckDigitMask"/>. Note that the trailing check characters
///      are never masked.
///   </para>
/// </remarks>
#pragma warning disable IDE1006 // Naming Styles
public sealed class Iso7064Mod97_10Algorithm : IDoubleCheckDigitAlgorithm, IMaskedCheckDigitAlgorithm
#pragma warning restore IDE1006 // Naming Styles
{
   private const Int32 Modulus = 97;
   private const Int32 Radix = 10;
   private const Int32 ValidateMinLength = 3;

   // Reduce threshold is calculated to ensure that (sum + digit) * radix will
   // not overflow a 32-bit integer.
   private const Int32 DigitMaxValue = 9;
   private const Int32 ReduceThreshold = (Int32.MaxValue / Radix) - (DigitMaxValue + 1);

   /// <inheritdoc/>
   public String AlgorithmDescription => Resources.Iso7064Mod97_10AlgorithmDescription;

   /// <inheritdoc/>
   public String AlgorithmName => Resources.Iso7064Mod97_10AlgorithmName;

   /// <inheritdoc/>
   public Boolean TryCalculateCheckDigits(
      String value,
      out Char first,
      out Char second)
   {
      first = Chars.NUL;
      second = Chars.NUL;
      if (String.IsNullOrEmpty(value))
      {
         return false;
      }

      var sum = 0;
      for (var index = 0; index < value.Length; index++)
      {
         var ch = value[index];
         if (!ch.IsAsciiDigit())
         {
            return false;
         }

         var num = ch.MapAsciiDigit();
         sum = (sum + num) * Radix;
         if (sum >= ReduceThreshold)
         {
            sum %= Modulus;
         }
      }

      // Per ISO/IEC 7064, two character algorithms perform one final pass with
      // effective character value of zero.
      sum = (sum * Radix) % Modulus;

      var checkSum = Modulus - sum + 1;
      var quotient = checkSum / Radix;
      var remainder = checkSum % Radix;

      first = quotient.ToAsciiDigit();
      second = remainder.ToAsciiDigit();

      return true;
   }

   /// <inheritdoc/>
   public Boolean Validate(String value)
   {
      if (String.IsNullOrEmpty(value) || value.Length < ValidateMinLength)
      {
         return false;
      }

      // Sum non-check digit characters and first check character.
      var sum = 0;
      Char ch;
      Int32 num;
      var processLength = value.Length - 1;
      for (var index = 0; index < processLength; index++)
      {
         ch = value[index];
         if (!ch.IsAsciiDigit())
         {
            return false;
         }

         num = ch.MapAsciiDigit();
         sum = (sum + num) * Radix;
         if (sum >= ReduceThreshold)
         {
            sum %= Modulus;
         }
      }

      // Add value for second check character.
      ch = value[^1];
      if (!ch.IsAsciiDigit())
      {
         return false;
      }

      num = ch.MapAsciiDigit();
      sum += num;

      return sum % Modulus == 1;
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

      // Sum non-check digit characters;
      var sum = 0;
      Char ch;
      Int32 num;
      var processedDigits = 0;
      var processLength = value.Length - 2;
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

         num = ch.MapAsciiDigit();
         sum = (sum + num) * Radix;
         if (sum >= ReduceThreshold)
         {
            sum %= Modulus;
         }

         processedDigits++;
      }

      if (processedDigits == 0)
      {
         return false;
      }

      // Process check characters outside of loop without considering mask.
      ch = value[^2];
      if (!ch.IsAsciiDigit())
      {
         return false;
      }

      num = ch.MapAsciiDigit();
      sum = (sum + num) * Radix;
      if (sum >= ReduceThreshold)
      {
         sum %= Modulus;
      }

      // Add value for second check character.
      ch = value[^1];
      if (!ch.IsAsciiDigit())
      {
         return false;
      }

      num = ch.MapAsciiDigit();
      sum += num;

      return sum % Modulus == 1;
   }
}
