// Ignore Spelling: Isan

namespace CheckDigits.Net.Tests.Unit.ValueSpecificAlgorithms;

public class IsanAlgorithmTests
{
   private readonly IsanAlgorithm _sut = new();

   #region AlgorithmDescription Property Tests
   // ==========================================================================
   // ==========================================================================

   [Fact]
   public void IsanAlgorithm_AlgorithmDescription_ShouldReturnExpectedValue()
      => _sut.AlgorithmDescription.Should().Be(Resources.IsanAlgorithmDescription);

   #endregion

   #region AlgorithmName Property Tests
   // ==========================================================================
   // ==========================================================================

   [Fact]
   public void IsanAlgorithm_AlgorithmName_ShouldReturnExpectedValue()
      => _sut.AlgorithmName.Should().Be(Resources.IsanAlgorithmName);

   #endregion

   #region Validate Tests
   // ==========================================================================
   // ==========================================================================

   [Fact]
   public void IsanAlgorithm_Validate_ShouldReturnFalse_WhenInputIsNull()
      => _sut.Validate(null!).Should().BeFalse();

   [Fact]
   public void IsanAlgorithm_Validate_ShouldReturnFalse_WhenInputIsEmpty()
      => _sut.Validate(String.Empty).Should().BeFalse();

   [Theory]
   [InlineData("0000ABCD1234FEDC700000008")]          // Valid MOD 37,36 value but incorrect length for unformatted ISAN
   [InlineData("0000ABCD1234FEDC7000000000W")]        // "
   public void IsanAlgorithm_Validate_ShouldReturnFalse_WhenInputIsNot26CharactersInLength(String value)
      => _sut.Validate(value).Should().BeFalse();

   [Theory]
   [InlineData("0000000000000000900000000A")]
   [InlineData("00000000000000009000000018")]
   [InlineData("00000000000000009000000026")]
   [InlineData("00000000000000009000000034")]
   [InlineData("00000000000000009000000042")]
   [InlineData("0000000000000000900000005Z")]
   [InlineData("0000000000000000900000006X")]
   [InlineData("0000000000000000900000007V")]
   [InlineData("0000000000000000900000008T")]
   [InlineData("0000000000000000900000009R")]
   [InlineData("000000000000000090000000AP")]
   [InlineData("000000000000000090000000BN")]
   [InlineData("000000000000000090000000CL")]
   [InlineData("000000000000000090000000DJ")]
   [InlineData("000000000000000090000000EH")]
   [InlineData("000000000000000090000000FF")]
   public void IsanAlgorithm_Validate_ShouldCorrectlyMapCharacterValues(String value)
   => _sut.Validate(value).Should().BeTrue();

   [Theory]
   [InlineData("00000000C36D002BK00000000E")]         // Full ISAN for Star Trek episode "Amok Time"
   [InlineData("00000000C36D004BC000000001")]         // Full ISAN for Star Trek episode "The Trouble With Tribbles"
   [InlineData("00000000D0A90011C000000001")]         // Full ISAN for Star Trek Next Gen episode "Yesterday's Enterprise"
   [InlineData("00000000D2D70009L00000000B")]         // Full ISAN for Star Trek DS9 episode "Trials And Tribble-ations"
   public void IsanAlgorithm_Validate_ShouldReturnTrue_WhenInputContainsValidCheckDigits(String value)
      => _sut.Validate(value).Should().BeTrue();

   [Theory]
   [InlineData("00000000C37D002BK00000000E")]         // 00000000C36D002BK00000000E with single digit transcription error 6 -> 7
   [InlineData("00000000B36D002BK00000000E")]         // 00000000C36D002BK00000000E with single char transcription error C -> B
   [InlineData("0000000042D70009L00000000B")]         // 00000000D2D70009L00000000B with single char transcription error D -> 4
   [InlineData("00000000C63D004BC000000001")]         // 00000000C36D004BC000000001 with two digit transposition error 36 -> 63
   [InlineData("0000ACBD1234FEDC700000000G")]         // 0000ABCD1234FEDC700000000G with two char transposition error BC -> CB
   [InlineData("0000ABC1D234FEDC700000000G")]         // 0000ABCD1234FEDC700000000G with two char transposition error D1 -> 1D
   [InlineData("1155AABB3344CCDD500000000M")]         // 1122AABB3344CCDD500000000M with two digit twin error 22 -> 55
   [InlineData("1122AAEE3344CCDD500000000M")]         // 1122AABB3344CCDD500000000M with two char twin error BB -> EE
   [InlineData("2112AABB3344CCDD500000000M")]         // 1122AABB3344CCDD500000000M with jump transposition error 112 -> 211
   [InlineData("1122BAAB3344CCDD500000000M")]         // 1122AABB3344CCDD500000000M with jump transposition error AAB -> BAA
   public void IsanAlgorithm_Validate_ShouldReturnFalse_WhenInputContainsDetectableFirstCheckDigitError(String value)
      => _sut.Validate(value).Should().BeFalse();

