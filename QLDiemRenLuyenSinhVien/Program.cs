using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QLDiemRenLuyenSinhVien.Application.Interfaces;
using QLDiemRenLuyenSinhVien.Application.Services;
using QLDiemRenLuyenSinhVien.Infrastructure.Data;
using QLDiemRenLuyenSinhVien.Infrastructure.Repositories;
using QLDiemRenLuyenSinhVien.src.QLDiemRenLuyenSinhVien.Domain.Entities;
using QLDiemRenLuyenSinhVien.src.QLDiemRenLuyenSinhVien.Infrastructure.Data;
using Serilog;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Cấu hình Ser Eurasian
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();
builder.Host.UseSerilog();

// Thêm dịch vụ MVC
builder.Services.AddControllersWithViews();

// Cấu hình DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Cấu hình Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 4; // Mật khẩu tối thiểu 4 ký tự
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireDigit = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Cấu hình AutoMapper
builder.Services.AddAutoMapper(Assembly.GetExecutingAssembly());

// Cấu hình Dependency Injection
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IRepository<SinhVien>, Repository<SinhVien>>();
builder.Services.AddScoped<IRepository<NhanVien>, Repository<NhanVien>>();

// Cấu hình Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = app.Build();

// Cấu hình pipeline
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();