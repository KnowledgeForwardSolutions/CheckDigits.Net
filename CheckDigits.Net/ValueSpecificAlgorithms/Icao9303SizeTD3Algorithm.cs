// Ignore Spelling: Icao

namespace CheckDigits.Net.ValueSpecificAlgorithms;

/// <summary>
///   Algorithm used to validate the check digits contained in the MRZ (Machine 
///   Readable Zone) of ICAO (International Civil Aviation Organization) Machine 
///   Readable Passports and other Size TD3 travel documents.
/// </summary>
/// <remarks>
///   <para>
///   Validates the following fields in the machine-readable zone:
///   <list type="bullet">
///      <item>Passport number, line 2, characters 1-9, check digit in character 10</item>
///      <item>Date of birth, line 2, characters 14-19, check digit in character 20</item>
///      <item>Date of expiry, line 2, characters 22-27, check digit in character 28</item>
///      <item>Optional personal number, line 2, characters 29-42, check digit in character 43</item>
///      <item>Composite check digit for all of the above fields and their check digits</item>
///   </list>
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
public sealed class Icao9303SizeTD3Algorithm : ICheckDigitAlgorithm
{
   private const Int32 _initialWeight = 7;
   private static readonly FieldDetails[] _requiredFields = [  // starting position, field length, valid num upper bound
      new (0, 9, 35),            // Document number field, allows alphanumeric characters plus filler char
      new (13, 6, 9),            // Date of birth field, allows digit characters plus filler char
      new (21, 6, 9)];           // Date of expiry field, allows digit characters plus filler char
   private static readonly FieldDetails _personalNumberField = new(28, 14, 35);

   private const Int32 _numFields = 3;
   private const Int32 _lineLength = 44;
   private const Int32 _separatorPosition = _lineLength;

   private const Int32 _nullSeparatorLength = _lineLength * 2;
   private const Int32 _crLfSeparatorLength = _nullSeparatorLength + 2;    // + "\r\n"
   private const Int32 _lfSeparatorLength = _nullSeparatorLength + 1;      // + "\n"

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
      var compositeWeight = _initialWeight;
      for (var fieldIndex = 0; fieldIndex < _numFields; fieldIndex++)
      {
         fieldSum = 0;
         fieldWeight = _initialWeight;
         var fieldDetails = _requiredFields[fieldIndex];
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
      fieldWeight = _initialWeight;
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
         _nullSeparatorLength => 0,
         _crLfSeparatorLength => ValidateCrlfSeparator(value) ? 2 : -1,
         _lfSeparatorLength => ValidateLfSeparator(value) ? 1 : -1,
         _ => -1
      };

      return lineSeparatorLength != -1;
   }

   private static Boolean ValidateCrlfSeparator(String value)
      => value[_separatorPosition] == Chars.CarriageReturn 
         && value[_separatorPosition + 1] == Chars.LineFeed;

   private static Boolean ValidateLfSeparator(String value)
      => value[_separatorPosition] == Chars.LineFeed ;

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
      public readonly (Int32 start, Int32 end) GetFieldBounds(Int32 lineSeparatorLength)
      {
         // Always add _lineLength because all fields are on the second line of data.
         var start = _lineLength + lineSeparatorLength + CharPosition;
         var end = start + Length;

         return (start, end);
      }
   }
}
