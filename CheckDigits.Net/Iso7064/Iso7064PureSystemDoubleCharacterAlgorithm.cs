namespace CheckDigits.Net.Iso7064;

/// <summary>
///   Generic ISO/IEC 7064 pure system algorithm (i.e. an algorithm that uses a
///   single modulus) that generates two check characters.
/// </summary>
/// <remarks>
///   This algorithm implements <see cref="IMaskedCheckDigitAlgorithm"/> and can
///   validate values that contain non-check digit characters (such as spaces or
///   dashes included for human readability) when used with an
///   <see cref="ICheckDigitMask"/>. Note that the trailing two check digit
///   characters are never masked.
/// </remarks>
public class Iso7064PureSystemDoubleCharacterAlgorithm : IDoubleCheckDigitAlgorithm, IMaskedCheckDigitAlgorithm
{
   private const Int32 ValidateMinLength = 3;

   private readonly IAlphabet _alphabet;
   private readonly Int32 _modulus;
   private readonly Int32 _radix;
   private readonly Int32 _reduceThreshold;

   /// <summary>
   ///   Initializes a new instance of the
   ///   <see cref="Iso7064PureSystemDoubleCharacterAlgorithm"/> class.
   /// </summary>
   /// <param name="algorithmName">
   ///   The algorithm name.
   /// </param>
   /// <param name="algorithmDescription">
   ///   Description of the algorithm.
   /// </param>
   /// <param name="modulus">
   ///   The value used by the algorithm modulus operation.
   /// </param>
   /// <param name="radix">
   ///   The base of the geometric progression used by the algorithm.
   /// </param>
   /// <param name="alphabet">
   ///   <see cref="IAlphabet"/> used to map characters to their integer
   ///   equivalents and vice versa.
   /// </param>
   /// <exception cref="ArgumentNullException">
   ///   <paramref name="algorithmName"/> is <see langword="null"/>.
   ///   - or -
   ///   <paramref name="algorithmDescription"/> is <see langword="null"/>.
   ///   - or -
   ///   <paramref name="alphabet"/> is <see langword="null"/>.
   /// </exception>
   /// <exception cref="ArgumentException">
   ///   <paramref name="algorithmName"/> is <see cref="String.Empty"/> or all
   ///   whitespace characters.
   ///   - or -
   ///   <paramref name="algorithmDescription"/> is <see cref="String.Empty"/>
   ///   or all whitespace characters.
   /// </exception>
   /// <exception cref="ArgumentOutOfRangeException">
   ///   <paramref name="modulus"/> is less than 2.
   ///   - or -
   ///   <paramref name="radix"/> is less than 2.
   /// </exception>
   public Iso7064PureSystemDoubleCharacterAlgorithm(
      String algorithmName,
      String algorithmDescription,
      Int32 modulus,
      Int32 radix,
      IAlphabet alphabet)
   {
      _ = algorithmName ?? throw new ArgumentNullException(nameof(algorithmName), Resources.AlgorithmNameIsEmptyMessage);
      if (String.IsNullOrWhiteSpace(algorithmName))
      {
         throw new ArgumentException(Resources.AlgorithmNameIsEmptyMessage, nameof(algorithmName));
      }

      _ = algorithmDescription ?? throw new ArgumentNullException(nameof(algorithmDescription), Resources.AlgorithmDescriptionIsEmptyMessage);
      if (String.IsNullOrWhiteSpace(algorithmDescription))
      {
         throw new ArgumentException(Resources.AlgorithmDescriptionIsEmptyMessage, nameof(algorithmDescription));
      }

      if (modulus < 2)
      {
         throw new ArgumentOutOfRangeException(nameof(modulus), modulus, Resources.Iso7064ModulusOutOfRange);
      }

      if (radix < 2)
      {
         throw new ArgumentOutOfRangeException(nameof(radix), radix, Resources.Iso7064RadixOutOfRange);
      }

      _ = alphabet ?? throw new ArgumentNullException(nameof(alphabet), Resources.Iso7064AlphabetIsNull);

      AlgorithmName = algorithmName;
      AlgorithmDescription = algorithmDescription;
      _modulus = modulus;
      _radix = radix;
      _alphabet = alphabet;

      _reduceThreshold = Int32.MaxValue / _radix;
   }

   /// <inheritdoc/>
   public String AlgorithmDescription { get; }

   /// <inheritdoc/>
   public String AlgorithmName { get; }

   /// <inheritdoc/>
   public Boolean TryCalculateCheckDigits(
      String value,
      out Char first,
      out Char second)
   {
      first = Chars.NUL;
      second = Chars.NUL;
      if (String.IsNullOrEmpty(value))
      {
         return false;
      }

      var sum = 0;
      var processLength = value.Length;
      for (var index = 0; index < processLength; index++)
      {
         var num = _alphabet.CharacterToInteger(value[index]);
         if (num == -1)
         {
            return false;
         }

         sum = (sum + num) * _radix;
         if (sum >= _reduceThreshold)
         {
            sum %= _modulus;
         }
      }

      // Per ISO/IEC 7064, two character algorithms perform one final pass with
      // effective character value of zero.
      sum = (sum * _radix) % _modulus;

      var checkSum = _modulus - sum + 1;
      var quotient = checkSum / _radix;
      var remainder = checkSum % _radix;

      first = _alphabet.IntegerToCheckCharacter(quotient);
      second = _alphabet.IntegerToCheckCharacter(remainder);

      return true;
   }

   /// <inheritdoc/>
   public Boolean Validate(String value)
   {
      if (String.IsNullOrEmpty(value) || value.Length < ValidateMinLength)
      {
         return false;
      }

      // Sum non-check digit characters and first check character.
      var sum = 0;
      var processLength = value.Length - 1;
      for (var index = 0; index < processLength; index++)
      {
         var num = _alphabet.CharacterToInteger(value[index]);
         if (num == -1)
         {
            return false;
         }

         sum = (sum + num) * _radix;
         if (sum >= _reduceThreshold)
         {
            sum %= _modulus;
         }
      }

      // Add value for second check character.
      var second = _alphabet.CharacterToInteger(value[^1]);
      if (second == -1)
      {
         return false;
      }

      sum += second;

      return sum % _modulus == 1;
   }

   /// <inheritdoc/>
   public Boolean Validate(String value, ICheckDigitMask mask)
   {
      if (mask is null)
      {
         throw new ArgumentNullException(nameof(mask), Resources.NullMaskMessage);
      }

      if (String.IsNullOrEmpty(value))
      {
         return false;
      }

      // Sum non-check digit characters.
      var sum = 0;
      Int32 num;
      var processedDigits = 0;
      var processLength = value.Length - 2;
      for (var index = 0; index < processLength; index++)
      {
         if (mask.ExcludeCharacter(index))
         {
            continue;
         }

         num = _alphabet.CharacterToInteger(value[index]);
         if (num == -1)
         {
            return false;
         }

         sum = (sum + num) * _radix;
         if (sum >= _reduceThreshold)
         {
            sum %= _modulus;
         }

         processedDigits++;
      }

      if (processedDigits == 0)
      {
         return false;
      }

      // Process both check characters outside of loop to prevent masking.
      num = _alphabet.CharacterToInteger(value[^2]);
      if (num == -1)
      {
         return false;
      }

      sum = (sum + num) * _radix;
      if (sum >= _reduceThreshold)
      {
         sum %= _modulus;
      }

      num = _alphabet.CharacterToInteger(value[^1]);
      if (num == -1)
      {
         return false;
      }

      sum += num;

      return sum % _modulus == 1;
   }
}
