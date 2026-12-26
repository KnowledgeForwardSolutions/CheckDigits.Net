namespace CheckDigits.Net.Utility;

/// <summary>
///   A 1-dimensional table of static values.
/// </summary>
public interface IOneDimensionalLookupTable
{
   /// <summary>
   ///   Gets the table entry at the specified index.
   /// </summary>
   /// <param name="index">
   ///   The zero-based index of the desired table entry.
   /// </param>
   Int32 this[Int32 index] { get; }
}
