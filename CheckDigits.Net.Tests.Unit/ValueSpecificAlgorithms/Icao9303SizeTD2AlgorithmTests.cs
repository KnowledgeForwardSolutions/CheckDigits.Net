// Ignore Spelling: Icao Mrz

namespace CheckDigits.Net.Tests.Unit.ValueSpecificAlgorithms;

public class Icao9303SizeTD2AlgorithmTests
{
   private readonly Icao9303SizeTD2Algorithm _sut = new();

   // Example MRZ from https://www.icao.int/publications/Documents/9303_p6_cons_en.pdf
   private const String _mrzFirstLine = "I<UTOERIKSSON<<ANNA<MARIA<<<<<<<<<<<";
   private const String _mrzSecondLine = "D231458907UTO7408122F1204159<<<<<<<6";

   private const String _lineSeparatorNone = "";
   private const String _lineSeparatorCrlf = "\r\n";
   private const String _lineSeparatorLf = "\n";

   private const String _emptyDocumentNumber = "0000000000";
   private const String _emptyOptionalData = "<<<<<<<";
   private const String _emptyDateOfBirth = "0000000";
   private const String _emptyDateOfExpiry = "0000000";

   private static String GetTestValue(
      String documentCode = "I<",
      String issuingState = "UTO",
      String name = "ERIKSSON<<ANNA<MARIA<<<<<<<<<<<",
      String lineSeparator = _lineSeparatorNone,
      String documentNumber = "D231458907",              // 9 alphanumeric characters + 1 check digit
      String nationality = "UTO",
      String dateOfBirth = "7408122",                    // 6 digit characters + 1 check digit
      String sex = "F",
      String dateOfExpiry = "1204159",                   // 6 digit characters + 1 check digit
      String optionalData = "<<<<<<<",                   // possible extended document number
      String compositeCheckDigit = "6")
      => $"{documentCode}{issuingState}{name}" + 
         lineSeparator +
         $"{documentNumber}{nationality}{dateOfBirth}{sex}{dateOfExpiry}{optionalData}{compositeCheckDigit}";

   private static String GetTestValueWithCalculatedCompositeCheckDigit(
      String documentNumber = _emptyDocumentNumber,
      String optionalData = _emptyOptionalData,
      String dateOfBirth = _emptyDateOfBirth,
      String dateOfExpiry = _emptyDateOfExpiry)
   {
      var compositeCheckDigit = GetCompositeCheckDigit(
         documentNumber,
         optionalData,
         dateOfBirth,
         dateOfExpiry);

      return GetTestValue(
         documentNumber: documentNumber,
         optionalData: optionalData,
         dateOfBirth: dateOfBirth,
         dateOfExpiry: dateOfExpiry,
         compositeCheckDigit: compositeCheckDigit);
   }

   /// <summary>
   ///   Get a composite check digit that would be valid for the supplied
   ///   values, even if one of the fields contains an individual check digit
   ///   error.
   /// </summary>
   /// <remarks>
   ///   Use this method when testing individual field errors. By supplying a 
   ///   composite check digit that is valid for the input data we can be sure
   ///   that we're testing the field level error and not accidentally catching
   ///   the error with the composite check digit.
   /// </remarks>
   private static String GetCompositeCheckDigit(
      String documentNumber,
      String optionalData,
      String dateOfBirth,
      String dateOfExpiry)
   {
      var sum = 0;
      var weight = 7;

      if (documentNumber[^1] == Chars.LeftAngleBracket)
      {
         // If using an extended document number, skip summarizing the trailing
         // character of the document number (the usual check digit) and then
         // process the optional data up to the first filler character.
         SummarizeField(documentNumber[..^1]);

         foreach(var ch in optionalData)
         {
            // This assumes that optional data is well-formed. 
            if (ch == Chars.LeftAngleBracket)
            {
               break;
            }

            var num = ch.MapIcao9303Character();
            sum += num * weight;
            weight = weight.Icao9303NextWeight();
         }
      }
      else
      {
         SummarizeField(documentNumber);
      }

      SummarizeField(dateOfBirth);
      SummarizeField(dateOfExpiry);

      var compositeCheckDigit = sum % 10;

      return compositeCheckDigit.ToString();

      void SummarizeField(String str)
      {
         foreach(var ch in str)
         {
            var num = ch.MapIcao9303Character();
            sum += num * weight;
            weight = weight.Icao9303NextWeight();
         }
      }
   }

