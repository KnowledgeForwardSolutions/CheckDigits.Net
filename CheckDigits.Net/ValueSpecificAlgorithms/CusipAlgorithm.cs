// Ignore Spelling: Cusip

namespace CheckDigits.Net.ValueSpecificAlgorithms;

/// <summary>
///   Algorithm used by North American security identification number (CUSIP
///   number). Has similarities with ISIN and Luhn algorithms.
/// </summary>
/// <remarks>
///   <para>
///      Valid characters are alphanumeric characters (0-9, A-Z) and *, @, #
///   </para>
///   <para>
///      Check digit calculated by the algorithm is a decimal digit (0-9).
///   </para>
///   <para>
///      Assumes that the check digit (if present) is the right-most digit in 
///      the input value.
///   </para>
/// </remarks>
public sealed class CusipAlgorithm : ICheckDigitAlgorithm
{
   private const Int32 _cusipLength = 9;
   private static readonly Int32[] _evenValues = 
      CharacterMap.CreateCharacterMap(Chars.HashMark, Chars.UpperCaseZ, MapEvenPositionCharacter);
   private static readonly Int32[] _oddValues = 
      CharacterMap.CreateCharacterMap(Chars.HashMark, Chars.UpperCaseZ, MapOddPositionCharacter);

   private static Int32 MapEvenPositionCharacter(Char ch)
   {
#pragma warning disable CS0618 // Type or member is obsolete
      var x = MapCharacter(ch);
#pragma warning restore CS0618 // Type or member is obsolete

      return x == -1 ? x : (x * 2).SumIndividualDigits();
   }

   private static Int32 MapOddPositionCharacter(Char ch)
   {
#pragma warning disable CS0618 // Type or member is obsolete
      var x = MapCharacter(ch);
#pragma warning restore CS0618 // Type or member is obsolete

      return x == -1 ? x : x.SumIndividualDigits();
   }

   /// <inheritdoc/>
   public String AlgorithmDescription => Resources.CusipAlgorithmDescription;

   /// <inheritdoc/>
   public String AlgorithmName => Resources.CusipAlgorithmName;

   /// <summary>
   ///   Map a character to its integer equivalent in the 
   ///   <see cref="CusipAlgorithm"/>. Characters that are not valid for the 
   ///   CusipAlgorithm are mapped to -1.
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
      >= Chars.DigitZero and <= Chars.DigitNine => ch.MapAsciiDigit(),
      >= Chars.UpperCaseA and <= Chars.UpperCaseZ => ch.MapAsciiUppercaseAlpha() + 10,
      Chars.Asterisk => 36,
      Chars.AtSign => 37,
      Chars.HashMark => 38,
      _ => -1                 // Invalid characters between '#' and 'Z' map to -1
   };

   /// <inheritdoc/>
   public Boolean Validate(String value)
   {
      if (String.IsNullOrEmpty(value) || value.Length != _cusipLength)
      {
         return false;
      }

      var sum = 0;
      var oddPosition = false;
      Char ch;
      for (var index = value.Length - 2; index >= 0; index--)
      {
         var num = -1;
         ch = value[index];
         if (ch is >= Chars.HashMark and <= Chars.UpperCaseZ)
         {
            var offset = ch - Chars.HashMark;
            num = oddPosition ? _oddValues[offset] : _evenValues[offset];
         }

         if (num > -1)
         {
            sum += num;
         }
         else
         {
            return false;
         }

         oddPosition = !oddPosition;
      }
      var checkDigit = (10 - (sum % 10)) % 10;

      ch = value[^1];

      return ch.IsAsciiDigit() && ch.MapAsciiDigit() == checkDigit;
   }
}
