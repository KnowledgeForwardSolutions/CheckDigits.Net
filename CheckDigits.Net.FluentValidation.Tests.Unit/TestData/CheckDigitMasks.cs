#pragma warning disable SA1649 // File name should match first type name

namespace CheckDigits.Net.FluentValidation.Tests.Unit.TestData;

internal sealed class CreditCardMask : ICheckDigitMask
{
   public Boolean ExcludeCharacter(Int32 index) => (index + 1) % 5 == 0;

   public Boolean IncludeCharacter(Int32 index) => (index + 1) % 5 != 0;
}

internal sealed class RejectAllMask : ICheckDigitMask
{
   public Boolean ExcludeCharacter(Int32 index) => true;

   public Boolean IncludeCharacter(Int32 index) => false;
}
