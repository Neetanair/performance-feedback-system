


//using Microsoft.EntityFrameworkCore;
//using PerformanceFeedbackSystem.Data;
//using PerformanceFeedbackSystem.Services;

//var builder = WebApplication.CreateBuilder(args);

//// Razor Pages + Controllers (for REST API)
//builder.Services.AddRazorPages();
//builder.Services.AddControllers();

//// In-memory data store
//builder.Services.AddSingleton<AppDataStore>();

//var app = builder.Build();

//app.UseStaticFiles();
//app.UseRouting();

//app.MapRazorPages();
//app.MapGet("/", context =>
//{
//    context.Response.Redirect("/Employees");
//    return Task.CompletedTask;
//});

//app.MapControllers();

//app.Run();

using Microsoft.EntityFrameworkCore;
using PerformanceFeedbackSystem.Data;

var builder = WebApplication.CreateBuilder(args);

// Razor Pages + Controllers
builder.Services.AddRazorPages();
builder.Services.AddControllers();

// ✅ Configure SQL Server connection
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.MapRazorPages();
app.MapControllers();

// Redirect root → /Employees
app.MapGet("/", context =>
{
    context.Response.Redirect("/Employees");
    return Task.CompletedTask;
});

app.Run();