   [Theory]
   [InlineData("0000ABCD1234FEDC71634ABCD9")]         // 0000ABCD1234FEDC71234ABCD9 with single digit transcription error 2 -> 6
   [InlineData("0000ABCD1234FEDC71234EBCD9")]         // 0000ABCD1234FEDC71234ABCD9 with single char transcription error A -> E
   [InlineData("0000ABCD1234FEDC71234A9CD9")]         // 0000ABCD1234FEDC71234ABCD9 with single char transcription error B -> 9
   [InlineData("0000ABCD1234FEDC71243ABCD9")]         // 0000ABCD1234FEDC71234ABCD9 with two digit transposition error 34 -> 43
   [InlineData("0000ABCD1234FEDC71234ACBD9")]         // 0000ABCD1234FEDC71234ABCD9 with two char transposition error BC -> CB
   [InlineData("0000ABCD1234FEDC71155AABB6")]         // 0000ABCD1234FEDC71122AABB6 with two digit twin error 22 -> 55
   [InlineData("0000ABCD1234FEDC71122AAEE6")]         // 0000ABCD1234FEDC71122AABB6 with two char twin error BB -> EE
   [InlineData("0000ABCD1234FEDC72112AABB6")]         // 0000ABCD1234FEDC71122AABB6 with jump transposition error 112 -> 211
   [InlineData("0000ABCD1234FEDC71122BAAB6")]         // 0000ABCD1234FEDC71122AABB6 with jump transposition error AAB -> BAA
   public void IsanAlgorithm_Validate_ShouldReturnFalse_WhenInputContainsDetectableSecondCheckDigitError(String value)
      => _sut.Validate(value).Should().BeFalse();

   [Theory]
   [InlineData("123456789ABCDEFGN000000005")]         // Valid MOD 37,36 value but not ISAN - G is out of range

   // Invalid char in root/episode segment
   [InlineData("!0000000C36D002BK00000000E")]         // ! - symbol preceding digit block
   [InlineData("0?000000C36D002BK00000000E")]         // ? - symbol preceding uppercase letter block
   [InlineData("00]00000C36D002BK00000000E")]         // ] - symbol preceding lowercase letter block
   [InlineData("000a0000C36D002BK00000000E")]         // a - lowercase letter
   [InlineData("0000~000C36D002BK00000000E")]         // ~ - symbol following lowercase letter block
   [InlineData("00000\u215300C36D002BK00000000E")]    // Unicode fraction 1/3
   [InlineData("000000\u0BE60C36D002BK00000000E")]    // Unicode Tamil digit 0
   [InlineData("0000000\u00D6C36D002BK00000000E")]    // Unicode uppercase O with umlaut
   [InlineData("00000000\u00F636D002BK00000000E")]    // Unicode lowercase o with umlaut
   [InlineData("00000000C!6D002BK00000000E")]         // ! - symbol preceding digit block
   [InlineData("00000000C3?D002BK00000000E")]         // ? - symbol preceding uppercase letter block
   [InlineData("00000000C36]002BK00000000E")]         // ] - symbol preceding lowercase letter block
   [InlineData("00000000C36Da02BK00000000E")]         // a - lowercase letter
   [InlineData("00000000C36D0~2BK00000000E")]         // ~ - symbol following lowercase letter block
   [InlineData("00000000C36D00\u2153BK00000000E")]    // Unicode fraction 1/3
   [InlineData("00000000C36D002\u0BE6K00000000E")]    // Unicode Tamil digit 0

   // Invalid char in version segment
   [InlineData("00000000C36D002BK\u00D60000000E")]    // Unicode uppercase O with umlaut
   [InlineData("00000000C36D002BK0\u00F6000000E")]    // Unicode lowercase o with umlaut

   [InlineData("00000000C36D002BK00!00000E")]         // ! - symbol preceding digit block
   [InlineData("00000000C36D002BK000?0000E")]         // ? - symbol preceding uppercase letter block
   [InlineData("00000000C36D002BK0000]000E")]         // ] - symbol preceding lowercase letter block
   [InlineData("00000000C36D002BK00000a00E")]         // a - lowercase letter
   [InlineData("00000000C36D002BK000000~0E")]         // ~ - symbol following lowercase letter block
   [InlineData("00000000C36D002BK0000000\u2153E")]    // Unicode fraction 1/3

