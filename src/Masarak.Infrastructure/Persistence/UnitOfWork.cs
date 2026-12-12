using Masarak.Application.Interfaces;

namespace Masarak.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    public UnitOfWork(ApplicationDbContext context) => _context = context;

    public async Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> action, CancellationToken ct)
    {
        await using var tx = await _context.Database.BeginTransactionAsync(ct);
        var result = await action();
        await tx.CommitAsync(ct);   // لو حصل Exception قبل كده، الـ Transaction بتتلغي لوحدها
        return result;
    }
}