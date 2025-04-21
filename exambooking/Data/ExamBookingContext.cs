using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using ExamBooking.BusinessLogic;
using ExamBooking.BusinessLogic.Users;
using static ExamBooking.BusinessLogic.TeacherActions;

namespace ExamBooking.Data;
public class ExamBookingContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Exam> Exams { get; set; }
    public DbSet<Resource> Resources { get; set; }

    public string DbPath { get; }
    public string MigrationsDirectory;


    public ExamBookingContext()
    {
        var folder = Environment.SpecialFolder.LocalApplicationData;
        var path = Environment.GetFolderPath(folder);
        //DbPath = Path.Join(path, "exambooking.db");
        DbPath = Path.Join(path, "exam_users.db");
        this.MigrationsDirectory = "Data/";
    }
    public ExamBookingContext(DbContextOptions<ExamBookingContext> options)
        : base(options)
    {
    }

    // The following configures EF to create a Sqlite database file in the
    // special "local" folder for your platform.
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        string? postgresUser = Environment.GetEnvironmentVariable("POSTGRES_USER_NAME");
        string? postgresPassword = Environment.GetEnvironmentVariable("POSTGRES_USER_PASSWORD");

        options.UseNpgsql($"Host=dc303.dawsoncollege.qc.ca;Port=5432;Database=dawsonexamscheduler;Username={postgresUser};Password={postgresPassword}"
        );
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Resource>()
            .HasDiscriminator<string>("ResourceType")
            .HasValue<GenericResource>("Resource")
            .HasValue<ExaminationRoom>("ExaminationRoom");

        modelBuilder.Entity<User>()
            .HasDiscriminator<string>("UserType")
            .HasValue<Student>("Student")
            .HasValue<Teacher>("Teacher");

        modelBuilder.Entity<User>()
            .Property(u => u.HashedPassword)
            .HasColumnName("PasswordHash");

        modelBuilder.Entity<Exam>()
            .HasOne(e => e.Teacher)
            .WithMany(t => t.Exams)
            .HasForeignKey(e => e.TeacherId);

        modelBuilder.Entity<Exam>()
            .HasMany(e => e.Attendees)
            .WithMany(s => s.ParticipatingExams)
            .UsingEntity(j => j.ToTable("ExamStudent"));

        modelBuilder.Entity<Exam>()
            .HasMany(e => e.ProvidedResources)
            .WithMany(r => r.AssignedExams)
            .UsingEntity(j => j.ToTable("ExamResource"));

        modelBuilder.Entity<Exam>()
            .HasOne(e => e.Room)
            .WithMany()
            .HasForeignKey(e => e.RoomId);
    }
}
