using BeautySalon.Contracts.Dtos;
using Microsoft.AspNetCore.Mvc;
using NATS.Client.Core;

namespace BeautySalon.Generator;

/// <summary>
/// Запускает генерацию записей по запросу пользователя.
/// </summary>
/// <param name="generator">Генератор записей.</param>
/// <param name="publisher">Отправитель сообщений JetStream.</param>
/// <param name="logger">Журнал отправки.</param>
[ApiController]
[Route("api/generator")]
public sealed class GeneratorController(
    AppointmentGenerator generator,
    AppointmentPublisher publisher,
    ILogger<GeneratorController> logger) : ControllerBase
{
    /// <summary>
    /// Возвращает записи, приём которых подтвердил брокер. Сохранение выполняется асинхронно.
    /// </summary>
    /// <param name="request">Размер серии, интервал и первая дата.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    [HttpPost]
    [ProducesResponseType(typeof(IReadOnlyList<CreateUpdateAppointmentDto>), StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Generate(GenerationRequest request, CancellationToken ct)
    {
        var items = generator.Generate(request.Count, request.FirstDate);
        var sent = 0;

        try
        {
            foreach (var item in items)
            {
                if (sent > 0 && sent % request.BatchSize == 0)
                    await Task.Delay(request.DelayMs, ct);

                await publisher.PublishAsync(item, ct);
                sent++;
            }
        }
        catch (Exception ex) when (!ct.IsCancellationRequested &&
            ex is NatsException or TimeoutException or OperationCanceledException)
        {
            logger.LogWarning(ex, "Брокер подтвердил {Sent} из {Count} записей", sent, items.Count);
            return Problem(statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "Не удалось подтвердить отправку всех записей.",
                detail: $"Подтверждено брокером — {sent} из {items.Count}.");
        }

        logger.LogInformation("JetStream подтвердил приём {Count} записей", sent);
        return Accepted(items);
    }
}
