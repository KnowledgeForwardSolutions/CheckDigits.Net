// Ignore Spelling: Icao

namespace CheckDigits.Net.ValueSpecificAlgorithms;

/// <summary>
///   Algorithm used to validate the check digits contained in the MRZ (Machine
///   Readable Zone) of ICAO (International Civil Aviation Organization) Machine
///   Readable Travel Document Size TD1.
/// </summary>
/// <remarks>
///   <para>
///      The MRZ of a Size TD1 document consists of three lines of 30
///      characters. <see cref="Validate(String)"/> will validate the length of
///      the input string and the (optional) separator characters if the length
///      indicates that they should be present. If the input is 90 characters
///      long, then it is assumed that no line separator characters are present.
///      If the input is 92 characters long, then Validate will confirm that a
///      single LF ('\n') character is used to separate the lines. If the input
///      is 94 characters in length, then Validate will confirm that CRLF
///      characters ('\r' + '\n') are used to separate the lines. Other lengths
///      and separator characters are not allowed.
///   </para>
///   <para>
///      Validates the following fields in the MRZ:
///      <list type="bullet">
///         <item>Document number, line 1, characters 6-14, check digit in character 15</item>
///         <item>Optional document number extension, line 1, characters 16-28, check digit in final non-filler character</item>
///         <item>Date of birth, line 2, characters 1-6, check digit in character 7</item>
///         <item>Date of expiry, line 2, characters 9-14, check digit in character 15</item>
///         <item>Composite check digit for all of the above fields and their check digits</item>
///      </list>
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
public sealed class Icao9303SizeTD1Algorithm : ICheckDigitAlgorithm
#pragma warning restore IDE1006 // Naming Styles
{
   private const Int32 InitialWeight = 7;
   private const Int32 NumFields = 3;
   private const Int32 LineLength = 30;
   private const Int32 CompositeCheckDigitPosition = 59;

   // Valid lengths for different separators.
   private const Int32 NullSeparatorValidLength = LineLength * 3;                 // Three lines of 30 characters with no separator character
   private const Int32 CrLfSeparatorValidLength = NullSeparatorValidLength + 4;   // Three lines of 30 characters with "\r\n" separators
   private const Int32 LfSeparatorValidLength = NullSeparatorValidLength + 2;     // Three lines of 30 characters with "\n" separators

   private const Int32 Line1CrlfStart = LineLength;
   private const Int32 Line2CrlfStart = Line1CrlfStart + 2 + LineLength;

   private const Int32 Line1LfPosition = LineLength;
   private const Int32 Line2LfPosition = Line1LfPosition + 1 + LineLength;

   private static readonly FieldDetails[] _fields = [ // line #, starting position, field length, valid num upper bound
      new(0, 5, 9, 35),      // Document number field, allows alphanumeric characters plus filler char
      new(1, 0, 6, 9),       // Date of birth field, allows digit characters plus filler char
      new(1, 8, 6, 9)];      // Date of expiry field, allows digit characters plus filler char

   private static readonly FieldDetails _extendedDocumentNumber = new(0, 15, 13, 35);    // Extended document number field is 15 chars in length with up to 13 extended document number chars, one check digit char and at least one trailing filler character

   /// <inheritdoc/>
   public String AlgorithmDescription => Resources.Icao9303SizeTD1AlgorithmDescription;

   /// <inheritdoc/>
   public String AlgorithmName => Resources.Icao9303SizeTD1AlgorithmName;

   /// <inheritdoc/>
   public Boolean Validate(String value)
   {
      if (String.IsNullOrEmpty(value)
         || !TryValidateLengthAndSeparators(value, out var lineSeparatorLength))
      {
         return false;
      }

      Char ch;
      var compositeSum = 0;
      var compositeWeight = InitialWeight;
      for (var fieldIndex = 0; fieldIndex < NumFields; fieldIndex++)
      {
         Int32 num;
         var fieldSum = 0;
         var fieldWeight = InitialWeight;
         FieldDetails fieldDetails = _fields[fieldIndex];
#pragma warning disable IDE0008 // Use explicit type
         var (start, end) = fieldDetails.GetFieldBounds(lineSeparatorLength);
#pragma warning restore IDE0008 // Use explicit type
         var numUpperBound = fieldDetails.NumUpperBound;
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

         // Handle possible extended document number field. If the document
         // number is greater than 9 characters in length, then the extra
         // characters are placed in the extended document number field. An
         // extended document number is indicated by a filler character '<' in
         // the document number check digit position. See
         // https://www.icao.int/publications/Documents/9303_p5_cons_en.pdf,
         // note j on page 17 for details.
         if (fieldIndex == 0 && value[end] == Chars.LeftAngleBracket)
         {
            // The extended document number has variable length. The extended
            // document number field has a maximum length of 15 characters, with
            // up to 13 extended document number characters and one check digit
            // character and at least one filler character. The check digit
            // character follows the last extended document number character and
            // any remaining positions in the field are filled with filler
            // characters.
            (start, end) = _extendedDocumentNumber.GetFieldBounds(lineSeparatorLength);
            numUpperBound = _extendedDocumentNumber.NumUpperBound;
            for (var charIndex = start; charIndex < end; charIndex++)
            {
               // Exit the loop if the character at charIndex + 1 is a filler
               // character. If it is a filler character, it means that the
               // current character is the check digit character. (The
               // definition of _extendedDocumentNumber ensures that the one
               // character look ahead will always be in bounds.)
               if (value[charIndex + 1] == Chars.LeftAngleBracket)
               {
                  end = charIndex;     // Set end to the current charIndex so that we can process the field check digit in the main loop.
                  break;
               }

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

      var compositeCheckDigit = compositeSum % 10;
      ch = value[CompositeCheckDigitPosition + lineSeparatorLength];
      if (!ch.IsAsciiDigit())
      {
         return false;
      }

      return ch.MapAsciiDigit() == compositeCheckDigit;
   }

   private static Boolean TryValidateLengthAndSeparators(
      String value,
      out Int32 lineSeparatorLength)
   {
      lineSeparatorLength = value.Length switch
      {
         NullSeparatorValidLength => 0,
         CrLfSeparatorValidLength => ValidateCrlfSeparators(value) ? 2 : -1,
         LfSeparatorValidLength => ValidateLfSeparators(value) ? 1 : -1,
         _ => -1,
      };

      return lineSeparatorLength != -1;
   }

   private static Boolean ValidateCrlfSeparators(String value)
      => value[Line1CrlfStart] == Chars.CarriageReturn
         && value[Line1CrlfStart + 1] == Chars.LineFeed
         && value[Line2CrlfStart] == Chars.CarriageReturn
         && value[Line2CrlfStart + 1] == Chars.LineFeed;

   private static Boolean ValidateLfSeparators(String value)
      => value[Line1LfPosition] == Chars.LineFeed
         && value[Line2LfPosition] == Chars.LineFeed;

   /// <summary>
   ///   Represents the positional and size information for a field within a
   ///   text document, including its line, character position, length, and the
   ///   upper bound of a field character when converted to an integer.
   /// </summary>
   /// <param name="Line">
   ///   The zero-based line number indicating where the field is located within
   ///   the text document.
   /// </param>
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
      Int32 Line,
      Int32 CharPosition,
      Int32 Length,
      Int32 NumUpperBound)
   {
      [Pure]
      public readonly (Int32 Start, Int32 End) GetFieldBounds(Int32 lineSeparatorLength)
      {
         var start = (Line * (LineLength + lineSeparatorLength)) + CharPosition;
         var end = start + Length;

         return (start, end);
      }
   }
}
