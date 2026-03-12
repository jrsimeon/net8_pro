// // using AccountingApp.Data;
// // using Microsoft.EntityFrameworkCore;

// var builder = WebApplication.CreateBuilder(args);

// // Add Razor Pages service
// builder.Services.AddRazorPages();

// // Database (SQLite)
// // builder.Services.AddDbContext<AppDbContext>(options =>
// //     options.UseSqlite("Data Source=accounting.db"));

// var app = builder.Build();

// // Middleware
// if (!app.Environment.IsDevelopment())
// {
//     app.UseExceptionHandler("/Error");
// }

// app.UseStaticFiles();
// app.UseRouting();

// // Map Razor Pages
// app.MapRazorPages();

// app.Run();


using AccountingApp.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=accounting.db"));

var app = builder.Build();

app.UseStaticFiles();

app.MapRazorPages();

app.Run();

