using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using ExamBooking.BusinessLogic;
using ExamBooking.BusinessLogic.Users;
using static ExamBooking.BusinessLogic.TeacherActions;

namespace ExamBooking.Data;
public class ExamBookingContext : DbContext
{
    public virtual DbSet<User> Users { get; set; }
    public virtual DbSet<Exam> Exams { get; set; }
    public virtual DbSet<Resource> Resources { get; set; }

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
        //----------Resource inheritance mapping
        modelBuilder.Entity<Resource>()
            .HasDiscriminator<string>("ResourceType")
            .HasValue<GenericResource>("Resource")
            .HasValue<ExaminationRoom>("ExaminationRoom");


        //----------User inheritance mapping
        modelBuilder.Entity<User>()
            .HasDiscriminator<string>("UserType")
            .HasValue<Student>("Student")
            .HasValue<Teacher>("Teacher");

        modelBuilder.Entity<User>()
            .Property(u => u.HashedPassword)
            .HasColumnName("PasswordHash");


        //------------Relationships btw entities
        // One-to-Many: Each Exam has one Teacher, each Teacher can create many Exams
        modelBuilder.Entity<Exam>()
            .HasOne(e => e.Teacher)
            .WithMany(t => t.Exams)
            .HasForeignKey(e => e.TeacherId);

        // Many-to-Many: An Exam can have many Student attendees, and a Student can join many Exams
        modelBuilder.Entity<Exam>()
            .HasMany(e => e.Attendees)
            .WithMany(s => s.ParticipatingExams)
            .UsingEntity(j => j.ToTable("ExamStudent"));

        // Many-to-Many: Exams can require multiple Resources, and Resources can be used in multiple Exams
        modelBuilder.Entity<Exam>()
            .HasMany(e => e.ProvidedResources)
            .WithMany(r => r.AssignedExams)
            .UsingEntity(j => j.ToTable("ExamResource"));

        // One-to-Many: Each Exam has one Room (which is a Resource),
        // The Room navigation is of type Resource & x back reference from Room to Exam
        modelBuilder.Entity<Exam>()
            .HasOne(e => e.Room)
            .WithMany()
            .HasForeignKey(e => e.RoomId);
    }
}
