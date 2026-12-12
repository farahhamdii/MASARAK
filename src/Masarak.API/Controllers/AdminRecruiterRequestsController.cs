using Masarak.Application.Features.Recruiters.Review;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Masarak.API.Controllers;

[ApiController]
[Route("api/admin/recruiter-requests")]
[Authorize(Roles = "ADMIN")]
public class AdminRecruiterRequestsController : ControllerBase
{
    private readonly ISender _sender;
    public AdminRecruiterRequestsController(ISender sender) => _sender = sender;

    public record ReviewBody(bool Approve, string? RejectionReason);

    [HttpPut("{id:guid}/review")]
    public async Task<IActionResult> Review(Guid id, ReviewBody body, CancellationToken ct)
    {
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var adminId))
            return Unauthorized();

        var result = await _sender.Send(
            new ReviewRecruiterRequestCommand(id, adminId, body.Approve, body.RejectionReason), ct);

        return result.Succeeded ? Ok(new { Message = "Request reviewed." }) : BadRequest(result.Errors);
    }
}