// Ignore Spelling: Nager

namespace CheckDigits.Net.Tests.Benchmarks.Comparisons;

[MemoryDiagnoser]
public class Isbn10Comparisons
{
   private static readonly ICheckDigitAlgorithm _baseline = Algorithms.Modulus11Extended;

   [Params("1568656521", "0714105449", "050027293X")]
   public String Value { get; set; } = null!;

   [Benchmark(Baseline = true)]
   public Boolean CheckDigitsDotNet() => _baseline.Validate(Value);

   [Benchmark]
   public Boolean NagerArticleNumber() => Nager.ArticleNumber.ArticleNumberHelper.IsValidIsbn10(Value);
}
