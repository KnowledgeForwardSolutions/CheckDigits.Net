// Ignore Spelling: Sedol

namespace CheckDigits.Net.ValueSpecificAlgorithms;

/// <summary>
///   Algorithm used by the United Kingdom and Ireland security identification 
///   numbers (SEDOL = Stock Exchange Daily Official List).
/// </summary>
/// <remarks>
///   <para>
///      Valid characters are alphanumeric characters, except vowels 
///      (0-9, BCDFGHJKLMNPQRSTVWXYZ).
///   </para>
///   <para>
///      Check digit calculated by the algorithm is a decimal digit (0-9).
///   </para>
///   <para>
///      Assumes that the check digit (if present) is the right-most digit in 
///      the input value.
///   </para>
/// </remarks>
public class SedolAlgorithm : ICheckDigitAlgorithm
{
   private const Int32 _validateLength = 7;
   private static readonly Int32[] _charValues =
      CharacterMap.CreateCharacterMap(Chars.DigitZero, Chars.UpperCaseZ, MapCharacter);
   private static readonly Int32[] _weights = [1, 3, 1, 7, 3, 9];

   /// <inheritdoc/>
   public String AlgorithmDescription => Resources.SedolAlgorithmDescription;

   /// <inheritdoc/>
   public String AlgorithmName => Resources.SedolAlgorithmName;

   /// <inheritdoc/>
   public Boolean Validate(String value)
   {
      if (String.IsNullOrEmpty(value) || value.Length != _validateLength)
      {
         return false;
      }

      var sum = 0;
      Char ch;
      var processLength = value.Length - 1;
      for(var index = 0; index < processLength; index++)
      {
         ch = value[index];
         var num = (ch is >= Chars.DigitZero and <= Chars.UpperCaseZ) 
            ? _charValues[ch - Chars.DigitZero]
            : -1;
         if (num == -1)
         {
            return false;
         }
         sum += num * _weights[index];
      }
      var checkDigit = (10 - (sum % 10)) % 10;

      ch = value[^1];
      if (!ch.IsAsciiDigit())
      {
         return false;
      }

      return ch.MapAsciiDigit() == checkDigit;
   }

   private static Int32 MapCharacter(Char ch)
      => ch switch
      {
         _ when ch.IsAsciiDigit() => ch.MapAsciiDigit(),
         _ when ch.IsAsciiConsonantUpper() => ch.MapAsciiUppercaseAlpha() + 10,
         _ => -1
      };
}
