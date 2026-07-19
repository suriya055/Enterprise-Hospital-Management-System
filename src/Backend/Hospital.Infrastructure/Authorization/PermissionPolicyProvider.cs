using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace Hospital.Infrastructure.Authorization;

/// <summary>
/// Custom IAuthorizationPolicyProvider that dynamically creates permission policies on demand.
/// </summary>
public sealed class PermissionPolicyProvider : DefaultAuthorizationPolicyProvider
{
    public PermissionPolicyProvider(IOptions<AuthorizationOptions> options)
        : base(options)
    {
    }

    public override async Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        AuthorizationPolicy? policy = await base.GetPolicyAsync(policyName);
        if (policy is not null)
        {
            return policy;
        }

        // Dynamically create policy for permission codes
        var builder = new AuthorizationPolicyBuilder();
        builder.AddRequirements(new PermissionRequirement(policyName));
        return builder.Build();
    }
}
