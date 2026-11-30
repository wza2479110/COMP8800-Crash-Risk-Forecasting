using CrashMapMvc.Models;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;
using CrashMapApi_Project.Services;
using CrashMapApi_Project.Services.Forecasting;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.NumberHandling =
            System.Text.Json.Serialization.JsonNumberHandling.AllowNamedFloatingPointLiterals;
    });

builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.Strict; // Ĭ�Ͼ����ϸ���ʽд����Ҳ��
    });

builder.Services.AddDbContext<CrashDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("CrashDb"),
        o => o.UseNetTopologySuite()
    )
);

// Register prediction services
builder.Services.AddScoped<PoissonPredictor>();
builder.Services.AddSingleton<RateEngine>();
builder.Services.AddSingleton<HoldoutEvaluator>();
builder.Services.AddSingleton<LocationNormalizer>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

//app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
