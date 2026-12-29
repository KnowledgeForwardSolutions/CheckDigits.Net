namespace CheckDigits.Net.Tests.Unit.TestData;

public class AlphanumericSupplementalAlphabet : ISupplementalCharacterAlphabet
{
   private const Int32 _asteriskOffset = 0;
   private const Int32 _digitLowerBound = Chars.DigitZero - Chars.Asterisk;
   private const Int32 _digitUpperBound = Chars.DigitNine - Chars.Asterisk;
   private const Int32 _alphaLowerBound = Chars.UpperCaseA - Chars.Asterisk;
   private const Int32 _alphaUpperBound = Chars.UpperCaseZ - Chars.Asterisk;
   private const String _checkCharacters = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ*";

   private static readonly Int32[] _lookupTable =
   [.. Enumerable.Range(Chars.Asterisk, Chars.UpperCaseZ - Chars.Asterisk + 1)
      .Select(x => x switch
      {
         Chars.Asterisk => 36,
         >= Chars.DigitZero and <= Chars.DigitNine => x - Chars.DigitZero,
         >= Chars.UpperCaseA and <= Chars.UpperCaseZ => x - Chars.UpperCaseA + 10,
         _ => -1,
      })];

   public Int32 CharacterToInteger(Char ch)
   {
      var offset = ch - Chars.Asterisk;
      return offset is (>= _digitLowerBound and <= _digitUpperBound) or (>= _alphaLowerBound and <= _alphaUpperBound)
            ? _lookupTable[offset]
            : -1;
   }

   public Int32 CheckCharacterToInteger(Char ch)
   {
      var offset = ch - Chars.Asterisk;
      return offset is _asteriskOffset
         or (>= _digitLowerBound and <= _digitUpperBound)
         or (>= _alphaLowerBound and <= _alphaUpperBound)
            ? _lookupTable[offset]
            : -1;
   }

   public Char IntegerToCheckCharacter(Int32 checkDigit) => _checkCharacters[checkDigit];
}
