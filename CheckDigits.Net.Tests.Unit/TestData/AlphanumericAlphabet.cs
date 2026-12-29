namespace CheckDigits.Net.Tests.Unit.TestData;

public class AlphanumericAlphabet : IAlphabet
{
   private const Int32 _digitLowerBound = 0;
   private const Int32 _digitUpperBound = 9;
   private const Int32 _alphaLowerBound = Chars.UpperCaseA - Chars.DigitZero;
   private const Int32 _alphaUpperBound = Chars.UpperCaseZ - Chars.DigitZero;
   private const String _checkCharacters = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";

   private static readonly Int32[] _lookupTable =
   [.. Enumerable.Range(Chars.DigitZero, Chars.UpperCaseZ - Chars.DigitZero + 1)
      .Select(x => x switch
      {
         >= Chars.DigitZero and <= Chars.DigitNine => x - Chars.DigitZero,
         >= Chars.UpperCaseA and <= Chars.UpperCaseZ => x - Chars.UpperCaseA + 10,
         _ => -1,
      })];

   public Int32 CharacterToInteger(Char ch)
   {
      var offset = ch - Chars.DigitZero;
      return offset is (>= _digitLowerBound and <= _digitUpperBound) or (>= _alphaLowerBound and <= _alphaUpperBound)
         ? _lookupTable[offset]
         : -1;
   }

   public Char IntegerToCheckCharacter(Int32 checkDigit) => _checkCharacters[checkDigit];
}
