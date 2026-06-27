using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Pulse.Infrastructure.Data;

#nullable disable

namespace Pulse.Infrastructure.Migrations;

[DbContext(typeof(PulseDbContext))]
partial class PulseDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "8.0.0");

        modelBuilder.Entity("Pulse.Core.Models.ActionTask", entity =>
        {
            entity.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT");
            entity.Property<DateTime?>("CompletedAt").HasColumnType("TEXT");
            entity.Property<DateTime>("CreatedAt").HasColumnType("TEXT");
            entity.Property<string>("Deadline").HasMaxLength(256).HasColumnType("TEXT");
            entity.Property<string>("Description").HasMaxLength(2000).HasColumnType("TEXT");
            entity.Property<bool>("IsCompleted").HasColumnType("INTEGER");
            entity.Property<int>("Priority").HasColumnType("INTEGER");
            entity.Property<Guid?>("SourceMessageId").HasColumnType("TEXT");
            entity.Property<string>("Title").IsRequired().HasMaxLength(512).HasColumnType("TEXT");

            entity.HasKey("Id");
            entity.HasIndex("SourceMessageId");
            entity.ToTable("ActionTasks");
        });

        modelBuilder.Entity("Pulse.Core.Models.AnalysisResult", entity =>
        {
            entity.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT");
            entity.Property<DateTime>("AnalyzedAt").HasColumnType("TEXT");
            entity.Property<string>("Deadline").HasMaxLength(256).HasColumnType("TEXT");
            entity.Property<bool>("HasRisk").HasColumnType("INTEGER");
            entity.Property<bool>("IsActionRequired").HasColumnType("INTEGER");
            entity.Property<bool>("IsFYI").HasColumnType("INTEGER");
            entity.Property<bool>("IsMentioned").HasColumnType("INTEGER");
            entity.Property<bool>("IsWaitingForReply").HasColumnType("INTEGER");
            entity.Property<Guid>("MessageId").HasColumnType("TEXT");
            entity.Property<int>("MessageType").HasColumnType("INTEGER");
            entity.Property<int>("Priority").HasColumnType("INTEGER");
            entity.Property<float>("RelevanceScore").HasColumnType("REAL");
            entity.Property<string>("SuggestedAction").HasMaxLength(1000).HasColumnType("TEXT");
            entity.Property<string>("Summary").IsRequired().HasMaxLength(1000).HasColumnType("TEXT");

            entity.HasKey("Id");
            entity.HasIndex("MessageId").IsUnique();
            entity.HasIndex("Priority");
            entity.ToTable("AnalysisResults");
        });

        modelBuilder.Entity("Pulse.Core.Models.AppState", entity =>
        {
            entity.Property<string>("Key").HasMaxLength(128).HasColumnType("TEXT");
            entity.Property<DateTime>("UpdatedAt").HasColumnType("TEXT");
            entity.Property<string>("Value").IsRequired().HasColumnType("TEXT");

            entity.HasKey("Key");
            entity.ToTable("AppStates");
        });

        modelBuilder.Entity("Pulse.Core.Models.Contact", entity =>
        {
            entity.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT");
            entity.Property<string>("Email").IsRequired().HasMaxLength(320).HasColumnType("TEXT");
            entity.Property<DateTime>("LastContactAt").HasColumnType("TEXT");
            entity.Property<int>("MessageCount").HasColumnType("INTEGER");
            entity.Property<string>("Name").IsRequired().HasMaxLength(256).HasColumnType("TEXT");
            entity.Property<int>("Role").HasColumnType("INTEGER");
            entity.Property<string>("SlackUserId").HasMaxLength(128).HasColumnType("TEXT");

            entity.HasKey("Id");
            entity.HasIndex("Email").IsUnique();
            entity.ToTable("Contacts");

            entity.HasData(
                new
                {
                    Id = new Guid("11111111-1111-1111-1111-111111111111"),
                    Email = "boss@example.com",
                    LastContactAt = new DateTime(2026, 6, 27, 0, 0, 0, DateTimeKind.Utc),
                    MessageCount = 0,
                    Name = "Sample Boss",
                    Role = 3
                },
                new
                {
                    Id = new Guid("22222222-2222-2222-2222-222222222222"),
                    Email = "client@example.com",
                    LastContactAt = new DateTime(2026, 6, 27, 0, 0, 0, DateTimeKind.Utc),
                    MessageCount = 0,
                    Name = "Sample Client",
                    Role = 2
                },
                new
                {
                    Id = new Guid("33333333-3333-3333-3333-333333333333"),
                    Email = "teammate@example.com",
                    LastContactAt = new DateTime(2026, 6, 27, 0, 0, 0, DateTimeKind.Utc),
                    MessageCount = 0,
                    Name = "Sample Teammate",
                    Role = 1
                });
        });

        modelBuilder.Entity("Pulse.Core.Models.Message", entity =>
        {
            entity.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("TEXT");
            entity.Property<string>("Body").IsRequired().HasMaxLength(4000).HasColumnType("TEXT");
            entity.Property<string>("ChannelOrThread").IsRequired().HasMaxLength(256).HasColumnType("TEXT");
            entity.Property<DateTime>("CreatedAt").HasColumnType("TEXT");
            entity.Property<string>("ExternalId").IsRequired().HasMaxLength(256).HasColumnType("TEXT");
            entity.Property<bool>("IsProcessed").HasColumnType("INTEGER");
            entity.Property<DateTime>("ReceivedAt").HasColumnType("TEXT");
            entity.Property<string>("SenderEmail").IsRequired().HasMaxLength(320).HasColumnType("TEXT");
            entity.Property<string>("SenderName").IsRequired().HasMaxLength(256).HasColumnType("TEXT");
            entity.Property<int>("Source").HasColumnType("INTEGER");
            entity.Property<string>("Subject").IsRequired().HasMaxLength(512).HasColumnType("TEXT");

            entity.HasKey("Id");
            entity.HasIndex("ExternalId").IsUnique();
            entity.HasIndex("ReceivedAt");
            entity.HasIndex("Source");
            entity.ToTable("Messages");
        });

        modelBuilder.Entity("Pulse.Core.Models.ActionTask", entity =>
        {
            entity.HasOne("Pulse.Core.Models.Message", "SourceMessage")
                .WithMany()
                .HasForeignKey("SourceMessageId")
                .OnDelete(DeleteBehavior.SetNull);

            entity.Navigation("SourceMessage");
        });

        modelBuilder.Entity("Pulse.Core.Models.AnalysisResult", entity =>
        {
            entity.HasOne("Pulse.Core.Models.Message", "Message")
                .WithOne("Analysis")
                .HasForeignKey("Pulse.Core.Models.AnalysisResult", "MessageId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            entity.Navigation("Message");
        });

        modelBuilder.Entity("Pulse.Core.Models.Message", entity =>
        {
            entity.Navigation("Analysis");
        });
    }
}
