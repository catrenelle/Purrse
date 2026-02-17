using Microsoft.EntityFrameworkCore;
using Purrse.Core.DTOs;
using Purrse.Core.Enums;
using Purrse.Core.Helpers;
using Purrse.Core.Interfaces.Services;
using Purrse.Core.Models;
using Purrse.Data;

namespace Purrse.Api.Services;

public class TransactionService : ITransactionService
{
    private readonly PurrseDbContext _db;
    private readonly IAccountService _accountService;

    public TransactionService(PurrseDbContext db, IAccountService accountService)
    {
        _db = db;
        _accountService = accountService;
    }

    public async Task<PagedResult<TransactionResponse>> GetByAccountAsync(Guid userId, Guid accountId, int page, int pageSize)
    {
        var query = _db.Transactions
            .Include(t => t.Payee).Include(t => t.Category).Include(t => t.Splits).ThenInclude(s => s.Category)
            .Where(t => t.AccountId == accountId && t.Account.UserId == userId)
            .OrderByDescending(t => t.Date).ThenByDescending(t => t.CreatedAt);

        return await PaginateAsync(query, page, pageSize);
    }

    public async Task<TransactionResponse?> GetByIdAsync(Guid userId, Guid transactionId)
    {
        var t = await _db.Transactions
            .Include(t => t.Account).Include(t => t.Payee).Include(t => t.Category)
            .Include(t => t.Splits).ThenInclude(s => s.Category)
            .FirstOrDefaultAsync(t => t.Id == transactionId && t.Account.UserId == userId);
        return t == null ? null : MapToResponse(t);
    }

    public async Task<TransactionResponse> CreateAsync(Guid userId, CreateTransactionRequest request)
    {
        var account = await _db.Accounts.FirstOrDefaultAsync(a => a.Id == request.AccountId && a.UserId == userId)
            ?? throw new KeyNotFoundException("Account not found");

        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            AccountId = request.AccountId,
            Date = DateTime.SpecifyKind(request.Date, DateTimeKind.Utc),
            Amount = request.Amount,
            PayeeName = request.PayeeName,
            PayeeId = request.PayeeId,
            CategoryId = request.CategoryId,
            Memo = request.Memo,
            ReferenceNumber = request.ReferenceNumber,
            CheckNumber = request.CheckNumber,
            Type = request.Type,
            Fingerprint = TransactionFingerprint.Generate(request.AccountId, request.Date, request.Amount, null)
        };

        if (request.Splits?.Any() == true)
        {
            foreach (var split in request.Splits)
            {
                transaction.Splits.Add(new TransactionSplit
                {
                    Id = Guid.NewGuid(),
                    CategoryId = split.CategoryId,
                    Amount = split.Amount,
                    Memo = split.Memo
                });
            }
        }

