using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using UMS.BLL.Mapping;
using UMS.BLL.Services;
using UMS.DAL.Data;
using UMS.DAL.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOpenApi();

builder.Services.AddHttpContextAccessor();

// Classroom tenant selection
builder.Services.AddScoped<TenantContext>(sp =>
{
    var accessor = sp.GetRequiredService<
        IHttpContextAccessor>();

    int tenantId = 1;

    if (builder.Environment.IsDevelopment())
    {
        var value = accessor.HttpContext?
            .Request.Headers["X-Tenant-Id"].ToString();

        if (int.TryParse(value, out int id) && id > 0)
        {
            tenantId = id;
        }
    }

    return new TenantContext(tenantId);
});

// Database configuration
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "DefaultConnection")));

// AutoMapper
builder.Services.AddAutoMapper(cfg =>
{
    var license =
        builder.Configuration["AutoMapper:LicenseKey"];

    if (!string.IsNullOrWhiteSpace(license))
    {
        cfg.LicenseKey = license;
    }

}, typeof(MappingProfile).Assembly);

// Dependency Injection
builder.Services.AddScoped<
    IStudentRepository, StudentRepository>();

builder.Services.AddScoped<
    IStudentService, StudentService>();

var app = builder.Build();

if (app.Environment.IsDevelopment() ||
    app.Environment.IsStaging())
{
    app.MapOpenApi();

    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();