   [Theory]
   [InlineData("D231458907", "7408122", "1204159", "<<<<<<<", "6")]
   [InlineData("D23145890<", "7408122", "1204159", "AB1124<", "4")]     // Extended document number
   [InlineData("0000000000", "0000000", "0000000", "<<<<<<<", "0")]
   [InlineData("000000000<", "0000000", "0000000", "000000<", "0")]     // Extended document number requires at least one trailing filler character
   [InlineData("<<<<<<<<<0", "<<<<<<0", "<<<<<<0", "<<<<<<<", "0")]
   [InlineData("<<<<<<<<<<", "<<<<<<0", "<<<<<<0", "0<<<<<<", "0")]     // If using extended document number then must have at least one digit (the check digit) before first filler char 
   public void SanityCheck_GetTestValueWithCalculatedCompositeCheckDigit_ShouldCalculateCorrectCompositeCheckDigit(
      String documentNumber,
      String dateOfBirth,
      String dateOfExpiry,
      String optionalData,
      String compositeCheckDigit)
   {
      // Arrange.
      var calculated = GetTestValueWithCalculatedCompositeCheckDigit(
         documentNumber: documentNumber,
         optionalData: optionalData,
         dateOfBirth: dateOfBirth,
         dateOfExpiry: dateOfExpiry);
      var expected = GetTestValue(
         documentNumber: documentNumber,
         optionalData: optionalData,
         dateOfBirth: dateOfBirth,
         dateOfExpiry: dateOfExpiry,
         compositeCheckDigit: compositeCheckDigit);

      // Act/assert.
      calculated.Should().Be(expected);
   }

   #region AlgorithmDescription Property Tests
   // ==========================================================================
   // ==========================================================================

   [Fact]
   public void Icao9303SizeTD2Algorithm_AlgorithmDescription_ShouldReturnExpectedValue()
      => _sut.AlgorithmDescription.Should().Be(Resources.Icao9303SizeTD2AlgorithmDescription);

   #endregion

   #region AlgorithmName Property Tests
   // ==========================================================================
   // ==========================================================================

   [Fact]
   public void Icao9303SizeTD2Algorithm_AlgorithmName_ShouldReturnExpectedValue()
      => _sut.AlgorithmName.Should().Be(Resources.Icao9303SizeTD2AlgorithmName);

   #endregion

   #region Validate Tests
   // ==========================================================================
   // ==========================================================================

   [Fact]
   public void Icao9303SizeTD2Algorithm_Validate_ShouldReturnFalse_WhenInputIsNull()
      => _sut.Validate(null!).Should().BeFalse();

   [Fact]
   public void Icao9303SizeTD2Algorithm_Validate_ShouldReturnFalse_WhenInputIsEmpty()
      => _sut.Validate(String.Empty).Should().BeFalse();

   [Theory]
   [InlineData(_lineSeparatorNone)]
   [InlineData(_lineSeparatorCrlf)]
   [InlineData(_lineSeparatorLf)]
   public void Icao9303SizeTD2Algorithm_Validate_ShouldReturnFalse_WhenValueIsTooLong(String lineSeparator)
   {
      // Arrange.
      var value = GetTestValue(lineSeparator: lineSeparator) + "X";

      // Act/assert.
      _sut.Validate(value).Should().BeFalse();
   }

   [Theory]
   [InlineData("ERIKSSON<<ANNA<MARIA<<<<<<<<<<",   _lineSeparatorNone)]    // Name -1 char and default line separator = total length 71
   [InlineData("ERIKSSON<<ANNA<MARIA<<<<<<<<<<<<", _lineSeparatorCrlf)]    // Name + 1 char and CRLF separator = total length 75
   public void Icao9303SizeTD2Algorithm_Validate_ShouldReturnFalse_WhenValueIsInvalidLength(
      String name,
      String lineSeparator)
   {
      // Arrange.
      var value = GetTestValue(name: name, lineSeparator: lineSeparator);

      // Act/assert.
      _sut.Validate(value).Should().BeFalse();
   }

   [Theory]
   // Test data for edge cases where separator validation cannot detect certain 
   // issues due to length ambiguity. For example, when the first line is 
   // shortened by exactly one character, a CRLF separator's LF character falls 
   // at the position where an LF-only separator would be expected, making the 
   // error undetectable by length validation alone.
   [InlineData("ERIKSSON<<ANNA<MARIA<<<<<<<<<<", _lineSeparatorCrlf)]         // Name length -1 so total length indicates Lf only and Lf falls in correct position
   [InlineData("ERIKSSON<<ANNA<MARIA<<<<<<<<<<", _lineSeparatorLf)]           // Name length -1 so total length indicates no separator so separator chars not checked
   public void Icao9303SizeTD2Algorithm_Validate_ShouldReturnTrue_WhenUndetectableInvalidSeparator(
      String name,
      String lineSeparator)
   {
      // Arrange.
      var value = GetTestValue(name: name, lineSeparator: lineSeparator);

      // Act/assert.
      _sut.Validate(value).Should().BeTrue();
   }

