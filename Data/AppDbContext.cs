using HelpDeskIA2.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskIA2.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<User>(options)
{
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<TicketStatus> TicketStatuses => Set<TicketStatus>();
    public DbSet<PriorityTicket> PriorityTickets => Set<PriorityTicket>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<User>(entity =>
        {
            entity.Property(x => x.FullName).HasMaxLength(150).IsRequired();
        });

        builder.Entity<Ticket>(entity =>
        {
            entity.HasIndex(x => x.TicketNumber).IsUnique();
            entity.Property(x => x.TicketNumber).HasMaxLength(32).IsRequired();
            entity.Property(x => x.Title).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(4000).IsRequired();

            entity.HasOne(x => x.Status).WithMany(x => x.Tickets)
                .HasForeignKey(x => x.StatusId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Priority).WithMany(x => x.Tickets)
                .HasForeignKey(x => x.PriorityId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.CreatedBy).WithMany(x => x.CreatedTickets)
                .HasForeignKey(x => x.CreatedById).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.AssignedTo).WithMany(x => x.AssignedTickets)
                .HasForeignKey(x => x.AssignedToId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.ResolvedBy).WithMany(x => x.ResolvedTickets)
                .HasForeignKey(x => x.ResolvedById).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.ClosedBy).WithMany(x => x.ClosedTickets)
                .HasForeignKey(x => x.ClosedById).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<TicketStatus>(entity =>
        {
            entity.HasIndex(x => x.Name).IsUnique();
            entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
        });

        builder.Entity<PriorityTicket>(entity =>
        {
            entity.HasIndex(x => x.Name).IsUnique();
            entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
        });
    }
}
