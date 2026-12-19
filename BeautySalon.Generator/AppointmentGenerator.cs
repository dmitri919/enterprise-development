using BeautySalon.Contracts.Dtos;
using Bogus;
using Microsoft.Extensions.Options;

namespace BeautySalon.Generator;

/// <summary>
/// Генерирует записи клиентов на разные дни по расписанию салона.
/// </summary>
/// <param name="options">Доступные клиенты и услуги мастеров.</param>
/// <param name="clock">Источник местного времени салона.</param>
public sealed class AppointmentGenerator(IOptions<GeneratorOptions> options, TimeProvider clock)
{
    private readonly Lock _gate = new();
    private DateOnly _nextDate;

    /// <summary>
    /// Выбирает по одной записи в день с началом сеанса между 9 и 16 часами.
    /// </summary>
    /// <param name="count">Количество записей.</param>
    /// <param name="firstDate">Первый день или ближайшая дата после предыдущей серии.</param>
    public IReadOnlyList<CreateUpdateAppointmentDto> Generate(int count, DateOnly? firstDate)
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

        var faker = new Faker("ru");
        var items = new List<CreateUpdateAppointmentDto>(count);
        for (var i = 0; i < count; i++)
        {
            var offer = faker.PickRandom(options.Value.Offers);
            var time = new TimeOnly(9, 0).AddMinutes(30 * faker.Random.Int(0, 14));
            items.Add(new CreateUpdateAppointmentDto
            {
                ClientId = faker.PickRandom(options.Value.ClientIds),
                MasterId = offer.MasterId,
                ServiceId = offer.ServiceId,
                StartDateTime = start.AddDays(i).ToDateTime(time),
                IsRegularClient = faker.Random.Bool()
            });
        }

        return items;
    }
}