   [Theory]
   [InlineData(_lineSeparatorNone)]
   [InlineData(_lineSeparatorCrlf)]
   [InlineData(_lineSeparatorLf)]
   public void Icao9303SizeTD2Algorithm_Validate_ShouldReturnTrue_WhenLineSeparatorIsValid(String lineSeparator)
   {
      // Arrange.
      var value = GetTestValue(lineSeparator: lineSeparator);

      // Act/assert.
      _sut.Validate(value).Should().BeTrue();
   }

   [Theory]
   [InlineData("X\n")]     // 'X' instead of \r
   [InlineData(" \n")]     // Space instead of \r
   [InlineData("\r ")]     // Space instead of \n
   [InlineData("\n\r")]    // \n\r instead of \r\n
   public void Icao9303SizeTD2Algorithm_Validate_ShouldReturnFalse_WhenLineSeparatorIsInvalid(String lineSeparator)
   {
      // Arrange.
      var value = GetTestValue(lineSeparator: lineSeparator);

      // Act/assert.
      _sut.Validate(value).Should().BeFalse();
   }

   [Theory]
   // Third posiition has weight = 1, so easier to calculate field check digit and composite check digit
   [InlineData("0000000000", "0")]
   [InlineData("0010000001", "8")]
   [InlineData("0020000002", "6")]
   [InlineData("0030000003", "4")]
   [InlineData("0040000004", "2")]
   [InlineData("0050000005", "0")]
   [InlineData("0060000006", "8")]
   [InlineData("0070000007", "6")]
   [InlineData("0080000008", "4")]
   [InlineData("0090000009", "2")]
   [InlineData("00A0000000", "0")]
   [InlineData("00B0000001", "8")]
   [InlineData("00C0000002", "6")]
   [InlineData("00D0000003", "4")]
   [InlineData("00E0000004", "2")]
   [InlineData("00F0000005", "0")]
   [InlineData("00G0000006", "8")]
   [InlineData("00H0000007", "6")]
   [InlineData("00I0000008", "4")]
   [InlineData("00J0000009", "2")]
   [InlineData("00K0000000", "0")]
   [InlineData("00L0000001", "8")]
   [InlineData("00M0000002", "6")]
   [InlineData("00N0000003", "4")]
   [InlineData("00O0000004", "2")]
   [InlineData("00P0000005", "0")]
   [InlineData("00Q0000006", "8")]
   [InlineData("00R0000007", "6")]
   [InlineData("00S0000008", "4")]
   [InlineData("00T0000009", "2")]
   [InlineData("00U0000000", "0")]
   [InlineData("00V0000001", "8")]
   [InlineData("00W0000002", "6")]
   [InlineData("00X0000003", "4")]
   [InlineData("00Y0000004", "2")]
   [InlineData("00Z0000005", "0")]
   [InlineData("00<0000000", "0")]
   public void Icao9303SizeTD2Algorithm_Validate_ShouldCorrectlyMapCharactersToIntegerEquivalents(
      String documentNumber,
      String compositeCheckDigit)
   {
      // Arrange.
      var value = GetTestValue(
         documentNumber: documentNumber, 
         dateOfBirth: "0000000",
         dateOfExpiry: "0000000",
         compositeCheckDigit: compositeCheckDigit);

      // Act/assert.
      _sut.Validate(value).Should().BeTrue();
   }

