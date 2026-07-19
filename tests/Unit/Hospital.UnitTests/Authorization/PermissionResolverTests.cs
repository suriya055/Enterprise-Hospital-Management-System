using Hospital.Application.Authorization.Abstractions;
using Hospital.Application.Authorization.Services;
using Hospital.Domain.Authorization;
using NSubstitute;
using Xunit;

namespace Hospital.UnitTests.Authorization;

public sealed class PermissionResolverTests
{
    private readonly IRoleRepository roleRepository = Substitute.For<IRoleRepository>();
    private readonly IPermissionRepository permissionRepository = Substitute.For<IPermissionRepository>();
    private readonly PermissionResolver resolver;

    public PermissionResolverTests()
    {
        resolver = new PermissionResolver(roleRepository, permissionRepository);
    }

    [Fact]
    public async Task ResolveEffectivePermissions_ReturnsEmpty_WhenUserHasNoRoles()
    {
        Guid userId = Guid.NewGuid();
        roleRepository.GetRolesByUserIdAsync(userId, Arg.Any<CancellationToken>())
            .Returns([]);

        IReadOnlySet<string> result = await resolver.ResolveEffectivePermissionsAsync(userId);

        Assert.Empty(result);
    }

    [Fact]
    public async Task ResolveEffectivePermissions_ReturnsPermissions_ForDirectActiveRole()
    {
        Guid userId = Guid.NewGuid();
        var doctorRole = new Role("DOCTOR", "Doctor", "Doctor role");
        var perm = new Permission(new PermissionCode("PATIENT_READ"), "Read Patient", "Desc", Guid.NewGuid(), Guid.NewGuid(), "READ");

        roleRepository.GetRolesByUserIdAsync(userId, Arg.Any<CancellationToken>())
            .Returns([doctorRole]);
        roleRepository.GetRoleHierarchiesAsync(Arg.Any<CancellationToken>())
            .Returns([]);
        permissionRepository.GetPermissionsByRoleIdsAsync(Arg.Any<IEnumerable<Guid>>(), Arg.Any<CancellationToken>())
            .Returns([perm]);

        IReadOnlySet<string> result = await resolver.ResolveEffectivePermissionsAsync(userId);

        Assert.Single(result);
        Assert.Contains("PATIENT_READ", result);
    }

    [Fact]
    public async Task WouldCreateHierarchyCycle_DetectsDirectCycle()
    {
        Guid roleA = Guid.NewGuid();
        Guid roleB = Guid.NewGuid();

        var hierarchy = new List<RoleHierarchy>
        {
            new(roleA, roleB, DateTimeOffset.UtcNow),
        };

        roleRepository.GetRoleHierarchiesAsync(Arg.Any<CancellationToken>())
            .Returns(hierarchy);

        // Attempting to add roleB -> roleA when roleA -> roleB exists should cycle
        bool isCycle = await resolver.WouldCreateHierarchyCycleAsync(roleB, roleA);

        Assert.True(isCycle);
    }
}
