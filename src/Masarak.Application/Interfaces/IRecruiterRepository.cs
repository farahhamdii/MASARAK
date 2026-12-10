using Masarak.Domain.Entities.Recruiters;
using Masarak.Domain.Entities.Recruiters.People;

namespace Masarak.Application.Interfaces;

public interface IRecruiterRepository
{
    Task<bool> TaxIdExistsAsync(string taxId, CancellationToken ct);
    void Add(RecruiterRequest request);   // بيضيف الـ Request ومعاه Recruiter و Company
    Task<RecruiterRequest?> GetRequestByUserIdAsync(Guid userId, CancellationToken ct);
    Task<RecruiterRequest?> GetRequestByIdAsync(Guid requestId, CancellationToken ct);
    Task<Company?> GetCompanyByUserIdAsync(Guid userId, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}