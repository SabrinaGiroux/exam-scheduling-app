using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using ExamBooking.BusinessLogic;
using ExamBooking.BusinessLogic.Users;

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

    // The following configures EF to create a Sqlite database file in the
    // special "local" folder for your platform.
    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite($"Data Source={DbPath}");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Resource>()
            .HasDiscriminator<string>("ResourceType")
            .HasValue<ExaminationRoom>("ExaminationRoom");

        modelBuilder.Entity<User>()
            .HasDiscriminator<string>("UserType")
            .HasValue<Student>("Student")
            .HasValue<Teacher>("Teacher");

        modelBuilder.Entity<User>()
            .Property(u => u.HashedPassword)
            .HasColumnName("PasswordHash");
    }
}
