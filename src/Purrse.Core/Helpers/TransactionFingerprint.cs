using System.Security.Cryptography;
using System.Text;

namespace Purrse.Core.Helpers;

public static class TransactionFingerprint
{
    public static string Generate(Guid accountId, DateTime date, decimal amount, string? fitId)
    {
        var input = $"{accountId}|{date:yyyyMMdd}|{amount:F2}|{fitId ?? ""}";
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexStringLower(bytes);
    }
}
