using Microsoft.EntityFrameworkCore;
using FlorivaBusinessLogic.Mapping;
using FlorivaBusinessLogic.Interfaces;
using FlorivaBusinessLogic.Services;
using FlorivaDataAccess.Data;
using FlorivaDataAccess.Repository;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();

// DAL
builder.Services.AddDbContext<AppDbContext>(options
    => options.UseSqlServer(builder.Configuration.GetConnectionString("BasicConnection")));
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<INurseryRepository, NurseryRepository>();
builder.Services.AddScoped<IGardeningServiceRepository, GardeningServiceRepository>();
builder.Services.AddScoped<IServiceBookingRepository, ServiceBookingRepository>();

// BLL
builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile));
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<INurseryService, NurseryService>();
builder.Services.AddScoped<IGardeningServiceService, GardeningServiceService>();
builder.Services.AddScoped<IServiceBookingService, ServiceBookingService>();

var app = builder.Build();

app.UseAuthorization();

app.MapControllers();

app.Run();