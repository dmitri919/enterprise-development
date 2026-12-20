using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace BeautySalon.Infrastructure.Nats;

/// <summary>
/// Сообщает Aspire, когда подписчик подготовил поток для генератора.
/// </summary>
internal sealed class SubscriptionHealthCheck : IHealthCheck
{
    private volatile bool _isReady;

    /// <summary>
    /// Поток и подписка созданы на стороне NATS.
    /// </summary>
    public bool IsReady
    {
        get => _isReady;
        set => _isReady = value;
    }

    /// <summary>
    /// Проверяет готовность подписки без дополнительных запросов к JetStream.
    /// </summary>
    /// <param name="context">Контекст проверки доступности.</param>
    /// <param name="cancellationToken">Токен отмены проверки.</param>
    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, CancellationToken cancellationToken = default) =>
        Task.FromResult(IsReady
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Unhealthy("Подписка на записи ещё не готова."));
}
