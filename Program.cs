using System.Globalization;
using AmericanAirlines.FleetManagement.u202422620.Fleet.Application.EventHandlers;
using AmericanAirlines.FleetManagement.u202422620.Fleet.Application.Queries;
using AmericanAirlines.FleetManagement.u202422620.Fleet.Domain.Repositories;
using AmericanAirlines.FleetManagement.u202422620.Fleet.Infrastructure.Persistence;
using AmericanAirlines.FleetManagement.u202422620.Fleet.Interfaces.REST.Transform;
using AmericanAirlines.FleetManagement.u202422620.FlightOperations.Application.ACL;
using AmericanAirlines.FleetManagement.u202422620.FlightOperations.Domain.Repositories;
using AmericanAirlines.FleetManagement.u202422620.FlightOperations.Infrastructure.Persistence;
using AmericanAirlines.FleetManagement.u202422620.FlightOperations.Interfaces.REST.Transform;
using AmericanAirlines.FleetManagement.u202422620.Shared.Infrastructure.Persistence;
using AmericanAirlines.FleetManagement.u202422620.Shared.Interfaces.REST.ExceptionHandling;
using AmericanAirlines.FleetManagement.u202422620.Shared.Interfaces.REST.Localization;
using AmericanAirlines.FleetManagement.u202422620.Shared.Interfaces.REST.Resources;
using MediatR;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ApiMessageLocalizer>();
builder.Services.AddOpenApi();
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var localizer = context.HttpContext.RequestServices.GetRequiredService<ApiMessageLocalizer>();
        var errors = context.ModelState
            .Select(entry => new
            {
                entry.Key,
                Messages = entry.Value?.Errors
                    .Select(_ => localizer.Get("InvalidField"))
                    .Distinct()
                    .ToArray() ?? Array.Empty<string>()
            })
            .Where(entry => entry.Messages.Length > 0)
            .ToDictionary(entry => entry.Key, entry => entry.Messages);

        return new BadRequestObjectResult(new ApiErrorResource(localizer.Get("ValidationFailed"), errors));
    };
});

var supportedCultures = new[]
{
    new CultureInfo("en-US"),
    new CultureInfo("es-PE")
};

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture("es-PE");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
    options.RequestCultureProviders = new List<IRequestCultureProvider>
    {
        new CustomRequestCultureProvider(context =>
        {
            var requestedLanguage = context.Request.Headers.AcceptLanguage
                .FirstOrDefault()?
                .Split(',', ';')[0]
                .Trim();
            var culture = requestedLanguage?.StartsWith("en", StringComparison.OrdinalIgnoreCase) == true
                ? "en-US"
                : "es-PE";

            return Task.FromResult<ProviderCultureResult?>(new ProviderCultureResult(culture, culture));
        })
    };
});

builder.Services.AddMediatR(configuration =>
    configuration.RegisterServicesFromAssembly(typeof(FlightDispatchedEventHandler).Assembly));

var connectionString = builder.Configuration.GetConnectionString("AmericanAirlines");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("Set the ConnectionStrings__AmericanAirlines environment variable.");
}

builder.Services.AddDbContext<AmericanAirlinesDbContext>(options =>
    options.UseMySQL(connectionString)
        .UseSeeding((context, _) => DatabaseSeeder.Seed((AmericanAirlinesDbContext)context))
        .UseAsyncSeeding((context, _, cancellationToken) =>
            DatabaseSeeder.SeedAsync((AmericanAirlinesDbContext)context, cancellationToken)));

builder.Services.AddScoped<IAircraftRepository, AircraftRepository>();
builder.Services.AddScoped<IFlightRepository, FlightRepository>();
builder.Services.AddScoped<IAircraftManagementAcl, AircraftManagementAcl>();
builder.Services.AddScoped<AircraftAssembler>();
builder.Services.AddScoped<FlightAssembler>();

var app = builder.Build();

app.UseRequestLocalization();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.MapOpenApi("/openapi/{documentName}.json");
app.MapControllers();

await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AmericanAirlinesDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
}

await app.RunAsync();
