using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OpenTelemetry;
using OpenTelemetry.Exporter;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Scalar.AspNetCore;
using template.Application.Abstractions;
using template.Application.Interfaces;
using template.Application.Services;
using template.Domain.Entities;
using template.Domain.Entities.Auth;
using template.Endpoints;
using template.Exceptions;
using template.Infrastructure.Data;
using template.Infrastructure.Identity;
using template.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddHttpContextAccessor();

//EXCEPTIONS
builder.Services.AddProblemDetails(config =>
    config.CustomizeProblemDetails = context =>
    {
        context.ProblemDetails.Extensions.TryAdd("requestId", context.HttpContext.TraceIdentifier);
    });
builder.Services.AddExceptionHandler<RequestExceptionHandler>();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();


//SERVICES
builder.Services.AddScoped<IIdentityService, IdentityService>();
builder.Services.AddScoped<IApplicationService, ApplicationService>();

//AUTHORIZATION
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("JwtOptions"));
builder.Services.AddSingleton<IConfigureOptions<JwtBearerOptions>, ConfigureJwtBearerOptions>();

builder.Services.AddIdentity<User, Role>()
    .AddEntityFrameworkStores<AppDbContext>();
    

builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer();

builder.Services.AddAuthorization();

//DB CONTEXT
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("users-db")));

//OPEN TELEMETRY
// builder.Services
//     .AddOpenTelemetry()
//     .UseOtlpExporter()                
//     .WithTracing(t => t
//         .AddAspNetCoreInstrumentation()
//         .AddHttpClientInstrumentation()
//         .AddEntityFrameworkCoreInstrumentation()
//     )
//     .WithMetrics(m => m
//         .AddAspNetCoreInstrumentation()
//         .AddHttpClientInstrumentation()
//         .AddRuntimeInstrumentation()
//     )
//     .WithLogging();  

builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    await app.InitializeAsync();
}

// TEST ENDPOINT
app.MapGet("Helloworld", (ClaimsPrincipal principal) =>
{
    var claimsByType = principal.Claims
        .GroupBy(c => c.Type)
        .ToDictionary(g => g.Key, g => g.Select(c => c.Value).ToList());

    return Results.Ok(claimsByType);
}).RequireAuthorization();

app.MapApplicationEndpoints(app.Environment);
app.MapAdminEndpoints(app.Environment);
app.MapUserEndpoints(app.Environment);

app.UseExceptionHandler();

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.Run();