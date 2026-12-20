using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace BeautySalon.Infrastructure.Nats;

/// <summary>
/// Подключает сервер салона к потоку записей.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Регистрирует клиент NATS и фоновую обработку сообщений JetStream.
    /// </summary>
    /// <param name="builder">Построитель серверного приложения.</param>
    public static void AddAppointmentConsumer(this IHostApplicationBuilder builder)
    {
        if (string.IsNullOrWhiteSpace(builder.Configuration.GetConnectionString("nats")))
            throw new InvalidOperationException("Не настроено подключение ConnectionStrings:nats.");

        builder.Services.AddOptions<ConsumerOptions>()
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

        builder.Services.AddSingleton<SubscriptionHealthCheck>();
        builder.Services.AddHealthChecks().AddCheck<SubscriptionHealthCheck>("appointment-subscription");
        builder.Services.AddHostedService<AppointmentConsumer>();
    }
}
