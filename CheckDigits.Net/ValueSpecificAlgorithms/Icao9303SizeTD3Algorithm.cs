// Ignore Spelling: Icao

namespace CheckDigits.Net.ValueSpecificAlgorithms;

/// <summary>
///   Algorithm used to validate the check digits contained in the MRZ (Machine
///   Readable Zone) of ICAO (International Civil Aviation Organization) Machine
///   Readable Passports and other Size TD3 travel documents.
/// </summary>
/// <remarks>
///   <para>
///      The MRZ of a Size TD3 document consists of two lines of 44 characters.
///      <see cref="Validate(String)"/> will validate the length of the input
///      string and the (optional) separator characters if the length indicates
///      that they should be present. If the input is 88 characters long, then
///      it is assumed that no line separator characters are present. If the
///      input is 89 characters long, then Validate will confirm that a single
///      LF ('\n') character is used to separate the lines. If the input is 90
///      characters in length, then Validate will confirm that CRLF characters
///      ('\r' + '\n') are used to separate the lines. Other lengths and
///      separator characters are not allowed.
///   </para>
///   <para>
///      Validates the following fields in the machine-readable zone (all of
///      which are found in the second line of the MRZ):
///      <list type="bullet">
///         <item>Passport number, line 2, characters 1-9, check digit in character 10</item>
///         <item>Date of birth, line 2, characters 14-19, check digit in character 20</item>
///         <item>Date of expiry, line 2, characters 22-27, check digit in character 28</item>
///         <item>Optional personal number, line 2, characters 29-42, check digit in character 43</item>
///         <item>Composite check digit for all of the above fields and their check digits</item>
///      </list>
///   </para>
///   <para>
///      If the optional personal number field is not used and consists of all
///      filler characters ('&lt;') then the check digit for that field will be
///      either a filler character or a digit zero. The choice to use a filler
///      character or digit zero is left to the issuing authority and either
///      version is supported by the algorithm.
///   </para>
///   <para>
///      Valid characters are decimal digits ('0'-'9'), uppercase alphabetic
///      characters ('A'-'Z') and a filler character ('&lt;') for the document
///      number/document number extension fields and decimal digits ('0'-'9')
///      and filler character ('&lt;') for date of birth and date of expiry
///      fields. Valid characters for check digits are decimal digits ('0'-'9').
///      Note that characters in positions other than the document number, date
///      of birth and date of expiry fields plus the composite check digit (and
///      line separator characters) are not validated.
///   </para>
///   <para>
///      Check digit calculated by the algorithm is a decimal digit (0-9).
///   </para>
///   <para>
///      Uses the same Modulus 10 algorithm as the
///      <see cref="Icao9303Algorithm"/> and has the same weaknesses as that
///      algorithm.
///   </para>
/// </remarks>
#pragma warning disable IDE1006 // Naming Styles
public sealed class Icao9303SizeTD3Algorithm : ICheckDigitAlgorithm
#pragma warning restore IDE1006 // Naming Styles
{
   private const Int32 InitialWeight = 7;
   private const Int32 NumFields = 3;
   private const Int32 LineLength = 44;
   private const Int32 SeparatorPosition = LineLength;

   // Valid lengths for different separators.
   private const Int32 NullSeparatorValidLength = LineLength * 2;                 // Two lines of 44 characters with no separator character
   private const Int32 CrLfSeparatorValidLength = NullSeparatorValidLength + 2;   // Two lines of 44 characters with "\r\n"
   private const Int32 LfSeparatorValidLength = NullSeparatorValidLength + 1;     // Two lines of 44 characters with "\n"

   private static readonly FieldDetails[] _requiredFields = [ // starting position, field length, valid num upper bound
      new(0, 9, 35),            // Document number field, allows alphanumeric characters plus filler char
      new(13, 6, 9),            // Date of birth field, allows digit characters plus filler char
      new(21, 6, 9)];           // Date of expiry field, allows digit characters plus filler char

   private static readonly FieldDetails _personalNumberField = new(28, 14, 35);

   /// <inheritdoc/>
   public String AlgorithmDescription => Resources.Icao9303SizeTD3AlgorithmDescription;

   /// <inheritdoc/>
   public String AlgorithmName => Resources.Icao9303SizeTD3AlgorithmName;

   /// <inheritdoc/>
   public Boolean Validate(String value)
   {
      if (String.IsNullOrEmpty(value) || !TryValidateLengthAndSeparator(value, out var lineSeparatorLength))
      {
         return false;
      }

      Char ch;
      Int32 num;
      Int32 start;
      Int32 end;
      Int32 numUpperBound;
      Int32 fieldWeight;
      Int32 fieldSum;
      var compositeSum = 0;
      var compositeWeight = InitialWeight;
      for (var fieldIndex = 0; fieldIndex < NumFields; fieldIndex++)
      {
         fieldSum = 0;
         fieldWeight = InitialWeight;
         FieldDetails fieldDetails = _requiredFields[fieldIndex];
         (start, end) = fieldDetails.GetFieldBounds(lineSeparatorLength);
         numUpperBound = fieldDetails.NumUpperBound;
         for (var charIndex = start; charIndex < end; charIndex++)
         {
            num = value[charIndex].MapIcao9303Character();
            if (num < 0 || num > numUpperBound)
            {
               return false;
            }

            fieldSum += num * fieldWeight;
            fieldWeight = fieldWeight.Icao9303NextWeight();

            compositeSum += num * compositeWeight;
            compositeWeight = compositeWeight.Icao9303NextWeight();
         }

         // Field check digit.
         ch = value[end];
         if (!ch.IsAsciiDigit())
         {
            return false;
         }

         num = ch.MapAsciiDigit();
         if (num != fieldSum % 10)
         {
            return false;
         }

         compositeSum += num * compositeWeight;
         compositeWeight = compositeWeight.Icao9303NextWeight();
      }

      // Handle optional personal number.
      (start, end) = _personalNumberField.GetFieldBounds(lineSeparatorLength);
      numUpperBound = _personalNumberField.NumUpperBound;
      fieldSum = 0;
      fieldWeight = InitialWeight;
      var allFillers = true;
      for (var charIndex = start; charIndex < end; charIndex++)
      {
         ch = value[charIndex];
         if (ch != Chars.LeftAngleBracket)
         {
            allFillers = false;
         }

         num = ch.MapIcao9303Character();
         if (num < 0 || num > numUpperBound)
         {
            return false;
         }

         fieldSum += num * fieldWeight;
         fieldWeight = fieldWeight.Icao9303NextWeight();

         compositeSum += num * compositeWeight;
         compositeWeight = compositeWeight.Icao9303NextWeight();
      }

      // Optional personal number check digit. If personal number is all filler
      // characters then check digit may be '<' or '0'. Otherwise, check digit
      // must be a digit.
      var checkDigitChar = value[end];
      num = allFillers && (checkDigitChar is Chars.LeftAngleBracket or Chars.DigitZero)
         ? 0
         : checkDigitChar.MapAsciiDigit();
      if (num is < 0 or > 9)
      {
         return false;
      }

      if (num != fieldSum % 10)
      {
         return false;
      }

      compositeSum += num * compositeWeight;
      var compositeCheckDigit = compositeSum % 10;

      ch = value[^1];
      if (!ch.IsAsciiDigit())
      {
         return false;
      }

      return ch.MapAsciiDigit() == compositeCheckDigit;
   }

   private static Boolean TryValidateLengthAndSeparator(String value, out Int32 lineSeparatorLength)
   {
      lineSeparatorLength = value.Length switch
      {
         NullSeparatorValidLength => 0,
         CrLfSeparatorValidLength => ValidateCrlfSeparator(value) ? 2 : -1,
         LfSeparatorValidLength => ValidateLfSeparator(value) ? 1 : -1,
         _ => -1,
      };

      return lineSeparatorLength != -1;
   }

   private static Boolean ValidateCrlfSeparator(String value)
      => value[SeparatorPosition] == Chars.CarriageReturn
         && value[SeparatorPosition + 1] == Chars.LineFeed;

   private static Boolean ValidateLfSeparator(String value)
      => value[SeparatorPosition] == Chars.LineFeed;

   /// <summary>
   ///   Represents the positional and size information for a field within a
   ///   text document, including its line, character position, length, and the
   ///   upper bound of a field character when converted to an integer.
   /// </summary>
   /// <param name="CharPosition">
   ///   The zero-based character position within the specified line where the
   ///   field starts.
   /// </param>
   /// <param name="Length">
   ///   The number of characters that the field spans, starting from the
   ///   specified character position.
   /// </param>
   /// <param name="NumUpperBound">
   ///   The upper bound of a field character when converted to an integer.
   /// </param>
#if NET7_0_OR_GREATER
   private readonly record struct FieldDetails(
#else
   private record struct FieldDetails(
#endif
      Int32 CharPosition,
      Int32 Length,
      Int32 NumUpperBound)
   {
      [Pure]
      public readonly (Int32 Start, Int32 End) GetFieldBounds(Int32 lineSeparatorLength)
      {
         // Always add _lineLength because all fields are on the second line of data.
         var start = LineLength + lineSeparatorLength + CharPosition;
         var end = start + Length;

         return (start, end);
      }
   }
}
