using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using WebBanHang.API.Extensions;
using WebBanHang.API.Middleware;
using WebBanHang.Application.Interfaces.Caching;
using WebBanHang.Application.Interfaces.Repositories;
using WebBanHang.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Dependency Injection
builder.Services.AddDatabase(builder.Configuration);
builder.Services.AddCaching(builder.Configuration);
builder.Services.AddRepositories();
builder.Services.AddBusinessServices();

//CORS Configuration
builder.Services.ConfigureCors();

// API Controllers
builder.Services.AddControllers();

// Swagger Extension
builder.Services.AddSwaggerExtension();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "WebBanHang API v1");
    });
}

// 1. JWT Authentication Middleware (Decode token string -> UserId)
app.UseMiddleware<JwtMiddleware>();

// 2. User Validation Middleware (Check if user exists via Redis/DB)
app.UseMiddleware<UserValidationMiddleware>();

app.UseAuthorization();

app.MapControllers();
 
// Warm up Bloom Filter
using (var scope = app.Services.CreateScope())
{
    var bloomFilter = scope.ServiceProvider.GetRequiredService<IBloomFilterService>();
    var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
    var products = await unitOfWork.Products.GetSummariesAsync();
    foreach (var p in products)
    {
        await bloomFilter.AddAsync(p.Id);
    }
}

app.Run();
