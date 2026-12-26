#pragma warning disable SA1649 // File name should match first type name

namespace CheckDigits.Net.Tests.Unit.TestData;

internal sealed class AcceptAllMask : ICheckDigitMask
{
   public Boolean ExcludeCharacter(Int32 index) => false;

   public Boolean IncludeCharacter(Int32 index) => true;
}

internal sealed class CaSocialInsuranceNumberMask : ICheckDigitMask
{
   public Boolean ExcludeCharacter(Int32 index) => index is 3 or 7;

   public Boolean IncludeCharacter(Int32 index) => index is not 3 or 7;
}

internal sealed class CreditCardMask : ICheckDigitMask
{
   public Boolean ExcludeCharacter(Int32 index) => (index + 1) % 5 == 0;

   public Boolean IncludeCharacter(Int32 index) => (index + 1) % 5 != 0;
}

internal sealed class GroupsOfThreeCheckDigitMask : ICheckDigitMask
{
   public Boolean ExcludeCharacter(Int32 index) => (index + 1) % 4 == 0;

   public Boolean IncludeCharacter(Int32 index) => (index + 1) % 4 != 0;
}

// Excludes "IMO" prefix of 10 character IMO number.
internal sealed class ImoNumberCheckDigitMask : ICheckDigitMask
{
   public Boolean ExcludeCharacter(Int32 index) => index < 3;

   public Boolean IncludeCharacter(Int32 index) => index >= 3;
}

internal sealed class RejectAllMask : ICheckDigitMask
{
   public Boolean ExcludeCharacter(Int32 index) => true;

   public Boolean IncludeCharacter(Int32 index) => false;
}
