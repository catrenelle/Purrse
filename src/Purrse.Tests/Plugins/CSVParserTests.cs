using FluentAssertions;
using Purrse.Plugins.CSV;

namespace Purrse.Tests.Plugins;

public class CSVParserTests
{
    private readonly CSVParserPlugin _parser = new();

    [Fact]
    public void CanParse_CSVFile_ReturnsTrue()
    {
        _parser.CanParse("transactions.csv", Stream.Null).Should().BeTrue();
    }

    [Fact]
    public void CanParse_OFXFile_ReturnsFalse()
    {
        _parser.CanParse("statement.ofx", Stream.Null).Should().BeFalse();
    }

    [Fact]
    public async Task ParseAsync_StandardCSV_ParsesTransactions()
    {
        var csv = "Date,Description,Amount\n01/15/2024,WALMART,-42.50\n01/20/2024,PAYCHECK,1500.00\n";

        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(csv));
        var result = await _parser.ParseAsync(stream, "test.csv");

        result.Success.Should().BeTrue();
        result.Transactions.Should().HaveCount(2);
        result.Transactions[0].PayeeName.Should().Be("WALMART");
        result.Transactions[0].Amount.Should().Be(-42.50m);
    }

    [Fact]
    public async Task ParseAsync_DebitCreditColumns_ParsesCorrectly()
    {
        var csv = "Date,Description,Debit,Credit\n01/15/2024,WALMART,42.50,\n01/20/2024,PAYCHECK,,1500.00\n";

        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(csv));
        var result = await _parser.ParseAsync(stream, "test.csv");

        result.Success.Should().BeTrue();
        result.Transactions.Should().HaveCount(2);
        result.Transactions[0].Amount.Should().Be(-42.50m);
        result.Transactions[1].Amount.Should().Be(1500.00m);
    }
}