   public void IsanAlgorithm_Validate_ShouldReturnFalse_WhenInputContainsInvalidCharacter(String value)
      => _sut.Validate(value).Should().BeFalse();

   [Theory]
   // Root/episode segment check character
   [InlineData("00000000C37D002B!00000000E")]         // ! - symbol preceding digit block
   [InlineData("00000000C37D002B?00000000E")]         // ? - symbol preceding uppercase letter block
   [InlineData("00000000C37D002B]00000000E")]         // ] - symbol preceding lowercase letter block
   [InlineData("00000000C37D002Ba00000000E")]         // a - lowercase letter
   [InlineData("00000000C37D002B~00000000E")]         // ~ - symbol following lowercase letter block
   [InlineData("00000000C37D002B\u215300000000E")]    // Unicode fraction 1/3
   [InlineData("00000000C37D002B\u0BE600000000E")]    // Unicode Tamil digit 0
   [InlineData("00000000C37D002B\u00D600000000E")]    // Unicode uppercase O with umlaut
   [InlineData("00000000C37D002B\u00F600000000E")]    // Unicode lowercase o with umlaut

   // Version segment check character
   [InlineData("00000000C37D002BK00000000!")]         // ! - symbol preceding digit block
   [InlineData("00000000C37D002BK00000000?")]         // ? - symbol preceding uppercase letter block
   [InlineData("00000000C37D002BK00000000]")]         // ] - symbol preceding lowercase letter block
   [InlineData("00000000C37D002BK00000000a")]         // a - lowercase letter
   [InlineData("00000000C37D002BK00000000~")]         // ~ - symbol following lowercase letter block
   [InlineData("00000000C37D002BK00000000\u2153")]    // Unicode fraction 1/3
   [InlineData("00000000C37D002BK00000000\u0BE6")]    // Unicode Tamil digit 0
   [InlineData("00000000C37D002BK00000000\u00D6")]    // Unicode uppercase O with umlaut
   [InlineData("00000000C37D002BK00000000\u00F6")]    // Unicode lowercase o with umlaut
   public void IsanAlgorithm_Validate_ShouldReturnFalse_WhenInputContainsInvalidCheckCharacter(String value)
      => _sut.Validate(value).Should().BeFalse();

   [Theory]
   [InlineData("D02C42E954183EE2Q1291C8AEO")]
   [InlineData("C594660A8B2E5D22X6DDA3272E")]
   [InlineData("E9530C32BC0EE83B269867B20F")]
   public void IsanAlgorithm_Validate_ShouldReturnTrue_ForBenchmarkValues(String value)
      => _sut.Validate(value).Should().BeTrue();

   #endregion

   #region ValidateFormatted Tests
   // ==========================================================================
   // ==========================================================================

   [Fact]
   public void IsanAlgorithm_ValidateFormatted_ShouldReturnFalse_WhenInputIsNull()
      => _sut.ValidateFormatted(null!).Should().BeFalse();

   [Fact]
   public void IsanAlgorithm_ValidateFormatted_ShouldReturnFalse_WhenInputIsEmpty()
      => _sut.ValidateFormatted(String.Empty).Should().BeFalse();

   [Theory]
   [InlineData("ISAN 0000-ABCD-1234-FEDY")]                    // Valid MOD 37,36 value but incorrect length for formatted ISAN
   [InlineData("ISAN 0000-ABCD-1234-FEDC-B-R")]                // "
   [InlineData("ISAN 0000-ABCD-1234-FEDC-7-0000-0008")]        // "
   [InlineData("ISAN 0000-ABCD-1234-FEDC-7-0000-00000W")]      // "
   public void IsanAlgorithm_ValidateFormatted_ShouldReturnFalse_WhenValueIsInvalidLength(String value)
      => _sut.ValidateFormatted(value).Should().BeFalse();

