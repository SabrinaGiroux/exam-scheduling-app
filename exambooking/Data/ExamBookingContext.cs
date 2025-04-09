using Microsoft.EntityFrameworkCore;
using ExamBooking.BusinessLogic;

namespace ExamBooking.Data;
public class ExamBookingContext : DbContext {
    public DbSet<User> Users;
    public DbSet<Exam> Exams;

    public DbSet<Resource> Resources;

    public string DbPath;
     public string MigrationsDirectory;

    public ExamBookingContext()
    {
        var folder = Environment.SpecialFolder.LocalApplicationData;
        var path = Environment.GetFolderPath(folder);
        DbPath = Path.Join(path, "exambooking.db");
        this.MigrationsDirectory = "Data/";
    }

    // The following configures EF to create a Sqlite database file in the
    // special "local" folder for your platform.
    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite($"Data Source={DbPath}");
} 
