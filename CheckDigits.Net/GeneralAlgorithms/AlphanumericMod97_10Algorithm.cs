namespace CheckDigits.Net.GeneralAlgorithms;

/// <summary>
///   Variation of the ISO/IEC 7064 MOD 97-10 algorithm where alphabetic
///   characters (A-Z) are mapped to integers (10-35) before calculating the
///   check digit. The algorithm is case-insensitive and lowercase letters are
///   mapped to their uppercase equivalent before conversion to integers.
/// </summary>
/// <remarks>
///   <para>
///   Valid characters are alphanumeric characters (0-9, A-Z).
///   </para>
///   <para>
///   Check characters calculated by the algorithm are decimal digits (0-9).
///   </para>
///   <para>
///   Assumes that the check characters (if present) are the two right-most
///   characters in the input value.
///   </para>
///   <para>
///   This algorithm implements <see cref="IMaskedCheckDigitAlgorithm"/>
///   and can validate values that contain non-check digit characters (such as
///   spaces or dashes for human readability) when used with an
///   <see cref="ICheckDigitMask"/>. Note that the trailing two check digit
///   characters are never masked.
///   </para>
/// </remarks>
#pragma warning disable IDE1006 // Naming Styles
public class AlphanumericMod97_10Algorithm : IDoubleCheckDigitAlgorithm, IMaskedCheckDigitAlgorithm
#pragma warning restore IDE1006 // Naming Styles
{
   private const Int32 Modulus = 97;
   private const Int32 Radix = 10;
   private const Int32 ValidateMinLength = 3;

   // Reduce threshold is calculated to ensure that (sum + digit) * radix will
   // not overflow a 32-bit integer.
   private const Int32 DigitMaxValue = 9;
   private const Int32 ReduceThreshold = (Int32.MaxValue / Radix) - (DigitMaxValue + 1);

   // Precomputed first and second digits for letters 'A' to 'Z' to optimize processing.
   // Note that the first digit represents the 10's digit after mapping 'A'-'Z' to 10-35
   // and the second digit represents the 1's digit after mapping.
   // Character value: A B C D E F G H I J K L M N O P Q R S T U V W X Y Z
   // First digit:     1 1 1 1 1 1 1 1 1 1 2 2 2 2 2 2 2 2 2 2 3 3 3 3 3 3
   // Second digit:    0 1 2 3 4 5 6 7 8 9 0 1 2 3 4 5 6 7 8 9 0 1 2 3 4 5
   private static readonly Int32[] _letterFirstDigits =
      CharacterMap.CreateCharacterMap(Chars.UpperCaseA, Chars.UpperCaseZ, MapLetterTensDigit);

   private static readonly Int32[] _letterSecondDigits =
      CharacterMap.CreateCharacterMap(Chars.UpperCaseA, Chars.UpperCaseZ, MapLetterOnesDigit);

   /// <inheritdoc/>
   public String AlgorithmDescription => Resources.AlphanumericMod97_10AlgorithmDescription;

   /// <inheritdoc/>
   public String AlgorithmName => Resources.AlphanumericMod97_10AlgorithmName;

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
      var processLength = value.Length;
      for (var index = 0; index < processLength; index++)
      {
         var ch = value[index];
         if (ch.IsAsciiDigit())
         {
            sum = (sum + ch.MapAsciiDigit()) * Radix;
         }
         else if (ch.IsAsciiLetter())
         {
            sum = SumLetter(sum, ch);
         }
         else
         {
            return false;
         }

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

      var sum = 0;
      Char ch;

      // Process all characters except the last one, which is the second check character.
      var processLength = value.Length - 1;
      for (var index = 0; index < processLength; index++)
      {
         ch = value[index];
         if (ch.IsAsciiDigit())
         {
            sum = (sum + ch.MapAsciiDigit()) * Radix;
         }
         else if (ch.IsAsciiLetter())
         {
            sum = SumLetter(sum, ch);
         }
         else
         {
            return false;
         }

         if (sum >= ReduceThreshold)
         {
            sum %= Modulus;
         }
      }

      // Add value for second check character. Check characters are always
      // digits.
      ch = value[^1];
      if (!ch.IsAsciiDigit())
      {
         return false;
      }

      var num = ch.MapAsciiDigit();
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

      var sum = 0;
      Char ch;

      // Process maskable characters (trailing two characters are check characters
      // and are not maskable).
      var processLength = value.Length - 2;
      var processedCharacters = 0;
      for (var index = 0; index < processLength; index++)
      {
         if (mask.ExcludeCharacter(index))
         {
            continue;
         }

         ch = value[index];
         if (ch.IsAsciiDigit())
         {
            sum = (sum + ch.MapAsciiDigit()) * Radix;
         }
         else if (ch.IsAsciiLetter())
         {
            var offset = ch - (ch < Chars.LowerCaseA ? Chars.UpperCaseA : Chars.LowerCaseA);
            sum = (sum + _letterFirstDigits[offset]) * Radix;
            if (sum >= ReduceThreshold)
            {
               sum %= Modulus;
            }

            sum = (sum + _letterSecondDigits[offset]) * Radix;
         }
         else
         {
            return false;
         }

         if (sum >= ReduceThreshold)
         {
            sum %= Modulus;
         }

         processedCharacters++;
      }

      if (processedCharacters == 0)
      {
         return false;
      }

      // First check character. Check characters are always digits.
      ch = value[^2];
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

   private static Int32 MapLetterTensDigit(Char ch)
      => (ch.MapAsciiUppercaseAlpha() + 10).TensDigit();

   private static Int32 MapLetterOnesDigit(Char ch)
      => (ch.MapAsciiUppercaseAlpha() + 10).OnesDigit();

   [MethodImpl(MethodImplOptions.AggressiveInlining)]
   private static Int32 SumLetter(Int32 sum, Char ch)
   {
      // Because the underlying algorithm, ISO/IEC MOD 97-10, is designed
      // to process digits, we map each letter to two digits. For example,
      // 'A' is mapped to 10, which is processed as '1' followed by '0'.
      // The first and second digits for each letter are pre-calculated so
      // that we can do a quick lookup during processing instead of doing
      // the calculation for each letter on the fly.
      var offset = ch - (ch < Chars.LowerCaseA ? Chars.UpperCaseA : Chars.LowerCaseA);
      sum = (sum + _letterFirstDigits[offset]) * Radix;
      if (sum >= ReduceThreshold)
      {
         sum %= Modulus;
      }

      sum = (sum + _letterSecondDigits[offset]) * Radix;

      return sum;
   }
}