   [Theory]
   [InlineData("ISAN 0000-0000-0000-0000-9-0000-0000-A")]
   [InlineData("ISAN 0000-0000-0000-0000-9-0000-0001-8")]
   [InlineData("ISAN 0000-0000-0000-0000-9-0000-0002-6")]
   [InlineData("ISAN 0000-0000-0000-0000-9-0000-0003-4")]
   [InlineData("ISAN 0000-0000-0000-0000-9-0000-0004-2")]
   [InlineData("ISAN 0000-0000-0000-0000-9-0000-0005-Z")]
   [InlineData("ISAN 0000-0000-0000-0000-9-0000-0006-X")]
   [InlineData("ISAN 0000-0000-0000-0000-9-0000-0007-V")]
   [InlineData("ISAN 0000-0000-0000-0000-9-0000-0008-T")]
   [InlineData("ISAN 0000-0000-0000-0000-9-0000-0009-R")]
   [InlineData("ISAN 0000-0000-0000-0000-9-0000-000A-P")]
   [InlineData("ISAN 0000-0000-0000-0000-9-0000-000B-N")]
   [InlineData("ISAN 0000-0000-0000-0000-9-0000-000C-L")]
   [InlineData("ISAN 0000-0000-0000-0000-9-0000-000D-J")]
   [InlineData("ISAN 0000-0000-0000-0000-9-0000-000E-H")]
   [InlineData("ISAN 0000-0000-0000-0000-9-0000-000F-F")]
   public void IsanAlgorithm_ValidateFormatted_ShouldCorrectlyMapCharacterValues(String value)
   => _sut.ValidateFormatted(value).Should().BeTrue();

   [Theory]
   [InlineData("isan 0000-0001-8947-0000-8")]
   [InlineData("HSAN 0000-0001-8947-0000-8")]
   [InlineData("ITAN 0000-0001-8947-0000-8")]
   [InlineData("ISBN 0000-0001-8947-0000-8")]
   [InlineData("ISAO 0000-0001-8947-0000-8")]
   [InlineData("0000-0001-8947-0000-8")]
   [InlineData("ISAN0000-0001-8947-0000-8")]
   [InlineData("ISAN 00000001-8947-0000-8")]
   [InlineData("ISAN 0000-00018947-0000-8")]
   [InlineData("ISAN 0000-0001-89470000-8")]
   [InlineData("ISAN 0000-0001-8947-00008")]
   [InlineData("ISAN 00000-001-8947-0000-8")]
   [InlineData("ISAN 0000-000-18947-0000-8")]
   [InlineData("ISAN 0000-0001-894-70000-8")]
   [InlineData("ISAN 0000-0001-8947-000-08")]
   [InlineData("isan 0000-0000-C36D-002B-K-0000-0000-E")]
   [InlineData("HSAN 0000-0000-C36D-002B-K-0000-0000-E")]
   [InlineData("ITAN 0000-0000-C36D-002B-K-0000-0000-E")]
   [InlineData("ISBN 0000-0000-C36D-002B-K-0000-0000-E")]
   [InlineData("ISAO 0000-0000-C36D-002B-K-0000-0000-E")]
   [InlineData("ISAN0000-0000-C36D-002B-K-0000-0000-E")]
   [InlineData("ISAN 00000000-C36D-002B-K-0000-0000-E")]
   [InlineData("ISAN 0000-0000C36D-002B-K-0000-0000-E")]
   [InlineData("ISAN 0000-0000-C36D002B-K-0000-0000-E")]
   [InlineData("ISAN 0000-0000-C36D-002BK-0000-0000-E")]
   [InlineData("ISAN 0000-0000-C36D-002B-K0000-0000-E")]
   [InlineData("ISAN 0000-0000-C36D-002B-K-00000000-E")]
   [InlineData("ISAN 0000-0000-C36D-002B-K-0000-0000E")]
   [InlineData("ISAN 000-00000-C36D-002B-K-0000-0000-E")]
   [InlineData("ISAN 0000-000-0C36D-002B-K-0000-0000-E")]
   [InlineData("ISAN 0000-0000-C36-D002B-K-0000-0000-E")]
   [InlineData("ISAN 0000-0000-C36D-002-BK-0000-0000-E")]
   [InlineData("ISAN 0000-0000-C36D-002B--K0000-0000-E")]
   [InlineData("ISAN 0000-0000-C36D-002B-K-000-00000-E")]
   [InlineData("ISAN 0000-0000-C36D-002B-K-0000-000-0E")]
   public void IsanAlgorithm_ValidateFormatted_ShouldReturnFalse_WhenValueHasInvalidFormat(String value)
      => _sut.ValidateFormatted(value).Should().BeFalse();

