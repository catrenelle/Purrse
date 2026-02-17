using Microsoft.EntityFrameworkCore;
using Purrse.Core.Models;

namespace Purrse.Data;

public class PurrseDbContext : DbContext
{
    public PurrseDbContext(DbContextOptions<PurrseDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<TransactionSplit> TransactionSplits => Set<TransactionSplit>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Payee> Payees => Set<Payee>();
    public DbSet<PayeeAlias> PayeeAliases => Set<PayeeAlias>();
    public DbSet<LoanDetail> LoanDetails => Set<LoanDetail>();
    public DbSet<AmortizationEntry> AmortizationEntries => Set<AmortizationEntry>();
    public DbSet<Budget> Budgets => Set<Budget>();
    public DbSet<BudgetItem> BudgetItems => Set<BudgetItem>();
    public DbSet<ScheduledTransaction> ScheduledTransactions => Set<ScheduledTransaction>();
    public DbSet<ImportBatch> ImportBatches => Set<ImportBatch>();
    public DbSet<InvestmentHolding> InvestmentHoldings => Set<InvestmentHolding>();
    public DbSet<Security> Securities => Set<Security>();
    public DbSet<SecurityPrice> SecurityPrices => Set<SecurityPrice>();
    public DbSet<Reconciliation> Reconciliations => Set<Reconciliation>();
    public DbSet<PluginRegistration> PluginRegistrations => Set<PluginRegistration>();
    public DbSet<PluginConfiguration> PluginConfigurations => Set<PluginConfiguration>();
    public DbSet<SyncConnection> SyncConnections => Set<SyncConnection>();
    public DbSet<LinkedAccount> LinkedAccounts => Set<LinkedAccount>();
    public DbSet<SyncLog> SyncLogs => Set<SyncLog>();
    public DbSet<BankSyncSettings> BankSyncSettings => Set<BankSyncSettings>();
    public DbSet<AiCategorizationSettings> AiCategorizationSettings => Set<AiCategorizationSettings>();
    public DbSet<ChatConversation> ChatConversations => Set<ChatConversation>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PurrseDbContext).Assembly);
    }
}
