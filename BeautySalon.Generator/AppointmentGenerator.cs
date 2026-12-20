using BeautySalon.Contracts.Dtos;
using Bogus;
using Microsoft.Extensions.Options;

namespace BeautySalon.Generator;

/// <summary>
/// Генерирует записи клиентов на услуги салона.
/// </summary>
/// <param name="options">Клиенты и доступные услуги мастеров.</param>
/// <param name="clock">Источник местного времени салона.</param>
public sealed class AppointmentGenerator(
    IOptions<GeneratorOptions> options,
    TimeProvider clock)
{
    private readonly Lock _gate = new();
    private DateOnly _nextDate;

    /// <summary>
    /// Создаёт по одной записи в день с началом сеанса с 09:00 до 16:00.
    /// </summary>
    /// <param name="count">Количество записей.</param>
    /// <param name="firstDate">Дата начала серии или null для автоматического выбора.</param>
    /// <returns>Записи в порядке возрастания даты.</returns>
    public IReadOnlyList<CreateUpdateAppointmentDto> Generate(
        int count, DateOnly? firstDate)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

        DateOnly start;
        lock (_gate)
        {
            var tomorrow = DateOnly.FromDateTime(clock.GetLocalNow().DateTime).AddDays(1);
            start = firstDate ?? (_nextDate > tomorrow ? _nextDate : tomorrow);

            if (firstDate is null)
                _nextDate = start.AddDays(count);
        }

        var settings = options.Value;
        var servicesByMaster = settings.Offers.ToLookup(
            offer => offer.MasterId,
            offer => offer.ServiceId);

        var faker = new Faker<CreateUpdateAppointmentDto>("ru")
            .RuleFor(a => a.ClientId, f => f.PickRandom(settings.ClientIds))
            .RuleFor(a => a.MasterId, f => f.PickRandom(settings.Offers).MasterId)
            .RuleFor(a => a.ServiceId, (f, a) =>
                f.PickRandom(servicesByMaster[a.MasterId]))
            .RuleFor(a => a.StartDateTime, f =>
            {
                var time = new TimeOnly(9, 0).AddMinutes(30 * f.Random.Int(0, 14));
                return start.AddDays(f.IndexFaker).ToDateTime(time);
            })
            .RuleFor(a => a.IsRegularClient, f => f.Random.Bool());

        return faker.Generate(count);
    }
}