   [Theory]
   // Document number field
   [InlineData("1000000007", "0000000", "0000000", "<<<<<<<", "6")]
   [InlineData("0100000003", "0000000", "0000000", "<<<<<<<", "4")]
   [InlineData("0010000001", "0000000", "0000000", "<<<<<<<", "8")]
   [InlineData("0001000007", "0000000", "0000000", "<<<<<<<", "6")]
   [InlineData("0000100003", "0000000", "0000000", "<<<<<<<", "4")]
   [InlineData("0000010001", "0000000", "0000000", "<<<<<<<", "8")]
   [InlineData("0000001007", "0000000", "0000000", "<<<<<<<", "6")]
   [InlineData("0000000103", "0000000", "0000000", "<<<<<<<", "4")]
   [InlineData("0000000011", "0000000", "0000000", "<<<<<<<", "8")]
   // Extended document number
   [InlineData("000000000<", "0000000", "0000000", "100007<", "4")]
   [InlineData("000000000<", "0000000", "0000000", "010003<", "6")]
   [InlineData("000000000<", "0000000", "0000000", "001001<", "2")]
   [InlineData("000000000<", "0000000", "0000000", "000107<", "4")]
   [InlineData("000000000<", "0000000", "0000000", "000013<", "6")]
   // Date of birth field
   [InlineData("0000000000", "1000007", "0000000", "<<<<<<<", "4")]
   [InlineData("0000000000", "0100003", "0000000", "<<<<<<<", "0")]
   [InlineData("0000000000", "0010001", "0000000", "<<<<<<<", "0")]
   [InlineData("0000000000", "0001007", "0000000", "<<<<<<<", "4")]
   [InlineData("0000000000", "0000103", "0000000", "<<<<<<<", "0")]
   [InlineData("0000000000", "0000011", "0000000", "<<<<<<<", "0")]
   // Date of expiry field
   [InlineData("0000000000", "0000000", "1000007", "<<<<<<<", "8")]
   [InlineData("0000000000", "0000000", "0100003", "<<<<<<<", "0")]
   [InlineData("0000000000", "0000000", "0010001", "<<<<<<<", "4")]
   [InlineData("0000000000", "0000000", "0001007", "<<<<<<<", "8")]
   [InlineData("0000000000", "0000000", "0000103", "<<<<<<<", "0")]
   [InlineData("0000000000", "0000000", "0000011", "<<<<<<<", "4")]
   public void Icao9303SizeTD2Algorithm_Validate_ShouldCorrectlyWeightByCharacterPosition(
      String documentNumber,
      String dateOfBirth,
      String dateOfExpiry,
      String optionalData,
      String compositeCheckDigit)
   {
      // Arrange.
      var value = GetTestValue(
         lineSeparator: _lineSeparatorNone,
         documentNumber: documentNumber,
         dateOfBirth: dateOfBirth,
         dateOfExpiry: dateOfExpiry,
         optionalData: optionalData,
         compositeCheckDigit: compositeCheckDigit);

      // Act/assert.
      _sut.Validate(value).Should().BeTrue();
   }

   [Theory]
   [InlineData("D231458907", "7408122", "1204159", "<<<<<<<", "6")]
   [InlineData("D23145890<", "7408122", "1204159", "AB1124<", "4")]     // Extended document number
   public void Icao9303SizeTD2Algorithm_Validate_ShouldReturnTrue_WhenValueContainsValidCheckDigits(
      String documentNumber,
      String dateOfBirth,
      String dateOfExpiry,
      String optionalData,
      String compositeCheckDigit)
   {
      // Arrange.
      var value = GetTestValue(
         lineSeparator: _lineSeparatorCrlf,
         documentNumber: documentNumber,
         dateOfBirth: dateOfBirth,
         dateOfExpiry: dateOfExpiry,
         optionalData: optionalData,
         compositeCheckDigit: compositeCheckDigit);

      // Act/assert.
      _sut.Validate(value).Should().BeTrue();
   }

   [Theory]
   [InlineData("D23145890<", "000007<", "0")]
   [InlineData("D23145890<", "00007<<", "8")]
   [InlineData("D23145890<", "0007<<<", "6")]
   [InlineData("D23145890<", "007<<<<", "0")]
   [InlineData("D23145890<", "07<<<<<", "8")]
   public void Icao9303SizeTD2Algorithm_Validate_ShouldReturnTrue_WhenValueContainsExtendedDocumentNumberWithValidCheckDigits(
      String documentNumber,
      String optionalData,
      String compositeCheckDigit)
   {
      // Arrange.
      var value = GetTestValue(
         lineSeparator: _lineSeparatorCrlf,
         documentNumber: documentNumber,
         optionalData: optionalData,
         compositeCheckDigit: compositeCheckDigit);

      // Act/assert.
      _sut.Validate(value).Should().BeTrue();
   }

   [Theory]
   [InlineData("D2314589A7")]       // Document number D231458907 with single char transcription error (0 -> A) with delta 10
   [InlineData("N2314589A7")]       // Document number D231458907 with single char transcription error (D -> N) with delta 10
   [InlineData("L89890C236")]       // Document number L898902C36 with two char transposition error (2C -> C2) with delta 10
   public void Icao9303SizeTD2Algorithm_Validate_ShouldReturnTrue_WhenDocumentNumberContainsUndetectableError(String documentNumber)
   {
      // Arrange.
      var value = GetTestValueWithCalculatedCompositeCheckDigit(documentNumber: documentNumber);

      // Act/assert.
      _sut.Validate(value).Should().BeTrue();
   }

