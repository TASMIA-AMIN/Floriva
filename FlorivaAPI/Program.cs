using FlorivaBusinessLogic.Interfaces;
using FlorivaBusinessLogic.Repositories;
using FlorivaBusinessLogic.Services;
using FlorivaDataAccess.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<FlorivaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("FlorivaConnection")));
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});
builder.Services.AddCors(options => options.AddPolicy("FlorivaMvc", policy =>
    policy.AllowAnyHeader().AllowAnyMethod()
        .WithOrigins("https://localhost:7002", "http://localhost:5002")));

var app = builder.Build();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseCors("FlorivaMvc");
app.MapControllers();
app.MapGet("/", () => Results.Ok("Floriva Member 2 API is running."));

// Apply migrations manually from Visual Studio Package Manager Console before first run.
if (app.Configuration.GetValue<bool>("SeedSampleData"))
    await FlorivaAPI.DataSeeder.SeedAsync(app.Services);

app.Run();