   [Theory]
   [InlineData("ISAN 0000-0001-8947-0000-8")]               // Example value from Wikipedia
   [InlineData("ISAN B159-D8FA-0124-0000-K")]               // Example from https://www.isan.org/docs/isan_check_digit_calculation_v2.0.pdf
   [InlineData("ISAN 0000-0000-C36D-002B-K-0000-0000-E")]   // Full ISAN for Star Trek episode "Amok Time"
   [InlineData("ISAN 0000-0000-C36D-004B-C-0000-0000-1")]   // Full ISAN for Star Trek episode "The Trouble With Tribbles"
   [InlineData("ISAN 0000-0000-D0A9-0011-C-0000-0000-1")]   // Full ISAN for Star Trek Next Gen episode "Yesterday's Enterprise"
   [InlineData("ISAN 0000-0000-D2D7-0009-L-0000-0000-B")]   // Full ISAN for Star Trek DS9 episode "Trials And Tribble-ations"
   public void IsanAlgorithm_ValidateFormatted_ShouldReturnTrue_WhenValueContainsValidCheckDigit(String value)
      => _sut.ValidateFormatted(value).Should().BeTrue();

   [Theory]
   [InlineData("ISAN 0000-0000-C37D-002B-K")]               // ISAN 0000-0000-C36D-002B-K with single digit transcription error 6 -> 7
   [InlineData("ISAN 0000-0000-B36D-002B-K")]               // ISAN 0000-0000-C36D-002B-K with single char transcription error C -> B
   [InlineData("ISAN 0000-0000-42D7-0009-L")]               // ISAN 0000-0000-D2D7-0009-L with single char transcription error D -> 4
   [InlineData("ISAN 0000-0000-C63D-004B-C")]               // ISAN 0000-0000-C36D-004B-C with two digit transposition error 36 -> 63
   [InlineData("ISAN 0000-ACBD-1234-FEDC-7")]               // ISAN 0000-ABCD-1234-FEDC-7 with two char transposition error BC -> CB
   [InlineData("ISAN 0000-ABC1-D234-FEDC-7")]               // ISAN 0000-ABCD-1234-FEDC-7 with two char transposition error D1 -> 1D
   [InlineData("ISAN 1155-AABB-3344-CCDD-5")]               // ISAN 1122-AABB-3344-CCDD-5 with two digit twin error 22 -> 55
   [InlineData("ISAN 1122-AAEE-3344-CCDD-5")]               // ISAN 1122-AABB-3344-CCDD-5 with two char twin error BB -> EE
   [InlineData("ISAN 2112-AABB-3344-CCDD-5")]               // ISAN 1122-AABB-3344-CCDD-5 with jump transposition error 112 -> 211
   [InlineData("ISAN 1122-BAAB-3344-CCDD-5")]               // ISAN 1122-AABB-3344-CCDD-5 with jump transposition error AAB -> BAA

   [InlineData("ISAN 0000-0000-C37D-002B-K-0000-0000-E")]   // ISAN 0000-0000-C36D-002B-K-0000-0000E with single digit transcription error 6 -> 7
   [InlineData("ISAN 0000-0000-B36D-002B-K-0000-0000-E")]   // ISAN 0000-0000-C36D-002B-K-0000-0000E with single char transcription error C -> B
   [InlineData("ISAN 0000-0000-42D7-0009-L-0000-0000-B")]   // ISAN 0000-0000-D2D7-0009-L-0000-0000B with single char transcription error D -> 4
   [InlineData("ISAN 0000-0000-C63D-004B-C-0000-0000-1")]   // ISAN 0000-0000-C36D-004B-C-0000-00001 with two digit transposition error 36 -> 63
   [InlineData("ISAN 0000-ACBD-1234-FEDC-7-0000-0000-G")]   // ISAN 0000-ABCD-1234-FEDC-7-0000-0000G with two char transposition error BC -> CB
   [InlineData("ISAN 0000-ABC1-D234-FEDC-7-0000-0000-G")]   // ISAN 0000-ABCD-1234-FEDC-7-0000-0000G with two char transposition error D1 -> 1D
   [InlineData("ISAN 1155-AABB-3344-CCDD-5-0000-0000-M")]   // ISAN 1122-AABB-3344-CCDD-5-0000-0000M with two digit twin error 22 -> 55
   [InlineData("ISAN 1122-AAEE-3344-CCDD-5-0000-0000-M")]   // ISAN 1122-AABB-3344-CCDD-5-0000-0000M with two char twin error BB -> EE
   [InlineData("ISAN 2112-AABB-3344-CCDD-5-0000-0000-M")]   // ISAN 1122-AABB-3344-CCDD-5-0000-0000M with jump transposition error 112 -> 211
   [InlineData("ISAN 1122-BAAB-3344-CCDD-5-0000-0000-M")]   // ISAN 1122-AABB-3344-CCDD-5-0000-0000M with jump transposition error AAB -> BAA
   public void IsanAlgorithm_ValidateFormatted_ShouldReturnFalse_WhenInputContainsDetectableFirstCheckDigitError(String value)
      => _sut.ValidateFormatted(value).Should().BeFalse();