   [Theory]
   [InlineData("D23145890<", "0B1124<")]     // Extended document number AB1124 with single char transcription error (A -> 0) with delta 10
   [InlineData("D23145890<", "AB8325<")]     // Extended document number AB3824 with two char transposition error (38 -> 83) with delta 5
   public void Icao9303SizeTD2Algorithm_Validate_ShouldReturnTrue_WhenExtendedDocumentNumberContainsUndetectableError(
      String documentNumber,
      String optionalData)
   {
      // Arrange.
      var value = GetTestValueWithCalculatedCompositeCheckDigit(
         documentNumber: documentNumber,
         optionalData: optionalData);

      // Act/assert.
      _sut.Validate(value).Should().BeTrue();
   }

   [Theory]
   [InlineData("8812728")]          // Date of birth 8812278 with two char transposition error (27 -> 72) with delta 5
   public void Icao9303SizeTD2Algorithm_Validate_ShouldReturnTrue_WhenDateOfBirthContainsUndetectableError(String dateOfBirth)
   {
      // Arrange.
      var value = GetTestValueWithCalculatedCompositeCheckDigit(dateOfBirth: dateOfBirth);

      // Act/assert.
      _sut.Validate(value).Should().BeTrue();
   }

   [Theory]
   [InlineData("8812728")]          // Date of expiry 8812278 with two char transposition error (27 -> 72) with delta 5
   public void Icao9303SizeTD2Algorithm_Validate_ShouldReturnTrue_WhenDateOfExpiryContainsUndetectableError(String dateOfExpiry)
   {
      // Arrange.
      var value = GetTestValueWithCalculatedCompositeCheckDigit(dateOfExpiry: dateOfExpiry);

      // Act/assert.
      _sut.Validate(value).Should().BeTrue();
   }

   [Theory]
   [InlineData("E231458907")]       // Document number D231458907 with single character transcription error (D -> E)
   [InlineData("D241458907")]       // Document number D231458907 with single digit transcription error (3 -> 4)
   [InlineData("2D31458907")]       // Document number D231458907 with two character transposition error (D2 -> 2D)
   [InlineData("D231548907")]       // Document number D231458907 with two digit transposition error (45 -> 54)
   public void Icao9303SizeTD2Algorithm_Validate_ShouldReturnFalse_WhenDocumentNumberContainsDetectableError(String documentNumber)
   {
      // Arrange.
      var value = GetTestValueWithCalculatedCompositeCheckDigit(documentNumber: documentNumber);

      // Act/assert.
      _sut.Validate(value).Should().BeFalse();
   }

   [Theory]
   [InlineData("D23145890<", "AC1124<")]     // Extended document number AB1124 with single character transcription error (B -> C)
   [InlineData("D23145890<", "BA1124<")]     // Extended document number AB1124 with two character transcription error (AB -> BA)
   [InlineData("D23145890<", "AB1214<")]     // Extended document number AB1124 with two character transcription error (12 -> 21)
   public void Icao9303SizeTD2Algorithm_Validate_ShouldReturnFalse_WhenExtendedDocumentNumberContainsDetectableError(
      String documentNumber,
      String optionalData)
   {
      // Arrange.
      var value = GetTestValueWithCalculatedCompositeCheckDigit(
         documentNumber: documentNumber,
         optionalData: optionalData);

      // Act/assert.
      _sut.Validate(value).Should().BeFalse();
   }

   [Theory]
   [InlineData("7409122")]          // Date of birth 7408122 with single digit transcription error (8 -> 9)
   [InlineData("7408212")]          // Date of birth 7408122 with two digit transposition error (12 -> 21)
   public void Icao9303SizeTD2Algorithm_Validate_ShouldReturnFalse_WhenDateOfBirthContainsDetectableError(String dateOfBirth)
   {
      // Arrange.
      var value = GetTestValueWithCalculatedCompositeCheckDigit(dateOfBirth: dateOfBirth);

      // Act/assert.
      _sut.Validate(value).Should().BeFalse();
   }

   [Theory]
   [InlineData("1203159")]          // Date of expiry 1204159 with single digit transcription error (4 -> 3)
   [InlineData("1201459")]          // Date of expiry 1204159 with two digit transposition error (41 -> 14)
   public void Icao9303SizeTD2Algorithm_Validate_ShouldReturnFalse_WhenDateOfExpiryContainsDetectableError(String dateOfExpiry)
   {
      // Arrange.
      var value = GetTestValueWithCalculatedCompositeCheckDigit(dateOfExpiry: dateOfExpiry);

      // Act/assert.
      _sut.Validate(value).Should().BeFalse();
   }

