using BeautySalon.Generator;
using BeautySalon.ServiceDefaults;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddOptions<GeneratorOptions>()
    .BindConfiguration("Generator")
    .Validate(options => options.ClientIds.Length > 0 &&
        options.ClientIds.All(id => id > 0), "Укажите идентификаторы клиентов.")
    .Validate(options => options.Offers.Length > 0 &&
        options.Offers.All(o => o.MasterId > 0 && o.ServiceId > 0),
        "Укажите мастеров и доступные им услуги.")
    .ValidateOnStart();
builder.Services.AddSingleton<AppointmentGenerator>();

if (string.IsNullOrWhiteSpace(builder.Configuration.GetConnectionString("nats")))
    throw new InvalidOperationException("Не настроено подключение ConnectionStrings:nats.");

builder.Services.AddOptions<PublisherOptions>()
    .BindConfiguration("Nats")
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.AddNatsClient("nats", configureOptions: opts => opts with
{
    RetryOnInitialConnect = true,
    MaxReconnectRetry = -1,
    ReconnectWaitMin = TimeSpan.FromSeconds(1),
    ReconnectWaitMax = TimeSpan.FromSeconds(10)
});
builder.Services.AddSingleton<AppointmentPublisher>();

var app = builder.Build();

app.UseExceptionHandler();
app.MapDefaultEndpoints();
app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    app.MapGet("/", () => Results.Redirect("/scalar")).ExcludeFromDescription();
}

app.Run();