   [Theory]
   [InlineData("ISAN 0000-ABCD-1234-FEDC-7-1634-ABCD-9")]   // ISAN 0000-ABCD-1234-FEDC-7-1234-ABCD-9 with single digit transcription error 2 -> 6
   [InlineData("ISAN 0000-ABCD-1234-FEDC-7-1234-EBCD-9")]   // ISAN 0000-ABCD-1234-FEDC-7-1234-ABCD-9 with single char transcription error A -> E
   [InlineData("ISAN 0000-ABCD-1234-FEDC-7-1234-A9CD-9")]   // ISAN 0000-ABCD-1234-FEDC-7-1234-ABCD-9 with single char transcription error B -> 9
   [InlineData("ISAN 0000-ABCD-1234-FEDC-7-1243-ABCD-9")]   // ISAN 0000-ABCD-1234-FEDC-7-1234-ABCD-9 with two digit transposition error 34 -> 43
   [InlineData("ISAN 0000-ABCD-1234-FEDC-7-1234-ACBD-9")]   // ISAN 0000-ABCD-1234-FEDC-7-1234-ABCD-9 with two char transposition error BC -> CB
   [InlineData("ISAN 0000-ABCD-1234-FEDC-7-1155-AABB-6")]   // ISAN 0000-ABCD-1234-FEDC-7-1122-AABB-6 with two digit twin error 22 -> 55
   [InlineData("ISAN 0000-ABCD-1234-FEDC-7-1122-AAEE-6")]   // ISAN 0000-ABCD-1234-FEDC-7-1122-AABB-6 with two char twin error BB -> EE
   [InlineData("ISAN 0000-ABCD-1234-FEDC-7-2112-AABB-6")]   // ISAN 0000-ABCD-1234-FEDC-7-1122-AABB-6 with jump transposition error 112 -> 211
   [InlineData("ISAN 0000-ABCD-1234-FEDC-7-1122-BAAB-6")]   // ISAN 0000-ABCD-1234-FEDC-7-1122-AABB-6 with jump transposition error AAB -> BAA
   public void IsanAlgorithm_ValidateFormatted_ShouldReturnFalse_WhenInputContainsDetectableSecondCheckDigitError(String value)
      => _sut.ValidateFormatted(value).Should().BeFalse();

   [Theory]
   [InlineData("ISAN 1234-5678-9ABC-DEFG-N-0000-0000-5")]      // Valid MOD 37,36 value but not ISAN - G is out of range
   [InlineData("ISAN 1111-2222-3333-4444-7-ABCD-EFGH-B")]      // Valid MOD 37,36 value but not ISAN - G,H are out of range

   // Invalid char in root/episode segment without version segment 
   [InlineData("ISAN !000-0000-C36D-002B-K")]                  // ! - symbol preceding digit block
   [InlineData("ISAN 0?00-0000-C36D-002B-K")]                  // ? - symbol preceding uppercase letter block
   [InlineData("ISAN 00]0-0000-C36D-002B-K")]                  // ] - symbol preceding lowercase letter block
   [InlineData("ISAN 000a-0000-C36D-002B-K")]                  // a - lowercase letter
   [InlineData("ISAN 0000-~000-C36D-002B-K")]                  // ~ - symbol following lowercase letter block
   [InlineData("ISAN 0000-0\u215300-C36D-002B-K")]             // Unicode fraction 1/3
   [InlineData("ISAN 0000-00\u0BE60-C36D-002B-K")]             // Unicode Tamil digit 0
   [InlineData("ISAN 0000-000\u00D6-C36D-002B-K")]             // Unicode uppercase O with umlaut
   [InlineData("ISAN 0000-0000-\u00F636D-002B-K")]             // Unicode lowercase o with umlaut
   [InlineData("ISAN 0000-0000-C!6D-002B-K")]                  // ! - symbol preceding digit block
   [InlineData("ISAN 0000-0000-C3?D-002B-K")]                  // ? - symbol preceding uppercase letter block
   [InlineData("ISAN 0000-0000-C36]-002B-K")]                  // ] - symbol preceding lowercase letter block
   [InlineData("ISAN 0000-0000-C36D-a02B-K")]                  // a - lowercase letter
   [InlineData("ISAN 0000-0000-C36D-0~2B-K")]                  // ~ - symbol following lowercase letter block
   [InlineData("ISAN 0000-0000-C36D-00\u2153B-K")]             // Unicode fraction 1/3
   [InlineData("ISAN 0000-0000-C36D-002\u0BE6-K")]             // Unicode Tamil digit 0

