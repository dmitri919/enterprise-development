using BeautySalon.Api.Infrastructure;
using BeautySalon.Application;
using BeautySalon.Application.Services;
using BeautySalon.Infrastructure.InMemory;
using BeautySalon.ServiceDefaults;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

builder.Services.AddApplication();
builder.Services.AddInMemoryInfrastructure();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddOpenApi();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var app = builder.Build();
app.MapDefaultEndpoints();

app.UseExceptionHandler();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
        options.SwaggerEndpoint("/openapi/v1.json", "BeautySalon API v1"));
}
app.UseHttpsRedirection();
app.MapControllers();
app.Run();