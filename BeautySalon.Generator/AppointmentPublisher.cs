using System.Text.Json;
using BeautySalon.Contracts.Dtos;
using Microsoft.Extensions.Options;
using NATS.Client.Core;
using NATS.Client.JetStream;
using NATS.Net;

namespace BeautySalon.Generator;

/// <summary>
/// Отправляет каждую запись отдельным сообщением с подтверждением JetStream.
/// </summary>
/// <param name="connection">Подключение к брокеру.</param>
/// <param name="options">Параметры потока и темы.</param>
public sealed class AppointmentPublisher(INatsConnection connection, IOptions<PublisherOptions> options)
{
    private readonly INatsJSContext _context = connection.CreateJetStreamContext();
    private readonly PublisherOptions _options = options.Value;

    /// <summary>
    /// Публикует запись с одним идентификатором на все попытки отправки.
    /// </summary>
    /// <param name="item">Данные для создания записи.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public async Task PublishAsync(CreateUpdateAppointmentDto item, CancellationToken ct)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(TimeSpan.FromSeconds(_options.TimeoutSeconds));

        var payload = JsonSerializer.SerializeToUtf8Bytes(item, JsonSerializerOptions.Web);
        var publishOptions = new NatsJSPubOpts
        {
            MsgId = Guid.NewGuid().ToString("N"),
            ExpectedStream = _options.Stream,
            RetryAttempts = 3,
            RetryWaitBetweenAttempts = TimeSpan.FromSeconds(1)
        };

        var ack = await _context.PublishAsync(_options.Subject, payload,
            opts: publishOptions, cancellationToken: timeout.Token);
        ack.EnsureSuccess();
    }
}