   // Invalid char in root/episode segment
   [InlineData("ISAN !000-0000-C36D-002B-K-0000-0000-E")]      // ! - symbol preceding digit block
   [InlineData("ISAN 0?00-0000-C36D-002B-K-0000-0000-E")]      // ? - symbol preceding uppercase letter block
   [InlineData("ISAN 00]0-0000-C36D-002B-K-0000-0000-E")]      // ] - symbol preceding lowercase letter block
   [InlineData("ISAN 000a-0000-C36D-002B-K-0000-0000-E")]      // a - lowercase letter
   [InlineData("ISAN 0000-~000-C36D-002B-K-0000-0000-E")]      // ~ - symbol following lowercase letter block
   [InlineData("ISAN 0000-0\u215300-C36D-002B-K-0000-0000-E")] // Unicode fraction 1/3
   [InlineData("ISAN 0000-00\u0BE60-C36D-002B-K-0000-0000-E")] // Unicode Tamil digit 0
   [InlineData("ISAN 0000-000\u00D6-C36D-002B-K-0000-0000-E")] // Unicode uppercase O with umlaut
   [InlineData("ISAN 0000-0000-\u00F636D-002B-K-0000-0000-E")] // Unicode lowercase o with umlaut
   [InlineData("ISAN 0000-0000-C!6D-002B-K-0000-0000-E")]      // ! - symbol preceding digit block
   [InlineData("ISAN 0000-0000-C3?D-002B-K-0000-0000-E")]      // ? - symbol preceding uppercase letter block
   [InlineData("ISAN 0000-0000-C36]-002B-K-0000-0000-E")]      // ] - symbol preceding lowercase letter block
   [InlineData("ISAN 0000-0000-C36D-a02B-K-0000-0000-E")]      // a - lowercase letter
   [InlineData("ISAN 0000-0000-C36D-0~2B-K-0000-0000-E")]      // ~ - symbol following lowercase letter block
   [InlineData("ISAN 0000-0000-C36D-00\u2153B-K-0000-0000-E")] // Unicode fraction 1/3
   [InlineData("ISAN 0000-0000-C36D-002\u0BE6-K-0000-0000-E")] // Unicode Tamil digit 0

   // Invalid char in version segment
   [InlineData("ISAN 0000-0000-C36D-002B-K-\u00D6000-0000-E")] // Unicode uppercase O with umlaut
   [InlineData("ISAN 0000-0000-C36D-002B-K-0\u00F600-0000-E")] // Unicode lowercase o with umlaut
   [InlineData("ISAN 0000-0000-C36D-002B-K-00!0-0000-E")]      // ! - symbol preceding digit block
   [InlineData("ISAN 0000-0000-C36D-002B-K-000?-0000-E")]      // ? - symbol preceding uppercase letter block
   [InlineData("ISAN 0000-0000-C36D-002B-K-0000-]000-E")]      // ] - symbol preceding lowercase letter block
   [InlineData("ISAN 0000-0000-C36D-002B-K-0000-0a00-E")]      // a - lowercase letter
   [InlineData("ISAN 0000-0000-C36D-002B-K-0000-00~0-E")]      // ~ - symbol following lowercase letter block
   [InlineData("ISAN 0000-0000-C36D-002B-K-0000-000\u2153-E")] // Unicode fraction 1/3


   public void IsanAlgorithm_ValidateFormatted_ShouldReturnFalse_WhenInputContainsInvalidCharacter(String value)
      => _sut.ValidateFormatted(value).Should().BeFalse();

   [Theory]
   [InlineData("ISAN 0000-0000-C36D-002B-+-0000-0000-E")]
   [InlineData("ISAN 0000-0000-C36D-002B-:-0000-0000-E")]
   [InlineData("ISAN 0000-0000-C36D-002B-^-0000-0000-E")]
   [InlineData("ISAN 0000-0000-C36D-002B-K-0000-0000-+")]
   [InlineData("ISAN 0000-0000-C36D-002B-K-0000-0000-:")]
   [InlineData("ISAN 0000-0000-C36D-002B-K-0000-0000-^")]

