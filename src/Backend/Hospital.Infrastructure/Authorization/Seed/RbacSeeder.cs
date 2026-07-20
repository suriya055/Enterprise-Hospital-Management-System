using Hospital.Application.Authorization;
using Hospital.Domain.Authentication;
using Hospital.Domain.Authorization;
using Hospital.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Hospital.Infrastructure.Authorization.Seed;

public static class RbacSeeder
{
    public static async Task SeedAsync(HospitalDbContext dbContext, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dbContext);

        DateTimeOffset now = DateTimeOffset.UtcNow;

        // 1. Seed Categories
        List<PermissionCategory> categories = SeedCategoryProvider.GetCategories();
        foreach (PermissionCategory cat in categories)
        {
            if (!await dbContext.PermissionCategories.AnyAsync(c => c.Code == cat.Code, cancellationToken))
            {
                dbContext.PermissionCategories.Add(cat);
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        // 2. Seed Roles
        List<Role> roles = SeedRoleProvider.GetRoles();
        foreach (Role role in roles)
        {
            if (!await dbContext.Roles.AnyAsync(r => r.Code == role.Code, cancellationToken))
            {
                dbContext.Roles.Add(role);
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        // 3. Seed Core Permissions
        PermissionCategory? authCat = await dbContext.PermissionCategories.FirstOrDefaultAsync(c => c.Code == "CAT_AUTH", cancellationToken);
        PermissionCategory? patientCat = await dbContext.PermissionCategories.FirstOrDefaultAsync(c => c.Code == "CAT_PATIENTS", cancellationToken);
        PermissionCategory? roleCat = await dbContext.PermissionCategories.FirstOrDefaultAsync(c => c.Code == "CAT_ROLES", cancellationToken);

        if (authCat is not null && patientCat is not null && roleCat is not null)
        {
            var defaultGroup = new PermissionGroup(authCat.Id, "GRP_DEFAULT", "General Operations", "Default group");
            if (!await dbContext.PermissionGroups.AnyAsync(g => g.Code == "GRP_DEFAULT", cancellationToken))
            {
                dbContext.PermissionGroups.Add(defaultGroup);
                await dbContext.SaveChangesAsync(cancellationToken);
            }
            else
            {
                defaultGroup = await dbContext.PermissionGroups.FirstAsync(g => g.Code == "GRP_DEFAULT", cancellationToken);
            }

            var samplePermissions = new (string Code, string Name, string Desc, Guid CatId, string Action)[]
            {
                (Permissions.Patients.Read, "Read Patient Records", "View patient demographics", patientCat.Id, "READ"),
                (Permissions.Patients.Create, "Create Patient Record", "Register new patient", patientCat.Id, "CREATE"),
                (Permissions.Patients.Update, "Update Patient Record", "Edit existing patient details", patientCat.Id, "UPDATE"),
                (Permissions.Patients.Delete, "Delete Patient Record", "Soft-delete patient record", patientCat.Id, "DELETE"),
                (Permissions.Roles.Read, "Read Roles", "View role configurations", roleCat.Id, "READ"),
                (Permissions.Roles.Create, "Create Roles", "Create new system/hospital role", roleCat.Id, "CREATE"),
                (Permissions.Roles.AssignPermission, "Assign Permissions", "Grant or revoke role permissions", roleCat.Id, "ASSIGN"),
            };

            foreach (var (code, name, desc, catId, action) in samplePermissions)
            {
                if (!await dbContext.Permissions.AnyAsync(p => p.Code == code, cancellationToken))
                {
                    var p = new Permission(new PermissionCode(code), name, desc, catId, defaultGroup.Id, action);
                    dbContext.Permissions.Add(p);
                }
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        // 4. Grant All Permissions to SUPER_ADMIN
        Role? superAdminRole = await dbContext.Roles.FirstOrDefaultAsync(r => r.Code == "SUPER_ADMIN", cancellationToken);
        if (superAdminRole is not null)
        {
            List<Permission> allPerms = await dbContext.Permissions.ToListAsync(cancellationToken);
            foreach (Permission perm in allPerms)
            {
                if (!await dbContext.RolePermissions.AnyAsync(rp => rp.RoleId == superAdminRole.Id && rp.PermissionId == perm.Id, cancellationToken))
                {
                    dbContext.RolePermissions.Add(new RolePermission(superAdminRole.Id, perm.Id, "SystemSeeder", now));
                }
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        // 5. Seed Default Admin, Doctor, and Nurse User Accounts
        var defaultUsers = new (string Email, string Username, string PlainPassword, string RoleCode)[]
        {
            ("admin@hospital.com", "admin", "Admin@123", "SUPER_ADMIN"),
            ("doctor@hospital.com", "doctor", "Doctor@123", "DOCTOR"),
            ("nurse@hospital.com", "nurse", "Nurse@123", "NURSE"),
        };

        foreach (var (email, username, plainPassword, roleCode) in defaultUsers)
        {
            if (!await dbContext.UserAccounts.AnyAsync(u => u.Email == email || u.Username == username, cancellationToken))
            {
                var userAccount = new UserAccount(email, username, now);
                string hash = BCrypt.Net.BCrypt.HashPassword(plainPassword);
                var credential = new UserCredential(userAccount.Id, hash, now);
                userAccount.AttachCredential(credential, now);

                dbContext.UserAccounts.Add(userAccount);
                dbContext.UserCredentials.Add(credential);
                await dbContext.SaveChangesAsync(cancellationToken);

                Role? role = await dbContext.Roles.FirstOrDefaultAsync(r => r.Code == roleCode, cancellationToken);
                if (role is not null)
                {
                    dbContext.UserRoles.Add(new UserRole(userAccount.Id, role.Id, "SystemSeeder", now));
                    await dbContext.SaveChangesAsync(cancellationToken);
                }
            }
        }
    }
}
