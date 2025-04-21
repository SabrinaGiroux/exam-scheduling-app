using ExamBooking.Data;
using Microsoft.EntityFrameworkCore;
using ExamBooking.BusinessLogic;
using ExamBooking.BusinessLogic.Users;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ExamBookingContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgresConnection")));  // Use PostgreSQL here

builder.Services.AddScoped<UserManager>();
builder.Services.AddScoped<ExamManager>();
builder.Services.AddScoped<ResourceManager>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ExamBookingContext>();
    db.Database.Migrate();
}

app.Run();