   // Invalid char in root/episode segment without version segment 
   [InlineData("ISAN 0000-0000-C37D-002B-!")]                  // ! - symbol preceding digit block
   [InlineData("ISAN 0000-0000-C37D-002B-?")]                  // ? - symbol preceding uppercase letter block
   [InlineData("ISAN 0000-0000-C37D-002B-]")]                  // ] - symbol preceding lowercase letter block
   [InlineData("ISAN 0000-0000-C37D-002B-a")]                  // a - lowercase letter
   [InlineData("ISAN 0000-0000-C37D-002B-~")]                  // ~ - symbol following lowercase letter block
   [InlineData("ISAN 0000-0000-C37D-002B-\u2153")]             // Unicode fraction 1/3
   [InlineData("ISAN 0000-0000-C37D-002B-\u0BE6")]             // Unicode Tamil digit 0
   [InlineData("ISAN 0000-0000-C37D-002B-\u00D6")]             // Unicode uppercase O with umlaut
   [InlineData("ISAN 0000-0000-C37D-002B-\u00F6")]             // Unicode lowercase o with umlaut

   // Root/episode segment check character
   [InlineData("ISAN 0000-0000-C37D-002B-!-0000-0000-E")]      // ! - symbol preceding digit block
   [InlineData("ISAN 0000-0000-C37D-002B-?-0000-0000-E")]      // ? - symbol preceding uppercase letter block
   [InlineData("ISAN 0000-0000-C37D-002B-]-0000-0000-E")]      // ] - symbol preceding lowercase letter block
   [InlineData("ISAN 0000-0000-C37D-002B-a-0000-0000-E")]      // a - lowercase letter
   [InlineData("ISAN 0000-0000-C37D-002B-~-0000-0000-E")]      // ~ - symbol following lowercase letter block
   [InlineData("ISAN 0000-0000-C37D-002B-\u2153-0000-0000-E")] // Unicode fraction 1/3
   [InlineData("ISAN 0000-0000-C37D-002B-\u0BE6-0000-0000-E")] // Unicode Tamil digit 0
   [InlineData("ISAN 0000-0000-C37D-002B-\u00D6-0000-0000-E")] // Unicode uppercase O with umlaut
   [InlineData("ISAN 0000-0000-C37D-002B-\u00F6-0000-0000-E")] // Unicode lowercase o with umlaut

   // Version segment check character
   [InlineData("ISAN 0000-0000-C37D-002B-K-0000-0000-!")]      // ! - symbol preceding digit block
   [InlineData("ISAN 0000-0000-C37D-002B-K-0000-0000-?")]      // ? - symbol preceding uppercase letter block
   [InlineData("ISAN 0000-0000-C37D-002B-K-0000-0000-]")]      // ] - symbol preceding lowercase letter block
   [InlineData("ISAN 0000-0000-C37D-002B-K-0000-0000-a")]      // a - lowercase letter
   [InlineData("ISAN 0000-0000-C37D-002B-K-0000-0000-~")]      // ~ - symbol following lowercase letter block
   [InlineData("ISAN 0000-0000-C37D-002B-K-0000-0000-\u2153")] // Unicode fraction 1/3
   [InlineData("ISAN 0000-0000-C37D-002B-K-0000-0000-\u0BE6")] // Unicode Tamil digit 0
   [InlineData("ISAN 0000-0000-C37D-002B-K-0000-0000-\u00D6")] // Unicode uppercase O with umlaut
   [InlineData("ISAN 0000-0000-C37D-002B-K-0000-0000-\u00F6")] // Unicode lowercase o with umlaut
   public void IsanAlgorithm_ValidateFormatted_ShouldReturnFalse_WhenInputContainsInvalidCheckCharacter(String value)
      => _sut.ValidateFormatted(value).Should().BeFalse();

   [Theory]
   [InlineData("ISAN D02C-42E9-5418-3EE2-Q")]
   [InlineData("ISAN C594-660A-8B2E-5D22-X")]
   [InlineData("ISAN E953-0C32-BC0E-E83B-2")]
   [InlineData("ISAN D02C-42E9-5418-3EE2-Q-1291-C8AE-O")]
   [InlineData("ISAN C594-660A-8B2E-5D22-X-6DDA-3272-E")]
   [InlineData("ISAN E953-0C32-BC0E-E83B-2-6986-7B20-F")]
   public void IsanAlgorithm_ValidateFormatted_ShouldReturnTrue_ForBenchmarkValues(String value)
      => _sut.ValidateFormatted(value).Should().BeTrue();

   #endregion
}