        _db.Transactions.Add(transaction);
        account.Balance += request.Amount;
        account.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return MapToResponse(transaction);
    }

    public async Task<TransactionResponse> UpdateAsync(Guid userId, Guid transactionId, UpdateTransactionRequest request)
    {
        var transaction = await _db.Transactions
            .Include(t => t.Account).Include(t => t.Splits)
            .FirstOrDefaultAsync(t => t.Id == transactionId && t.Account.UserId == userId)
            ?? throw new KeyNotFoundException("Transaction not found");

        var oldAmount = transaction.Amount;
        transaction.Date = DateTime.SpecifyKind(request.Date, DateTimeKind.Utc);
        transaction.Amount = request.Amount;
        transaction.PayeeName = request.PayeeName;
        transaction.PayeeId = request.PayeeId;
        transaction.CategoryId = request.CategoryId;
        transaction.Memo = request.Memo;
        transaction.ReferenceNumber = request.ReferenceNumber;
        transaction.CheckNumber = request.CheckNumber;
        transaction.Type = request.Type;
        transaction.Status = request.Status;
        transaction.UpdatedAt = DateTime.UtcNow;

        // Update splits
        _db.TransactionSplits.RemoveRange(transaction.Splits);
        if (request.Splits?.Any() == true)
        {
            foreach (var split in request.Splits)
            {
                transaction.Splits.Add(new TransactionSplit
                {
                    Id = Guid.NewGuid(),
                    TransactionId = transactionId,
                    CategoryId = split.CategoryId,
                    Amount = split.Amount,
                    Memo = split.Memo
                });
            }
        }

        transaction.Account.Balance += (request.Amount - oldAmount);
        transaction.Account.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return MapToResponse(transaction);
    }

    public async Task DeleteAsync(Guid userId, Guid transactionId)
    {
        var transaction = await _db.Transactions.Include(t => t.Account)
            .FirstOrDefaultAsync(t => t.Id == transactionId && t.Account.UserId == userId)
            ?? throw new KeyNotFoundException("Transaction not found");

        transaction.Account.Balance -= transaction.Amount;
        _db.Transactions.Remove(transaction);
        await _db.SaveChangesAsync();
    }

    public async Task<PagedResult<TransactionResponse>> SearchAsync(Guid userId, TransactionSearchRequest request)
    {
        var query = _db.Transactions
            .Include(t => t.Account).Include(t => t.Payee).Include(t => t.Category)
            .Include(t => t.Splits).ThenInclude(s => s.Category)
            .Where(t => t.Account.UserId == userId);

        if (request.AccountId.HasValue)
            query = query.Where(t => t.AccountId == request.AccountId.Value);
        if (request.StartDate.HasValue)
            query = query.Where(t => t.Date >= request.StartDate.Value);
        if (request.EndDate.HasValue)
            query = query.Where(t => t.Date <= request.EndDate.Value);
        if (request.MinAmount.HasValue)
            query = query.Where(t => t.Amount >= request.MinAmount.Value);
        if (request.MaxAmount.HasValue)
            query = query.Where(t => t.Amount <= request.MaxAmount.Value);
        if (request.CategoryId.HasValue)
            query = query.Where(t => t.CategoryId == request.CategoryId.Value);
        if (request.Status.HasValue)
            query = query.Where(t => t.Status == request.Status.Value);
        if (!string.IsNullOrEmpty(request.PayeeName))
            query = query.Where(t => t.PayeeName != null && EF.Functions.ILike(t.PayeeName, $"%{request.PayeeName}%"));
        if (!string.IsNullOrEmpty(request.SearchText))
            query = query.Where(t =>
                (t.PayeeName != null && EF.Functions.ILike(t.PayeeName, $"%{request.SearchText}%")) ||
                (t.Memo != null && EF.Functions.ILike(t.Memo, $"%{request.SearchText}%")) ||
                (t.ReferenceNumber != null && EF.Functions.ILike(t.ReferenceNumber, $"%{request.SearchText}%")));

        query = query.OrderByDescending(t => t.Date).ThenByDescending(t => t.CreatedAt);

        return await PaginateAsync(query, request.Page, request.PageSize);
    }

    public async Task<(TransactionResponse From, TransactionResponse To)> CreateTransferAsync(Guid userId, CreateTransferRequest request)
    {
        var fromAccount = await _db.Accounts.FirstOrDefaultAsync(a => a.Id == request.FromAccountId && a.UserId == userId)
            ?? throw new KeyNotFoundException("Source account not found");
        var toAccount = await _db.Accounts.FirstOrDefaultAsync(a => a.Id == request.ToAccountId && a.UserId == userId)
            ?? throw new KeyNotFoundException("Destination account not found");

        var fromTxn = new Transaction
        {
            Id = Guid.NewGuid(),
            AccountId = request.FromAccountId,
            Date = DateTime.SpecifyKind(request.Date, DateTimeKind.Utc),
            Amount = -Math.Abs(request.Amount),
            PayeeName = $"Transfer to {toAccount.Name}",
            Memo = request.Memo,
            Type = TransactionType.Transfer,
            Fingerprint = TransactionFingerprint.Generate(request.FromAccountId, request.Date, -Math.Abs(request.Amount), null)
        };

        var toTxn = new Transaction
        {
            Id = Guid.NewGuid(),
            AccountId = request.ToAccountId,
            Date = DateTime.SpecifyKind(request.Date, DateTimeKind.Utc),
            Amount = Math.Abs(request.Amount),
            PayeeName = $"Transfer from {fromAccount.Name}",
            Memo = request.Memo,
            Type = TransactionType.Transfer,
            Fingerprint = TransactionFingerprint.Generate(request.ToAccountId, request.Date, Math.Abs(request.Amount), null)
        };

        fromTxn.TransferTransactionId = toTxn.Id;
        toTxn.TransferTransactionId = fromTxn.Id;

        fromAccount.Balance += fromTxn.Amount;
        toAccount.Balance += toTxn.Amount;

        _db.Transactions.AddRange(fromTxn, toTxn);
        await _db.SaveChangesAsync();

        return (MapToResponse(fromTxn), MapToResponse(toTxn));
    }

    public async Task VoidAsync(Guid userId, Guid transactionId)
    {
        var transaction = await _db.Transactions.Include(t => t.Account)
            .FirstOrDefaultAsync(t => t.Id == transactionId && t.Account.UserId == userId)
            ?? throw new KeyNotFoundException("Transaction not found");

        if (!transaction.IsVoid)
        {
            transaction.IsVoid = true;
            transaction.Account.Balance -= transaction.Amount;
            transaction.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }
    }

    private async Task<PagedResult<TransactionResponse>> PaginateAsync(IQueryable<Transaction> query, int page, int pageSize)
    {
        pageSize = Math.Clamp(pageSize, 1, 200);
        page = Math.Max(page, 1);
        var totalCount = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        return new PagedResult<TransactionResponse>(
            items.Select(MapToResponse).ToList(), totalCount, page, pageSize, totalPages);
    }

    private static TransactionResponse MapToResponse(Transaction t) => new(
        t.Id, t.AccountId, t.Account?.Name, t.Date, t.Amount,
        t.PayeeId, t.PayeeName, t.CategoryId, t.Category?.Name,
        t.Memo, t.ReferenceNumber, t.CheckNumber, t.Type, t.Status, t.IsVoid,
        t.TransferTransactionId, t.ImportBatchId,
        t.Splits?.Select(s => new SplitResponse(s.Id, s.CategoryId, s.Category?.Name, s.Amount, s.Memo)).ToList(),
        t.CreatedAt
    );
}