   [Theory]
   [InlineData("0")]
   [InlineData("1")]
   [InlineData("2")]
   [InlineData("3")]
   [InlineData("4")]
   [InlineData("5")]
   [InlineData("7")]
   [InlineData("8")]
   [InlineData("9")]
   public void Icao9303SizeTD2Algorithm_Validate_ShouldReturnFalse_WhenFieldCheckDigitsAreValidButCompositeCheckDigitIsNotValid(String compositeCheckDigit)
   {
      // Arrange.
      var value = GetTestValue(compositeCheckDigit: compositeCheckDigit);  // Composite check digit should be 6 based on other field values

      // Act/assert.
      _sut.Validate(value).Should().BeFalse();
   }

   [Theory]
   [InlineData("0000000000", "0000000", "0000000", "<<<<<<<", "0")]
   [InlineData("000000000<", "0000000", "0000000", "000000<", "0")]        // Extended document number requires at least one trailing filler character
   public void Icao9303SizeTD2Algorithm_Validate_ShouldReturnTrue_WhenFieldsAreAllZeros(
      String documentNumber,
      String dateOfBirth,
      String dateOfExpiry,
      String optionalData,
      String compositeCheckDigit)
   {
      // Arrange.
      var value = GetTestValue(
         documentNumber: documentNumber,
         dateOfBirth: dateOfBirth,
         dateOfExpiry: dateOfExpiry,
         optionalData: optionalData,
         compositeCheckDigit: compositeCheckDigit);

      // Act/assert.
      _sut.Validate(value).Should().BeTrue();
   }

   [Theory]
   [InlineData("<<<<<<<<<0", "<<<<<<0", "<<<<<<0", "<<<<<<<", "0")]
   [InlineData("<<<<<<<<<<", "<<<<<<0", "<<<<<<0", "0<<<<<<", "0")]        // If using extended document number then must have at least one digit (the check digit) before first filler char 
   public void Icao9303SizeTD2Algorithm_Validate_ShouldReturnTrue_WhenFieldsAreAllFillerCharacters(
      String documentNumber,
      String dateOfBirth,
      String dateOfExpiry,
      String optionalData,
      String compositeCheckDigit)
   {
      // Arrange.
      var value = GetTestValue(
         documentNumber: documentNumber,
         dateOfBirth: dateOfBirth,
         dateOfExpiry: dateOfExpiry,
         optionalData: optionalData,
         compositeCheckDigit: compositeCheckDigit);

      // Act/assert.
      _sut.Validate(value).Should().BeTrue();
   }

   [Theory]
   [InlineData("!231458907")]             // ! - symbol preceeding digit block
   [InlineData("D?31458907")]             // ? - symbol preceeding uppercase letter block
   [InlineData("D2]1458907")]             // ] - symbol preceeding lowercase letter block
   [InlineData("D23a458907")]             // a - lowercase letter
   [InlineData("D231~58907")]             // ~ - symbol following lowercase letter block
   [InlineData("D2314\u21538907")]        // Unicode fraction 1/3
   [InlineData("D23145\u0BE6907")]        // Unicode Tamil digit 0
   [InlineData("D231458\u00D607")]        // Unicode uppercase O with umlaut
   [InlineData("D2314589\u00F67")]        // Unicode lowercase o with umlaut
   public void Icao9303SizeTD2Algorithm_Validate_ShouldReturnFalse_WhenDocumentNumberContainsInvalidCharacter(String documentNumber)
   {
      // Arrange.
      var value = GetTestValueWithCalculatedCompositeCheckDigit(documentNumber: documentNumber);

      // Act/assert.
      _sut.Validate(value).Should().BeFalse();
   }

   [Theory]
   [InlineData("D23145890<", "!0<<<<<")]         // ! - symbol preceeding digit block
   [InlineData("D23145890<", "0?0<<<<")]         // ? - symbol preceeding uppercase letter block
   [InlineData("D23145890<", "00]0<<<")]         // ] - symbol preceeding lowercase letter block
   [InlineData("D23145890<", "000a0<<")]         // a - lowercase letter
   [InlineData("D23145890<", "0000~0<")]         // ~ - symbol following lowercase letter block
   [InlineData("D23145890<", "\u21530<<<<<")]    // ! - symbol preceeding digit block
   [InlineData("D23145890<", "0\u0BE60<<<<")]    // ? - symbol preceeding uppercase letter block
   [InlineData("D23145890<", "00\u00D60<<<")]    // ] - symbol preceeding lowercase letter block
   [InlineData("D23145890<", "000\u00F60<<")]    // a - lowercase letter
   [InlineData("D23145890<", "0000!0<")]         // ! - symbol preceeding digit block
   public void Icao9303SizeTD2Algorithm_Validate_ShouldReturnFalse_WhenExtendedDocumentNumberContainsInvalidCharacter(
      String documentNumber,
      String optionalData)
   {
      // Arrange.
      var value = GetTestValueWithCalculatedCompositeCheckDigit(
         documentNumber: documentNumber,
         optionalData: optionalData);

      // Act/assert.
      _sut.Validate(value).Should().BeFalse();
   }

