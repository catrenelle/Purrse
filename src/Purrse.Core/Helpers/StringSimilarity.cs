using F23.StringSimilarity;

namespace Purrse.Core.Helpers;

public static class StringSimilarityHelper
{
    private static readonly JaroWinkler _jaroWinkler = new();

    public static double Calculate(string s1, string s2)
    {
        if (string.IsNullOrEmpty(s1) || string.IsNullOrEmpty(s2))
            return 0;
        return _jaroWinkler.Similarity(s1.ToUpperInvariant(), s2.ToUpperInvariant());
    }
}
