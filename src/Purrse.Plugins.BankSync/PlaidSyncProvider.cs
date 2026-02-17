using System.Text.RegularExpressions;
using Going.Plaid;
using Going.Plaid.Entity;
using Going.Plaid.Item;
using Going.Plaid.Liabilities;
using Going.Plaid.Link;
using Purrse.Plugins.Abstractions;
using Purrse.Plugins.Abstractions.Models;
using Purrse.Plugins.BankSync.Models;

namespace Purrse.Plugins.BankSync;

public class PlaidSyncProvider : IAccountSyncProvider
{
    public string Id => "plaid-sync";
    public string Name => "Plaid Bank Sync";
    public string Version => "1.0.0";
    public string Description => "Sync transactions from banks via Plaid";

    public Task InitializeAsync(IPluginContext context) => Task.CompletedTask;
    public Task ShutdownAsync() => Task.CompletedTask;

    private static PlaidClient CreateClient(string environment)
    {
        var env = environment.ToLowerInvariant() switch
        {
            "production" => Going.Plaid.Environment.Production,
            "development" => Going.Plaid.Environment.Development,
            _ => Going.Plaid.Environment.Sandbox
        };
        return new PlaidClient(env);
    }

    public async Task<PlaidLinkTokenResult> CreateLinkTokenAsync(string userId, PlaidConfig credentials)
    {
        if (string.IsNullOrEmpty(credentials.ClientId) || string.IsNullOrEmpty(credentials.Secret))
            throw new InvalidOperationException(
                "Plaid credentials are not configured. Go to Settings to enter your Plaid API keys.");

        var client = CreateClient(credentials.Environment);

        var response = await client.LinkTokenCreateAsync(new LinkTokenCreateRequest
        {
            ClientId = credentials.ClientId,
            Secret = credentials.Secret,
            User = new LinkTokenCreateRequestUser { ClientUserId = userId },
            ClientName = "Purrse",
            Products = new[] { Products.Transactions, Products.Liabilities },
            CountryCodes = new[] { CountryCode.Us },
            Language = Language.English
        });

        return new PlaidLinkTokenResult
        {
            LinkToken = response.LinkToken,
            Expiration = response.Expiration.ToString("o")
        };
    }

    public async Task<PlaidExchangeResult> ExchangePublicTokenAsync(string publicToken, PlaidConfig credentials)
    {
        var client = CreateClient(credentials.Environment);

        var response = await client.ItemPublicTokenExchangeAsync(new ItemPublicTokenExchangeRequest
        {
            ClientId = credentials.ClientId,
            Secret = credentials.Secret,
            PublicToken = publicToken
        });

        string? institutionName = null;
        string? institutionId = null;

        try
        {
            var itemResponse = await client.ItemGetAsync(new ItemGetRequest
            {
                ClientId = credentials.ClientId,
                Secret = credentials.Secret,
                AccessToken = response.AccessToken
            });

            institutionId = itemResponse.Item.InstitutionId;

            if (institutionId != null)
            {
                var instResponse = await client.InstitutionsGetByIdAsync(
                    new Going.Plaid.Institutions.InstitutionsGetByIdRequest
                    {
                        ClientId = credentials.ClientId,
                        Secret = credentials.Secret,
                        InstitutionId = institutionId,
                        CountryCodes = new[] { CountryCode.Us }
                    });
                institutionName = instResponse.Institution.Name;
            }
        }
        catch
        {
            // Non-critical; we can proceed without institution name
        }

        return new PlaidExchangeResult
        {
            AccessToken = response.AccessToken,
            ItemId = response.ItemId,
            InstitutionId = institutionId,
            InstitutionName = institutionName
        };
    }

    public async Task<List<SyncAccount>> GetAccountsAsync(Dictionary<string, string> configuration)
    {
        var credentials = ExtractCredentials(configuration);
        var client = CreateClient(credentials.Environment);
        var accessToken = configuration.GetValueOrDefault("AccessToken") ?? string.Empty;

        var response = await client.AccountsGetAsync(new Going.Plaid.Accounts.AccountsGetRequest
        {
            ClientId = credentials.ClientId,
            Secret = credentials.Secret,
            AccessToken = accessToken
        });

        return response.Accounts.Select(a => new SyncAccount
        {
            ExternalId = a.AccountId,
            Name = a.Name ?? a.OfficialName ?? "Unknown",
            AccountType = MapAccountType(a.Type, a.Subtype),
            Balance = (decimal?)(a.Balances?.Current ?? a.Balances?.Available),
            Currency = a.Balances?.IsoCurrencyCode ?? "USD"
        }).ToList();
    }

