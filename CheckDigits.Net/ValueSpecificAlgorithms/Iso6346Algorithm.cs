namespace CheckDigits.Net.ValueSpecificAlgorithms;

/// <summary>
///   Algorithm used by ISO 6346 compliant shipping container numbers.
/// </summary>
/// <remarks>
///   <para>
///      Valid characters are alphanumeric characters (0-9, A-Z).
///   </para>
///   <para>
///      Check digit calculated by the algorithm is a decimal digit (0-9).
///   </para>
///   <para>
///      Assumes that the check digit (if present) is the right-most digit in
///      the input value.
///   </para>
/// </remarks>
public class Iso6346Algorithm : ISingleCheckDigitAlgorithm
{
   private const Int32 CalculateLength = 10;
   private const Int32 ValidateLength = 11;

   private static readonly Int32[] _lettersMap =
      CharacterMap.CreateCharacterMap(Chars.UpperCaseA, Chars.UpperCaseZ, MapLetter);

   /// <inheritdoc/>
   public String AlgorithmDescription => Resources.Iso6346AlgorithmDescription;

   /// <inheritdoc/>
   public String AlgorithmName => Resources.Iso6346AlgorithmName;

   /// <summary>
   ///   Map a character to its integer equivalent in the
   ///   <see cref="Iso6346Algorithm"/>. Characters that are not valid for the
   ///   Iso6346Algorithm are mapped to -1.
   /// </summary>
   /// <param name="ch">
   ///   The character to map.
   /// </param>
   /// <returns>
   ///   The integer value associated with <paramref name="ch"/>.
   /// </returns>
   [Obsolete("Method will be removed in future releases to eliminate public exposure of methods not part of the library API")]
   public static Int32 MapCharacter(Char ch) => ch switch
   {
      >= Chars.DigitZero and <= Chars.DigitNine => ch.ToIntegerDigit(),
      Chars.UpperCaseA => 10,
      >= Chars.UpperCaseB and <= Chars.UpperCaseK => ch - Chars.UpperCaseB + 12,
      >= Chars.UpperCaseL and <= Chars.UpperCaseU => ch - Chars.UpperCaseL + 23,
      >= Chars.UpperCaseV and <= Chars.UpperCaseZ => ch - Chars.UpperCaseV + 34,
      _ => -1,
   };

   /// <inheritdoc/>
   public Boolean TryCalculateCheckDigit(String value, out Char checkDigit)
   {
      checkDigit = Chars.NUL;
      if (String.IsNullOrEmpty(value) || value.Length != CalculateLength)
      {
         return false;
      }

      var sum = 0;
      var weight = 1;
      var processLength = value.Length;
      for (var index = 0; index < processLength; index++)
      {
         Int32 num;
         var ch = value[index];
         if (ch.IsAsciiDigit())
         {
            num = ch.MapAsciiDigit();
         }
         else if (ch.IsAsciiLetterUpper())
         {
            var offset = ch.MapAsciiUppercaseAlpha();
            num = _lettersMap[offset];
         }
         else
         {
            return false;
         }

         sum += num * weight;
         weight *= 2;
      }

      var modulo = sum % 11;
      checkDigit = (modulo == 10 ? 0 : modulo).ToAsciiDigit();

      return true;
   }

   /// <inheritdoc/>
   public Boolean Validate(String value)
   {
      if (String.IsNullOrEmpty(value) || value.Length != ValidateLength)
      {
         return false;
      }

      var sum = 0;
      var weight = 1;
      Char ch;
      var processLength = value.Length - 1;
      for (var index = 0; index < processLength; index++)
      {
         Int32 num;
         ch = value[index];
         if (ch.IsAsciiDigit())
         {
            num = ch.MapAsciiDigit();
         }
         else if (ch.IsAsciiLetterUpper())
         {
            var offset = ch.MapAsciiUppercaseAlpha();
            num = _lettersMap[offset];
         }
         else
         {
            return false;
         }

         sum += num * weight;
         weight *= 2;
      }

      var modulo = sum % 11;
      var checkDigit = modulo == 10 ? 0 : modulo;

      ch = value[^1];
      if (!ch.IsAsciiDigit())
      {
         return false;
      }

      return ch.MapAsciiDigit() == checkDigit;
   }

   /// <summary>
   ///   Map a character to its integer equivalent.
   /// </summary>
   /// <param name="ch">
   ///   The character to map.
   /// </param>
   /// <remarks>
   ///   ISO 6346 maps letters A-Z to 10-38 with multiples of 11 (11, 22 and 33)
   ///   skipped. See https://en.wikipedia.org/wiki/ISO_6346.
   /// </remarks>
   /// <returns>
   ///   The integer equivalent of the input <paramref name="ch"/>.
   /// </returns>
   internal static Int32 MapLetter(Char ch) => ch switch
   {
      Chars.UpperCaseA => 10,
      >= Chars.UpperCaseB and <= Chars.UpperCaseK => ch - Chars.UpperCaseB + 12,
      >= Chars.UpperCaseL and <= Chars.UpperCaseU => ch - Chars.UpperCaseL + 23,
      _ => ch - Chars.UpperCaseV + 34,
   };
}
