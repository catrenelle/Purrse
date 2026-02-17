using FluentAssertions;
using Purrse.Plugins.OFX;

namespace Purrse.Tests.Plugins;

public class OFXParserTests
{
    private readonly OFXParserPlugin _parser = new();

    [Fact]
    public void CanParse_OFXFile_ReturnsTrue()
    {
        _parser.CanParse("statement.ofx", Stream.Null).Should().BeTrue();
    }

    [Fact]
    public void CanParse_QFXFile_ReturnsTrue()
    {
        _parser.CanParse("download.qfx", Stream.Null).Should().BeTrue();
    }

    [Fact]
    public void CanParse_CSVFile_ReturnsFalse()
    {
        _parser.CanParse("data.csv", Stream.Null).Should().BeFalse();
    }

    [Fact]
    public async Task ParseAsync_ValidXmlOFX_ParsesTransactions()
    {
        var ofxContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<OFX>
  <BANKMSGSRSV1>
    <STMTTRNRS>
      <STMTRS>
        <BANKACCTFROM>
          <ACCTID>123456789</ACCTID>
        </BANKACCTFROM>
        <BANKTRANLIST>
          <DTSTART>20240101</DTSTART>
          <DTEND>20240131</DTEND>
          <STMTTRN>
            <TRNTYPE>DEBIT</TRNTYPE>
            <DTPOSTED>20240115</DTPOSTED>
            <TRNAMT>-42.50</TRNAMT>
            <FITID>20240115001</FITID>
            <NAME>WALMART STORE #1234</NAME>
            <MEMO>Purchase</MEMO>
          </STMTTRN>
          <STMTTRN>
            <TRNTYPE>CREDIT</TRNTYPE>
            <DTPOSTED>20240120</DTPOSTED>
            <TRNAMT>1500.00</TRNAMT>
            <FITID>20240120001</FITID>
            <NAME>DIRECT DEPOSIT</NAME>
          </STMTTRN>
        </BANKTRANLIST>
      </STMTRS>
    </STMTTRNRS>
  </BANKMSGSRSV1>
</OFX>";

        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(ofxContent));
        var result = await _parser.ParseAsync(stream, "test.ofx");

        result.Success.Should().BeTrue();
        result.Transactions.Should().HaveCount(2);
        result.AccountIdentifier.Should().Be("123456789");

        var debit = result.Transactions[0];
        debit.Amount.Should().Be(-42.50m);
        debit.PayeeName.Should().Be("WALMART STORE #1234");
        debit.FitId.Should().Be("20240115001");
        debit.Date.Should().Be(new DateTime(2024, 1, 15));

        var credit = result.Transactions[1];
        credit.Amount.Should().Be(1500.00m);
    }

    [Fact]
    public async Task ParseAsync_EmptyStream_ReturnsFailure()
    {
        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(""));
        var result = await _parser.ParseAsync(stream, "empty.ofx");

        result.Success.Should().BeFalse();
    }
}
