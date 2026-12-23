namespace CheckDigits.Net.Tests.Unit.TestData;

public class DigitsAlphabet : IAlphabet
{
    public Int32 CharacterToInteger(Char ch)
    {
        var num = ch.MapAsciiDigit();
        return num is >= 0 and <= 9 ? num : -1;
    }

    public Char IntegerToCheckCharacter(Int32 checkDigit) => checkDigit.ToAsciiDigit();
}