   [Theory]
   [InlineData("!408122")]             // ! - symbol preceeding digit block
   [InlineData("7?08122")]             // ? - symbol preceeding uppercase letter block
   [InlineData("74A8122")]             // A - uppercase letter
   [InlineData("740]122")]             // ] - symbol preceeding lowercase letter block
   [InlineData("7408a22")]             // a - lowercase letter
   [InlineData("74081~2")]             // ~ - symbol following lowercase letter block
   [InlineData("74081\u21532")]        // Unicode fraction 1/3
   [InlineData("74081\u0BE62")]        // Unicode Tamil digit 0
   [InlineData("74081\u00D62")]        // Unicode uppercase O with umlaut
   [InlineData("74081\u00F62")]        // Unicode lowercase o with umlaut
   public void Icao9303SizeTD2Algorithm_Validate_ShouldReturnFalse_WhenDateOfBirthContainsInvalidCharacter(String dateOfBirth)
   {
      // Arrange.
      var value = GetTestValueWithCalculatedCompositeCheckDigit(dateOfBirth: dateOfBirth);

      // Act/assert.
      _sut.Validate(value).Should().BeFalse();
   }

   [Theory]
   [InlineData("!204159")]             // ! - symbol preceeding digit block
   [InlineData("1?04159")]             // ? - symbol preceeding uppercase letter block
   [InlineData("12A4159")]             // A - uppercase letter
   [InlineData("120]159")]             // ] - symbol preceeding lowercase letter block
   [InlineData("1204a59")]             // a - lowercase letter
   [InlineData("12041~9")]             // ~ - symbol following lowercase letter block
   [InlineData("12041\u21539")]        // Unicode fraction 1/3
   [InlineData("12041\u0BE69")]        // Unicode Tamil digit 0
   [InlineData("12041\u00D69")]        // Unicode uppercase O with umlaut
   [InlineData("12041\u00F69")]        // Unicode lowercase o with umlaut
   public void Icao9303SizeTD2Algorithm_Validate_ShouldReturnFalse_WhenDateOfExpiryContainsInvalidCharacter(String dateOfExpiry)
   {
      // Arrange.
      var value = GetTestValueWithCalculatedCompositeCheckDigit(dateOfExpiry: dateOfExpiry);

      // Act/assert.
      _sut.Validate(value).Should().BeFalse();
   }

   [Theory]
   [InlineData("D23145890!")]             // ! - symbol preceeding digit block
   [InlineData("D23145890?")]             // ? - symbol preceeding uppercase letter block
   [InlineData("D23145890A")]             // A - uppercase letter
   [InlineData("D23145890]")]             // ] - symbol preceeding lowercase letter block
   [InlineData("D23145890a")]             // a - lowercase letter
   [InlineData("D23145890~")]             // ~ - symbol following lowercase letter block
   [InlineData("D23145890\u2153")]        // Unicode fraction 1/3
   [InlineData("D23145890\u0BE6")]        // Unicode Tamil digit 0
   [InlineData("D23145890\u00D6")]        // Unicode uppercase O with umlaut
   [InlineData("D23145890\u00F6")]        // Unicode lowercase o with umlaut
   public void Icao9303SizeTD2Algorithm_Validate_ShouldReturnFalse_WhenDocumentNumberCheckDigitIsInvalidCharacter(String documentNumber)
   {
      // Arrange.
      var value = GetTestValueWithCalculatedCompositeCheckDigit(documentNumber: documentNumber);

      // Act/assert.
      _sut.Validate(value).Should().BeFalse();
   }

   [Theory]
   [InlineData("D23145890<", "0!<<<<<")]         // ! - symbol preceeding digit block
   [InlineData("D23145890<", "00?<<<<")]         // ? - symbol preceeding uppercase letter block
   [InlineData("D23145890<", "000]<<<")]         // ] - symbol preceeding lowercase letter block
   [InlineData("D23145890<", "0000a<<")]         // a - lowercase letter
   [InlineData("D23145890<", "00000~<")]         // ~ - symbol following lowercase letter block
   [InlineData("D23145890<", "0\u2153<<<<<")]    // ! - symbol preceeding digit block
   [InlineData("D23145890<", "00\u0BE6<<<<")]    // ? - symbol preceeding uppercase letter block
   [InlineData("D23145890<", "000\u00D6<<<")]    // ] - symbol preceeding lowercase letter block
   [InlineData("D23145890<", "0000\u00F6<<")]    // a - lowercase letter
   [InlineData("D23145890<", "00000!<")]         // ! - symbol preceeding digit block
   public void Icao9303SizeTD2Algorithm_Validate_ShouldReturnFalse_WhenExtendedDocumentNumberCheckDigitIsInvalidCharacter(
      String documentNumber,
      String optionalData)
   {
      // Arrange.
      var value = GetTestValueWithCalculatedCompositeCheckDigit(
         documentNumber: documentNumber,
         optionalData: optionalData);

      // Act/assert.
      _sut.Validate(value).Should().BeFalse();
   }