    public async Task<ParseResult> SyncTransactionsAsync(string accountId, DateTime startDate, DateTime endDate, Dictionary<string, string> configuration)
    {
        var credentials = ExtractCredentials(configuration);
        var client = CreateClient(credentials.Environment);
        var accessToken = configuration.GetValueOrDefault("AccessToken") ?? string.Empty;
        var allTransactions = new List<Going.Plaid.Entity.Transaction>();
        var offset = 0;
        const int batchSize = 500;

        while (true)
        {
            var response = await client.TransactionsGetAsync(new Going.Plaid.Transactions.TransactionsGetRequest
            {
                ClientId = credentials.ClientId,
                Secret = credentials.Secret,
                AccessToken = accessToken,
                StartDate = DateOnly.FromDateTime(startDate),
                EndDate = DateOnly.FromDateTime(endDate),
                Options = new TransactionsGetRequestOptions
                {
                    AccountIds = new[] { accountId },
                    Count = batchSize,
                    Offset = offset
                }
            });

            allTransactions.AddRange(response.Transactions);
            offset += response.Transactions.Count;

            if (offset >= response.TotalTransactions)
                break;
        }

        var result = new ParseResult
        {
            Success = true,
            Transactions = allTransactions.Select(t => new ParsedTransaction
            {
                Date = DateTime.SpecifyKind(t.Date?.ToDateTime(TimeOnly.MinValue) ?? DateTime.UtcNow, DateTimeKind.Utc),
                Amount = (decimal)(t.Amount ?? 0) * -1, // Plaid uses positive for debits
                PayeeName = t.MerchantName ?? t.Name,
                Memo = t.Name,
                FitId = t.TransactionId,
                TransactionType = (t.Amount ?? 0) < 0 ? "credit" : "debit"
            }).ToList()
        };

        return result;
    }

    private static PlaidConfig ExtractCredentials(Dictionary<string, string> configuration)
    {
        return new PlaidConfig
        {
            ClientId = configuration.GetValueOrDefault("PlaidClientId") ?? string.Empty,
            Secret = configuration.GetValueOrDefault("PlaidSecret") ?? string.Empty,
            Environment = configuration.GetValueOrDefault("PlaidEnvironment") ?? "sandbox"
        };
    }

    public async Task<List<SyncLoanData>> GetLiabilitiesAsync(Dictionary<string, string> configuration)
    {
        var credentials = ExtractCredentials(configuration);
        var client = CreateClient(credentials.Environment);
        var accessToken = configuration.GetValueOrDefault("AccessToken") ?? string.Empty;

        var response = await client.LiabilitiesGetAsync(new LiabilitiesGetRequest
        {
            ClientId = credentials.ClientId,
            Secret = credentials.Secret,
            AccessToken = accessToken
        });

        var results = new List<SyncLoanData>();

        if (response.Liabilities?.Mortgage != null)
        {
            foreach (var m in response.Liabilities.Mortgage)
            {
                results.Add(new SyncLoanData
                {
                    ExternalAccountId = m.AccountId,
                    InterestRate = (decimal?)(m.InterestRate?.Percentage),
                    OriginalBalance = (decimal?)(m.OriginationPrincipalAmount),
                    OriginationDate = m.OriginationDate?.ToDateTime(TimeOnly.MinValue),
                    MaturityDate = m.MaturityDate?.ToDateTime(TimeOnly.MinValue),
                    TermMonths = ParseLoanTermToMonths(m.LoanTerm),
                    MonthlyPayment = (decimal?)(m.NextMonthlyPayment),
                    EscrowBalance = (decimal?)(m.EscrowBalance),
                    LoanType = "Mortgage"
                });
            }
        }

        if (response.Liabilities?.Student != null)
        {
            foreach (var s in response.Liabilities.Student)
            {
                results.Add(new SyncLoanData
                {
                    ExternalAccountId = s.AccountId,
                    InterestRate = (decimal?)(s.InterestRatePercentage),
                    OriginalBalance = (decimal?)(s.OriginationPrincipalAmount),
                    OriginationDate = s.OriginationDate?.ToDateTime(TimeOnly.MinValue),
                    MaturityDate = s.ExpectedPayoffDate?.ToDateTime(TimeOnly.MinValue),
                    MonthlyPayment = (decimal?)(s.MinimumPaymentAmount),
                    LoanType = "StudentLoan"
                });
            }
        }

        return results;
    }

    internal static int? ParseLoanTermToMonths(string? loanTerm)
    {
        if (string.IsNullOrWhiteSpace(loanTerm)) return null;

        var match = Regex.Match(loanTerm, @"(\d+)\s*year", RegexOptions.IgnoreCase);
        if (match.Success && int.TryParse(match.Groups[1].Value, out var years))
            return years * 12;

        match = Regex.Match(loanTerm, @"(\d+)\s*month", RegexOptions.IgnoreCase);
        if (match.Success && int.TryParse(match.Groups[1].Value, out var months))
            return months;

        return null;
    }

    private static string MapAccountType(AccountType? type, AccountSubtype? subtype)
    {
        return type switch
        {
            AccountType.Depository => subtype switch
            {
                AccountSubtype.Checking => "Checking",
                AccountSubtype.Savings => "Savings",
                _ => "Checking"
            },
            AccountType.Credit => "CreditCard",
            AccountType.Loan => subtype switch
            {
                AccountSubtype.Auto => "AutoLoan",
                AccountSubtype.Mortgage => "Mortgage",
                AccountSubtype.Student => "PersonalLoan",
                _ => "PersonalLoan"
            },
            AccountType.Investment => "Brokerage",
            _ => "Checking"
        };
    }
}
