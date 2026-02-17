using FluentAssertions;
using Purrse.Core.Helpers;

namespace Purrse.Tests.Helpers;

public class StringSimilarityTests
{
    [Theory]
    [InlineData("WALMART", "WALMART", 1.0)]
    [InlineData("WAL-MART STORE #1234", "WALMART", 0.7)]
    [InlineData("AMAZON.COM", "AMAZON MARKETPLACE", 0.6)]
    public void Calculate_KnownPairs_ReturnsExpectedRange(string s1, string s2, double minExpected)
    {
        var result = StringSimilarityHelper.Calculate(s1, s2);
        result.Should().BeGreaterOrEqualTo(minExpected);
    }

    [Fact]
    public void Calculate_ExactMatch_ReturnsOne()
    {
        StringSimilarityHelper.Calculate("Test Payee", "Test Payee").Should().Be(1.0);
    }

    [Fact]
    public void Calculate_CaseInsensitive()
    {
        var result = StringSimilarityHelper.Calculate("walmart", "WALMART");
        result.Should().Be(1.0);
    }

    [Fact]
    public void Calculate_EmptyString_ReturnsZero()
    {
        StringSimilarityHelper.Calculate("", "test").Should().Be(0);
        StringSimilarityHelper.Calculate("test", "").Should().Be(0);
    }

    [Fact]
    public void Calculate_NullString_ReturnsZero()
    {
        StringSimilarityHelper.Calculate(null!, "test").Should().Be(0);
    }

    [Fact]
    public void Calculate_CompletelyDifferent_ReturnsLowScore()
    {
        var result = StringSimilarityHelper.Calculate("ABCDEF", "ZYXWVU");
        result.Should().BeLessThan(0.5);
    }
}