   [Theory]
   [InlineData("740812!")]             // ! - symbol preceeding digit block
   [InlineData("740812?")]             // ? - symbol preceeding uppercase letter block
   [InlineData("740812A")]             // A - uppercase letter
   [InlineData("740812]")]             // ] - symbol preceeding lowercase letter block
   [InlineData("740812a")]             // a - lowercase letter
   [InlineData("740812~")]             // ~ - symbol following lowercase letter block
   [InlineData("740812\u2153")]        // Unicode fraction 1/3
   [InlineData("740812\u0BE6")]        // Unicode Tamil digit 0
   [InlineData("740812\u00D6")]        // Unicode uppercase O with umlaut
   [InlineData("740812\u00F6")]        // Unicode lowercase o with umlaut
   public void Icao9303SizeTD2Algorithm_Validate_ShouldReturnFalse_WhenDateOfBirthCheckDigitIsInvalidCharacter(String dateOfBirth)
   {
      // Arrange.
      var value = GetTestValueWithCalculatedCompositeCheckDigit(dateOfBirth: dateOfBirth);

      // Act/assert.
      _sut.Validate(value).Should().BeFalse();
   }

   [Theory]
   [InlineData("120415!")]             // ! - symbol preceeding digit block
   [InlineData("120415?")]             // ? - symbol preceeding uppercase letter block
   [InlineData("120415A")]             // A - uppercase letter
   [InlineData("120415]")]             // ] - symbol preceeding lowercase letter block
   [InlineData("120415a")]             // a - lowercase letter
   [InlineData("120415~")]             // ~ - symbol following lowercase letter block
   [InlineData("120415\u2153")]        // Unicode fraction 1/3
   [InlineData("120415\u0BE6")]        // Unicode Tamil digit 0
   [InlineData("120415\u00D6")]        // Unicode uppercase O with umlaut
   [InlineData("120415\u00F6")]        // Unicode lowercase o with umlaut
   public void Icao9303SizeTD2Algorithm_Validate_ShouldReturnFalse_WhenDateOfExpiryCheckDigitIsInvalidCharacter(String dateOfExpiry)
   {
      // Arrange.
      var value = GetTestValueWithCalculatedCompositeCheckDigit(dateOfExpiry: dateOfExpiry);

      // Act/assert.
      _sut.Validate(value).Should().BeFalse();
   }

   [Theory]
   [InlineData("!")]             // ! - symbol preceeding digit block
   [InlineData("?")]             // ? - symbol preceeding uppercase letter block
   [InlineData("A")]             // A - uppercase letter
   [InlineData("]")]             // ] - symbol preceeding lowercase letter block
   [InlineData("a")]             // a - lowercase letter
   [InlineData("~")]             // ~ - symbol following lowercase letter block
   [InlineData("\u2153")]        // Unicode fraction 1/3
   [InlineData("\u0BE6")]        // Unicode Tamil digit 0
   [InlineData("\u00D6")]        // Unicode uppercase O with umlaut
   [InlineData("\u00F6")]        // Unicode lowercase o with umlaut
   public void Icao9303SizeTD2Algorithm_Validate_ShouldReturnFalse_WhenCompositeCheckDigitIsInvalidCharacter(String compositeCheckDigit)
   {
      // Arrange.
      var value = GetTestValue(compositeCheckDigit: compositeCheckDigit);

      // Act/assert.
      _sut.Validate(value).Should().BeFalse();
   }

   [Theory]
   [InlineData("I<UTOERIKSSON<<ANNA<MARIA<<<<<<<<<<<D231458907UTO7408122F1204159<<<<<<<6")]
   [InlineData("I<UTOQWERTY<<ASDF<<<<<<<<<<<<<<<<<<<\r\nD23145890<UTO7408122F1204159AB1124<4")]
   [InlineData("I<UTOSKYWALKER<<LUKE<<<<<<<<<<<<<<<<\nSTARWARS45UTO7705256M2405252<<<<<<<4")]
   public void Icao9303SizeTD2Algorithm_Validate_ShouldReturnTrue_ForBenchmarkValues(String value)
      => _sut.Validate(value).Should().BeTrue();

   #endregion
}
