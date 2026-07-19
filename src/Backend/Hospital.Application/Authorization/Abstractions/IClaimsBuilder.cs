using System.Security.Claims;
using Hospital.Domain.Authentication;

namespace Hospital.Application.Authorization.Abstractions;

/// <summary>
/// Service that enriches authentication JWT tokens with RBAC claims and version snapshots.
/// </summary>
public interface IClaimsBuilder
{
    Task<List<Claim>> BuildAuthorizationClaimsAsync(UserAccount userAccount, CancellationToken cancellationToken = default);
}
