using MassTransit;
using Microsoft.EntityFrameworkCore;
using Payment.Application.Common.Interfaces;
using Payment.Application.Common.Models;
using Payment.Infrastructure.BackgroundJobs;
using Payment.Infrastructure.ExternalServices;
using Payment.Infrastructure.Middleware;
using Payment.Infrastructure.Persistence;
using System.Net.Http.Headers;

var builder = WebApplication.CreateBuilder(args);

// 1. Add Infrastructure: SQL Server & DbContext
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<PaymentDbContext>(options =>
    options.UseSqlServer(connectionString));

// 2. Link Interface to Implementation (Dependency Injection)
builder.Services.AddScoped<IPaymentDbContext>(provider =>
    provider.GetRequiredService<PaymentDbContext>());

// 3. Add Standard API Services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddScoped<IPaystackSecurity, PaystackSecurity>();

// 4. Configure Swagger
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Payment Service API",
        Version = "v1",
        Description = "Handles School Fees and Staff Payroll (Nigerian Fintech Standard)"
    });
});

// Bind Paystack Settings (Optional, but kept for your Background Worker if needed)
builder.Services.Configure<PaystackSettings>(
    builder.Configuration.GetSection("Paystack"));

builder.Services.AddHostedService<PaymentReconciliationWorker>();

// --- REWRITTEN HTTP CLIENT REGISTRATION ---
// This ensures the SecretKey is pulled correctly from User Secrets
builder.Services.AddHttpClient<IPaystackService, PaystackService>(client =>
{
    var secretKey = builder.Configuration["Paystack:SecretKey"];

    client.BaseAddress = new Uri("https://api.paystack.co/");
    client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", secretKey);
    client.DefaultRequestHeaders.Accept.Add(
        new MediaTypeWithQualityHeaderValue("application/json"));
});

// 5. Configure MassTransit (RabbitMQ)
builder.Services.AddMassTransit(x =>
{
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/");
    });
});

// 6. Configure MediatR
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(IPaystackService).Assembly));

var app = builder.Build();

// 7. Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Payment Service v1");
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.MapControllers();

// --- Automated Database Migration Logic ---
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<IPaymentDbContext>();
        if (context is DbContext efContext)
        {
            await efContext.Database.MigrateAsync();
            Console.WriteLine("--> Database Migrations applied successfully.");
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating the database.");
    }
}

app.Run();