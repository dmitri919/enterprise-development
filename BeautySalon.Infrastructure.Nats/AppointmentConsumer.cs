using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using BeautySalon.Contracts.Dtos;
using BeautySalon.Contracts.Interfaces;
using BeautySalon.Domain.Exceptions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NATS.Client.Core;
using NATS.Client.JetStream;
using NATS.Client.JetStream.Models;
using NATS.Net;

namespace BeautySalon.Infrastructure.Nats;

/// <summary>
/// Получает записи через JetStream и сохраняет их через службу салона.
/// </summary>
/// <param name="connection">Подключение к NATS.</param>
/// <param name="scopes">Фабрика областей видимости для отдельных записей.</param>
/// <param name="options">Настройки потока и подписки.</param>
/// <param name="readiness">Состояние подписки для проверки доступности API.</param>
/// <param name="logger">Журнал обработки сообщений.</param>
internal sealed class AppointmentConsumer(
    INatsConnection connection,
    IServiceScopeFactory scopes,
    IOptions<ConsumerOptions> options,
    SubscriptionHealthCheck readiness,
    ILogger<AppointmentConsumer> logger) : BackgroundService
{
    private readonly INatsJSContext _context = connection.CreateJetStreamContext();
    private readonly ConsumerOptions _options = options.Value;

    /// <summary>
    /// Восстанавливает подписку после потери соединения с брокером.
    /// </summary>
    /// <param name="stoppingToken">Токен остановки сервера.</param>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var consumer = await SubscribeAsync(stoppingToken);
                readiness.IsReady = true;
                logger.LogInformation("Получение записей из {Subject}", _options.Subject);

                var pullOptions = new NatsJSConsumeOpts
                {
                    MaxMsgs = 1,
                    Expires = TimeSpan.FromSeconds(6),
                    IdleHeartbeat = TimeSpan.FromSeconds(2)
                };
                await foreach (var message in consumer.ConsumeAsync<byte[]>(
                    opts: pullOptions, cancellationToken: stoppingToken))
                {
                    await ProcessAsync(message, stoppingToken);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Повтор подписки через {Delay} с", _options.RetrySeconds);
            }

            readiness.IsReady = false;
            await Task.Delay(TimeSpan.FromSeconds(_options.RetrySeconds), stoppingToken);
        }
    }

    /// <summary>
    /// Настраивает поток и подписку на новые записи без отклонённых сообщений.
    /// </summary>
    /// <param name="ct">Токен остановки сервера.</param>
    private async Task<INatsJSConsumer> SubscribeAsync(CancellationToken ct)
    {
        await _context.CreateOrUpdateStreamAsync(
            new StreamConfig(_options.Stream, [_options.Subject, _options.RejectedSubject])
            {
                Storage = StreamConfigStorage.File,
                MaxAge = TimeSpan.FromDays(7)
            }, ct);

        return await _context.CreateOrUpdateConsumerAsync(_options.Stream,
            new ConsumerConfig(_options.Consumer)
            {
                DurableName = _options.Consumer,
                FilterSubject = _options.Subject,
                AckPolicy = ConsumerConfigAckPolicy.Explicit,
                AckWait = TimeSpan.FromMinutes(1)
            }, ct);
    }

    /// <summary>
    /// Подтверждает сообщение после сохранения или передачи в тему отказов.
    /// </summary>
    /// <param name="message">Сообщение с данными одной записи.</param>
    /// <param name="ct">Токен остановки сервера.</param>
    private async Task ProcessAsync(INatsJSMsg<byte[]> message, CancellationToken ct)
    {
        var sequence = message.Metadata!.Value.Sequence.Stream;
        var attempt = message.Metadata.Value.NumDelivered;
        var payload = message.Data ?? [];

        try
        {
            var dto = JsonSerializer.Deserialize<CreateUpdateAppointmentDto>(
                payload, JsonSerializerOptions.Web) ?? throw new JsonException("Пустой контракт.");

            Validator.ValidateObject(dto, new ValidationContext(dto), validateAllProperties: true);

            await using var scope = scopes.CreateAsyncScope();
            var service = scope.ServiceProvider.GetRequiredService<IAppointmentService>();
            var saved = await service.CreateAsync(dto, ct);
            logger.LogInformation("Сообщение {Sequence} сохранено как запись {Id}", sequence, saved.Id);
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            if (ex is not (JsonException or ValidationException or ConflictException) &&
                attempt < (ulong)_options.MaxAttempts)
            {
                logger.LogWarning(ex, "Не удалось сохранить сообщение {Sequence}, попытка {Attempt}",
                    sequence, attempt);
                await message.NakAsync(new AckOpts
                {
                    NakDelay = TimeSpan.FromSeconds(_options.RetrySeconds)
                }, ct);
                return;
            }

            logger.LogWarning(ex, "Сообщение {Sequence} отклонено", sequence);
            var ack = await _context.PublishAsync(_options.RejectedSubject, payload,
                opts: new NatsJSPubOpts { MsgId = $"rejected-{sequence}" }, cancellationToken: ct);
            ack.EnsureSuccess();
        }

        await message.AckAsync(cancellationToken: ct);
    }
}
