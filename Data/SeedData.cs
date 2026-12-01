using HelpDeskIA2.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskIA2.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services, IConfiguration configuration)
    {
        var db = services.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<User>>();
        foreach (var role in new[] { "Admin", "User" })
            if (!await roleManager.RoleExistsAsync(role)) await roleManager.CreateAsync(new IdentityRole(role));

        var adminEmail = configuration["Admin:Email"];
        var adminPassword = configuration["Admin:Password"];
        if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
            throw new InvalidOperationException("Configure Admin:Email and Admin:Password using User Secrets or environment variables.");

        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin is null)
        {
            admin = new User { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true, FullName = "Administrador", CreatedAt = DateTime.UtcNow };
            var result = await userManager.CreateAsync(admin, adminPassword);
            if (!result.Succeeded) throw new InvalidOperationException(string.Join("; ", result.Errors.Select(x => x.Description)));
        }
        if (!await userManager.IsInRoleAsync(admin, "Admin")) await userManager.AddToRoleAsync(admin, "Admin");

        if (!await db.TicketStatuses.AnyAsync())
            db.TicketStatuses.AddRange(new TicketStatus { Name = "Open" }, new TicketStatus { Name = "In Progress" }, new TicketStatus { Name = "Resolved" }, new TicketStatus { Name = "Closed" });
        if (!await db.PriorityTickets.AnyAsync())
            db.PriorityTickets.AddRange(new PriorityTicket { Name = "Low" }, new PriorityTicket { Name = "Medium" }, new PriorityTicket { Name = "High" }, new PriorityTicket { Name = "Critical" });
        await db.SaveChangesAsync();
    }
}
