using Masarak.Application.Interfaces;
using Masarak.Domain.Entities.Recruiters;
using Masarak.Domain.Entities.Recruiters.People;
using Microsoft.EntityFrameworkCore;

namespace Masarak.Infrastructure.Persistence;

public class RecruiterRepository : IRecruiterRepository
{
    private readonly ApplicationDbContext _context;
    public RecruiterRepository(ApplicationDbContext context) => _context = context;

    public Task<bool> TaxIdExistsAsync(string taxId, CancellationToken ct) =>
        _context.Companies.AnyAsync(c => c.TaxId == taxId, ct);

    public void Add(RecruiterRequest request) => _context.RecruiterRequests.Add(request);

    public Task<RecruiterRequest?> GetRequestByUserIdAsync(Guid userId, CancellationToken ct) =>
        _context.RecruiterRequests
            .Include(r => r.Recruiter).ThenInclude(r => r.Company)
            .FirstOrDefaultAsync(r => r.Recruiter.UserId == userId, ct);

    public Task<RecruiterRequest?> GetRequestByIdAsync(Guid requestId, CancellationToken ct) =>
        _context.RecruiterRequests
            .Include(r => r.Recruiter).ThenInclude(r => r.Company)
            .FirstOrDefaultAsync(r => r.Id == requestId, ct);

    public Task<Company?> GetCompanyByUserIdAsync(Guid userId, CancellationToken ct) =>
        _context.Recruiters
            .Where(r => r.UserId == userId)
            .Select(r => r.Company)
            .FirstOrDefaultAsync(ct);

    public Task SaveChangesAsync(CancellationToken ct) => _context.SaveChangesAsync(ct);
}