using Microsoft.EntityFrameworkCore;
using Pulse.Core.Enums;
using Pulse.Core.Models;

namespace Pulse.Infrastructure.Data;

public class PulseDbContext : DbContext
{
    public PulseDbContext(DbContextOptions<PulseDbContext> options)
        : base(options)
    {
    }

    public DbSet<Message> Messages => Set<Message>();
    public DbSet<AnalysisResult> AnalysisResults => Set<AnalysisResult>();
    public DbSet<ActionTask> ActionTasks => Set<ActionTask>();
    public DbSet<Contact> Contacts => Set<Contact>();
    public DbSet<AppState> AppStates => Set<AppState>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Message>(entity =>
        {
            entity.HasKey(message => message.Id);
            entity.Property(message => message.ExternalId).IsRequired().HasMaxLength(256);
            entity.Property(message => message.Subject).IsRequired().HasMaxLength(512);
            entity.Property(message => message.Body).IsRequired().HasMaxLength(4000);
            entity.Property(message => message.SenderEmail).IsRequired().HasMaxLength(320);
            entity.Property(message => message.SenderName).IsRequired().HasMaxLength(256);
            entity.Property(message => message.ChannelOrThread).IsRequired().HasMaxLength(256);

            entity.HasIndex(message => message.ExternalId).IsUnique();
            entity.HasIndex(message => message.Source);
            entity.HasIndex(message => message.ReceivedAt);

            entity.HasOne(message => message.Analysis)
                .WithOne(analysis => analysis.Message)
                .HasForeignKey<AnalysisResult>(analysis => analysis.MessageId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AnalysisResult>(entity =>
        {
            entity.HasKey(analysis => analysis.Id);
            entity.Property(analysis => analysis.Summary).IsRequired().HasMaxLength(1000);
            entity.Property(analysis => analysis.Deadline).HasMaxLength(256);
            entity.Property(analysis => analysis.SuggestedAction).HasMaxLength(1000);
            entity.HasIndex(analysis => analysis.Priority);
        });

        modelBuilder.Entity<ActionTask>(entity =>
        {
            entity.HasKey(task => task.Id);
            entity.Property(task => task.Title).IsRequired().HasMaxLength(512);
            entity.Property(task => task.Description).HasMaxLength(2000);
            entity.Property(task => task.Deadline).HasMaxLength(256);

            entity.HasOne(task => task.SourceMessage)
                .WithMany()
                .HasForeignKey(task => task.SourceMessageId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Contact>(entity =>
        {
            entity.HasKey(contact => contact.Id);
            entity.Property(contact => contact.Email).IsRequired().HasMaxLength(320);
            entity.Property(contact => contact.Name).IsRequired().HasMaxLength(256);
            entity.Property(contact => contact.SlackUserId).HasMaxLength(128);
            entity.HasIndex(contact => contact.Email).IsUnique();

            entity.HasData(
                new Contact
                {
                    Id = new Guid("11111111-1111-1111-1111-111111111111"),
                    Email = "boss@example.com",
                    Name = "Sample Boss",
                    Role = ContactRole.Boss,
                    MessageCount = 0,
                    LastContactAt = new DateTime(2026, 6, 27, 0, 0, 0, DateTimeKind.Utc)
                },
                new Contact
                {
                    Id = new Guid("22222222-2222-2222-2222-222222222222"),
                    Email = "client@example.com",
                    Name = "Sample Client",
                    Role = ContactRole.Client,
                    MessageCount = 0,
                    LastContactAt = new DateTime(2026, 6, 27, 0, 0, 0, DateTimeKind.Utc)
                },
                new Contact
                {
                    Id = new Guid("33333333-3333-3333-3333-333333333333"),
                    Email = "teammate@example.com",
                    Name = "Sample Teammate",
                    Role = ContactRole.Teammate,
                    MessageCount = 0,
                    LastContactAt = new DateTime(2026, 6, 27, 0, 0, 0, DateTimeKind.Utc)
                });
        });

        modelBuilder.Entity<AppState>(entity =>
        {
            entity.HasKey(state => state.Key);
            entity.Property(state => state.Key).HasMaxLength(128);
            entity.Property(state => state.Value).IsRequired();
        });
    }
}
