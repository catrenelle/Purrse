using FluentAssertions;
using Purrse.Plugins.QIF;

namespace Purrse.Tests.Plugins;

public class QIFParserTests
{
    private readonly QIFParserPlugin _parser = new();

    [Fact]
    public void CanParse_QIFFile_ReturnsTrue()
    {
        _parser.CanParse("data.qif", Stream.Null).Should().BeTrue();
    }

    [Fact]
    public async Task ParseAsync_ValidQIF_ParsesTransactions()
    {
        var qif = "!Type:Bank\nD01/15/2024\nT-42.50\nPWALMART\nMGroceries\n^\nD01/20/2024\nT1500.00\nPDIRECT DEPOSIT\n^\n";

        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(qif));
        var result = await _parser.ParseAsync(stream, "test.qif");

        result.Success.Should().BeTrue();
        result.Transactions.Should().HaveCount(2);
        result.Transactions[0].Amount.Should().Be(-42.50m);
        result.Transactions[0].PayeeName.Should().Be("WALMART");
        result.Transactions[1].Amount.Should().Be(1500.00m);
    }
}
