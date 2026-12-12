using Masarak.Application.Interfaces;
using Masarak.Application.Models.Recruiters;
using Masarak.Domain.Entities.Recruiters;
using Masarak.Domain.Entities.Recruiters.People;
using MediatR;

namespace Masarak.Application.Features.Recruiters.Register;

public class RegisterRecruiterHandler
    : IRequestHandler<RegisterRecruiterCommand, RegisterRecruiterResult>
{
    private readonly IIdentityService _identity;
    private readonly IRecruiterRepository _recruiters;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterRecruiterHandler(
        IIdentityService identity,
        IRecruiterRepository recruiters,
        IUnitOfWork unitOfWork)
    {
        _identity = identity;
        _recruiters = recruiters;
        _unitOfWork = unitOfWork;
    }

    public async Task<RegisterRecruiterResult> Handle(
        RegisterRecruiterCommand request, CancellationToken ct)
    {
        var taxId = request.TaxId.Trim();

        // 1) منع تكرار الشركة
        if (await _recruiters.TaxIdExistsAsync(taxId, ct))
            return Fail("A company with this Tax ID is already registered.");

        // 2) كله في Transaction واحدة
        var registration = await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            var userResult = await _identity.RegisterUserAsync(
                request.FullName, request.Email, request.Password, "RECRUITER", ct);

            if (!userResult.Succeeded)
                return new RegisterRecruiterResult { Succeeded = false, Errors = userResult.Errors };

            var now = DateTimeOffset.UtcNow;

            var company = new Company
            {
                Id = Guid.NewGuid(),
                Name = request.CompanyName.Trim(),
                TaxId = taxId,
                Industry = request.Industry,
                Address = request.Address,
                Website = request.Website,
                Description = request.Description,
                CreatedAt = now,
                UpdatedAt = now
            };

            var recruiter = new Recruiter
            {
                Id = Guid.NewGuid(),
                UserId = Guid.Parse(userResult.UserId!),
                Company = company,
                JobTitle = request.JobTitle.Trim()
            };

            var recruiterRequest = new RecruiterRequest
            {
                Id = Guid.NewGuid(),
                Recruiter = recruiter,
                Status = RequestStatus.Pending,
                CreatedAt = now
            };

            _recruiters.Add(recruiterRequest);
            await _recruiters.SaveChangesAsync(ct);

            return new RegisterRecruiterResult
            {
                Succeeded = true,
                UserId = userResult.UserId,
                RequestId = recruiterRequest.Id
            };
        }, ct);

        // Sent only after the commit, so nobody gets a code for a rolled-back account.
        if (registration.Succeeded)
            await _identity.ResendOtpAsync(request.Email, ct);

        return registration;
    }

    private static RegisterRecruiterResult Fail(string error) =>
        new() { Succeeded = false, Errors = new() { error } };
}