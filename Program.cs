// Program.cs
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using _fitnesstrackerApp441.Data;
using _fitnesstrackerApp441.Models;

var builder = WebApplication.CreateBuilder(args);

// ---------- SERVICES ----------
builder.Services.AddControllersWithViews();

// Add IHttpContextAccessor so Razor views can access Request safely
builder.Services.AddHttpContextAccessor();

// Configure EF Core with SQLite (change filename if you want)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                       ?? "Data Source=fitness.db";
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

// ---------- BUILD ----------
var app = builder.Build();

// ---------- MIDDLEWARE ----------
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// default route for controllers
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ---------- DB MIGRATION + SEEDING ----------
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        // Apply migrations (creates DB if missing)
        db.Database.Migrate();

        // Seed sample data if empty
        if (!db.Activities.Any())
        {
            db.Activities.AddRange(
                new Activity { Name = "Morning Run", Category = "Male", Duration = 45, Age = 25, Date = DateTime.Now.AddDays(-3) },
                new Activity { Name = "Yoga Session", Category = "Female", Duration = 30, Age = 30, Date = DateTime.Now.AddDays(-2) },
                new Activity { Name = "Weight Lifting", Category = "Male", Duration = 60, Age = 28, Date = DateTime.Now.AddDays(-1) },
                new Activity { Name = "Cycling", Category = "Male", Duration = 40, Age = 22, Date = DateTime.Now },
                new Activity { Name = "Meditation", Category = "Female", Duration = 15, Age = 35, Date = DateTime.Now }
            );
            db.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        // If seeding/migration fails, log to console so you can see the error
        // (in production you would use a logger)
        Console.WriteLine("Error while migrating or seeding the database:");
        Console.WriteLine(ex);
        throw; // rethrow so dev can see the failure
    }
}

// ---------- RUN ----------
app.Run();
