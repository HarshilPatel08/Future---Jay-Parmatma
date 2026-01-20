using Auth.Domain;
using Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Auth.Infrastructure.Persistence;

/// <summary>
/// Seeds default roles and permissions
/// </summary>
public static class DatabaseSeeder
{
    public static async Task SeedAsync(AuthDbContext context)
    {
        // Ensure database is created
        await context.Database.EnsureCreatedAsync();

        // Seed Permissions
        await SeedPermissionsAsync(context);

        // Seed Roles
        await SeedRolesAsync(context);

        // Seed Role-Permission mappings
        await SeedRolePermissionsAsync(context);

        await context.SaveChangesAsync();
    }

    private static async Task SeedPermissionsAsync(AuthDbContext context)
    {
        if (await context.Permissions.AnyAsync())
            return;

        var permissions = Permissions.GetAll().Select(name => new Permission(name, GetPermissionDescription(name))).ToList();
        await context.Permissions.AddRangeAsync(permissions);
    }

    private static async Task SeedRolesAsync(AuthDbContext context)
    {
        if (await context.Roles.AnyAsync())
            return;

        var roles = new[]
        {
            new Role(Roles.User, "Regular user"),
            new Role(Roles.Organizer, "Event organizer"),
            new Role(Roles.Admin, "System administrator"),
            new Role(Roles.SubAdmin, "Sub administrator")
        };

        await context.Roles.AddRangeAsync(roles);
    }

    private static async Task SeedRolePermissionsAsync(AuthDbContext context)
    {
        if (await context.RolePermissions.AnyAsync())
            return;

        var roles = await context.Roles.ToListAsync();
        var permissions = await context.Permissions.ToListAsync();

        var userRole = roles.First(r => r.Name == Roles.User);
        var organizerRole = roles.First(r => r.Name == Roles.Organizer);
        var adminRole = roles.First(r => r.Name == Roles.Admin);
        var subAdminRole = roles.First(r => r.Name == Roles.SubAdmin);

        // USER permissions
        userRole.AddPermission(permissions.First(p => p.Name == Permissions.EventsRead));
        userRole.AddPermission(permissions.First(p => p.Name == Permissions.EventsCreate));
        userRole.AddPermission(permissions.First(p => p.Name == Permissions.BookingsCreate));
        userRole.AddPermission(permissions.First(p => p.Name == Permissions.BookingsReadOwn));
        userRole.AddPermission(permissions.First(p => p.Name == Permissions.PaymentsCreate));
        userRole.AddPermission(permissions.First(p => p.Name == Permissions.PaymentsConfirm));
        userRole.AddPermission(permissions.First(p => p.Name == Permissions.PaymentsReadOwn));

        // ORGANIZER permissions
        organizerRole.AddPermission(permissions.First(p => p.Name == Permissions.EventsRead));
        organizerRole.AddPermission(permissions.First(p => p.Name == Permissions.EventsCreate));
        organizerRole.AddPermission(permissions.First(p => p.Name == Permissions.EventsUpdate));
        organizerRole.AddPermission(permissions.First(p => p.Name == Permissions.EventsDelete));
        organizerRole.AddPermission(permissions.First(p => p.Name == Permissions.BookingsReadAll));
        organizerRole.AddPermission(permissions.First(p => p.Name == Permissions.AnalyticsReadOwn));

        // ADMIN permissions (all)
        foreach (var permission in permissions)
        {
            adminRole.AddPermission(permission);
        }

        // SUB_ADMIN permissions
        subAdminRole.AddPermission(permissions.First(p => p.Name == Permissions.EventsRead));
        subAdminRole.AddPermission(permissions.First(p => p.Name == Permissions.EventsApprove));
        subAdminRole.AddPermission(permissions.First(p => p.Name == Permissions.OrganizersVerify));
        subAdminRole.AddPermission(permissions.First(p => p.Name == Permissions.AnalyticsReadGlobal));

        context.Roles.UpdateRange(userRole, organizerRole, adminRole, subAdminRole);
    }

    private static string GetPermissionDescription(string permissionName)
    {
        return permissionName switch
        {
            Permissions.EventsRead => "Read events",
            Permissions.EventsCreate => "Create events",
            Permissions.EventsUpdate => "Update events",
            Permissions.EventsDelete => "Delete events",
            Permissions.EventsApprove => "Approve events",
            Permissions.BookingsCreate => "Create bookings",
            Permissions.BookingsReadOwn => "Read own bookings",
            Permissions.BookingsReadAll => "Read all bookings",
            Permissions.BookingsCancel => "Cancel bookings",
            Permissions.PaymentsCreate => "Create payments",
            Permissions.PaymentsConfirm => "Confirm payments",
            Permissions.PaymentsCancel => "Cancel payments",
            Permissions.PaymentsRefund => "Refund payments",
            Permissions.PaymentsReadOwn => "Read own payments",
            Permissions.PaymentsReadAll => "Read all payments",
            Permissions.OrganizersVerify => "Verify organizers",
            Permissions.OrganizersRead => "Read organizers",
            Permissions.AnalyticsReadOwn => "Read own analytics",
            Permissions.AnalyticsReadGlobal => "Read global analytics",
            Permissions.AdminFullAccess => "Full admin access",
            Permissions.AdminUsersManage => "Manage users",
            Permissions.AdminRolesManage => "Manage roles",
            _ => permissionName
        };
    }
}

