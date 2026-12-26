// Ignore Spelling: Isin

namespace CheckDigits.Net.ValueSpecificAlgorithms;

/// <summary>
///   International Securities Identification Number (ISIN) algorithm. Variation
///   of the Luhn algorithm that supports alphanumeric characters in the input.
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
///   <para>
///      Will detect all single-digit transcription errors and most two digit
///      transpositions of adjacent digits (except 09 &lt;-> 90). Will not
///      detect transpositions of two letters. Will detect most twin errors
///      (i.e. 11 &lt;-> 44) except 22 &lt;-> 55,  33 &lt;-> 66 and 44 &lt;-> 77.
///   </para>
/// </remarks>
public sealed class IsinAlgorithm : ISingleCheckDigitAlgorithm
{
   private const Int32 CalculateLength = 11;
   private const Int32 ValidateLength = 12;

   private static readonly Int32[] _oddLookupTable =
      CharacterMap.CreateCharacterMap(Chars.UpperCaseA, Chars.UpperCaseZ, MapOddPositionLetter);

   private static readonly Int32[] _evenLookupTable =
      CharacterMap.CreateCharacterMap(Chars.UpperCaseA, Chars.UpperCaseZ, MapEvenPositionLetter);

   /// <inheritdoc/>
   public String AlgorithmDescription => Resources.IsinAlgorithmDescription;

   /// <inheritdoc/>
   public String AlgorithmName => Resources.IsinAlgorithmName;

   /// <inheritdoc/>
   public Boolean TryCalculateCheckDigit(String value, out Char checkDigit)
   {
      checkDigit = Chars.NUL;
      if (String.IsNullOrEmpty(value) || value.Length != CalculateLength)
      {
         return false;
      }

      var sum = 0;
      var oddPosition = true;
      for (var index = value.Length - 1; index >= 0; index--)
      {
         var ch = value[index];
         if (ch.IsAsciiDigit())
         {
            var digit = ch.MapAsciiDigit();
            sum += oddPosition ? digit.LuhnDoubledOddPositionInteger() : digit;
            oddPosition = !oddPosition;
         }
         else if (ch.IsAsciiLetterUpper())
         {
            var offset = ch.MapAsciiUppercaseAlpha();
            var num = oddPosition ? _oddLookupTable[offset] : _evenLookupTable[offset];
            sum += num;
         }
         else
         {
            return false;
         }
      }

      var mod = 10 - (sum % 10);
      checkDigit = mod == 10 ? Chars.DigitZero : mod.ToAsciiDigit();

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
      var oddPosition = true;
      Char ch;
      for (var index = value.Length - 2; index >= 0; index--)
      {
         ch = value[index];
         if (ch.IsAsciiDigit())
         {
            var digit = ch.MapAsciiDigit();
            sum += oddPosition ? digit.LuhnDoubledOddPositionInteger() : digit;
            oddPosition = !oddPosition;
         }
         else if (ch.IsAsciiLetterUpper())
         {
            var offset = ch.MapAsciiUppercaseAlpha();
            var num = oddPosition ? _oddLookupTable[offset] : _evenLookupTable[offset];
            sum += num;
         }
         else
         {
            return false;
         }
      }

      var checkDigit = (10 - (sum % 10)) % 10;

      ch = value[^1];
      if (!ch.IsAsciiDigit())
      {
         return false;
      }

      return ch.MapAsciiDigit() == checkDigit;
   }

   private static Int32 MapOddPositionLetter(Char ch)
   {
      // Map letters A-Z to 10-35.
      var x = ch.MapAsciiUppercaseAlpha() + 10;

      // Sum individual digits, with the rightmost digit processed as an odd
      // position Luhn digit.
      return x.TensDigit() + x.OnesDigit().LuhnDoubledOddPositionInteger();
   }

   private static Int32 MapEvenPositionLetter(Char ch)
   {
      // Map letters A-Z to 10-35.
      var x = ch.MapAsciiUppercaseAlpha() + 10;

      // Sum individual digits, with the leftmost digit processed as an odd
      // position Luhn digit.
      return x.TensDigit().LuhnDoubledOddPositionInteger() + x.OnesDigit();
   }
}
