using BeautySalon.Domain.Data;
using BeautySalon.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeautySalon.Infrastructure.EfCore;

/// <summary>
/// Контекст базы данных салона красоты.
/// </summary>
/// <param name="options">Параметры подключения к базе данных.</param>
public sealed class BeautySalonDbContext(
    DbContextOptions<BeautySalonDbContext> options) : DbContext(options)
{
    /// <summary>
    /// Клиенты салона.
    /// </summary>
    public DbSet<Client> Clients => Set<Client>();

    /// <summary>
    /// Мастера салона.
    /// </summary>
    public DbSet<Master> Masters => Set<Master>();

    /// <summary>
    /// Специализации мастеров.
    /// </summary>
    public DbSet<Specialization> Specializations => Set<Specialization>();

    /// <summary>
    /// Услуги салона.
    /// </summary>
    public DbSet<Service> Services => Set<Service>();

    /// <summary>
    /// Записи клиентов на услуги.
    /// </summary>
    public DbSet<Appointment> Appointments => Set<Appointment>();

    /// <summary>
    /// Настраивает таблицы, связи и индексы базы данных.
    /// </summary>
    /// <param name="modelBuilder">Построитель модели EF Core.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasCharSet("utf8mb4");

        modelBuilder.Entity<Client>(entity =>
        {
            entity.ToTable("clients");

            ConfigurePerson(entity);

            entity.Property(c => c.LoyaltyPoints)
                .HasColumnName("loyalty_points");
        });

        modelBuilder.Entity<Master>(entity =>
        {
            entity.ToTable("masters");

            ConfigurePerson(entity);

            entity.Property(m => m.PassportNumber)
                .HasColumnName("passport_number")
                .HasMaxLength(20)
                .UseCollation("utf8mb4_0900_as_ci");

            entity.HasIndex(m => m.PassportNumber)
                .IsUnique();

            entity.Property(m => m.ExperienceYears)
                .HasColumnName("experience_years");

            entity.HasMany(m => m.Specializations)
                .WithMany()
                .UsingEntity<Dictionary<string, object>>(
                    "master_specializations",
                    right => right.HasOne<Specialization>()
                        .WithMany()
                        .HasForeignKey("specialization_id")
                        .OnDelete(DeleteBehavior.Cascade),
                    left => left.HasOne<Master>()
                        .WithMany()
                        .HasForeignKey("master_id")
                        .OnDelete(DeleteBehavior.Cascade),
                    join =>
                    {
                        join.HasKey("master_id", "specialization_id");

                        join.HasData(DataSeed.Masters.SelectMany(m =>
                            m.Specializations.Select(s => new
                            {
                                master_id = m.Id,
                                specialization_id = s.Id
                            })));
                    });
        });

        modelBuilder.Entity<Specialization>(entity =>
        {
            entity.ToTable("specializations");

            entity.Property(s => s.Id)
                .HasColumnName("id");

            entity.Property(s => s.Name)
                .HasColumnName("name")
                .HasMaxLength(100)
                .UseCollation("utf8mb4_0900_as_ci");

            entity.HasIndex(s => s.Name)
                .IsUnique();
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.ToTable("services");

            entity.Property(s => s.Id)
                .HasColumnName("id");

            entity.Property(s => s.Name)
                .HasColumnName("name")
                .HasMaxLength(100);

            entity.Property(s => s.Category)
                .HasColumnName("category");

            entity.Property(s => s.Price)
                .HasColumnName("price")
                .HasPrecision(10, 2);

            entity.Property(s => s.Duration)
                .HasColumnName("duration")
                .HasColumnType("time(6)");
        });

        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.ToTable("appointments");

            entity.Property(a => a.Id)
                .HasColumnName("id");

            entity.Property(a => a.ClientId)
                .HasColumnName("client_id");

            entity.Property(a => a.MasterId)
                .HasColumnName("master_id");

            entity.Property(a => a.ServiceId)
                .HasColumnName("service_id");

            entity.Property(a => a.StartDateTime)
                .HasColumnName("start_date_time");

            entity.Property(a => a.IsRegularClient)
                .HasColumnName("is_regular_client");

            entity.HasOne<Client>()
                .WithMany()
                .HasForeignKey(a => a.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<Master>()
                .WithMany()
                .HasForeignKey(a => a.MasterId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<Service>()
                .WithMany()
                .HasForeignKey(a => a.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(a => new { a.MasterId, a.StartDateTime })
                .IsUnique();
        });

        modelBuilder.Entity<Client>().HasData(DataSeed.Clients);
        modelBuilder.Entity<Service>().HasData(DataSeed.Services);
        modelBuilder.Entity<Specialization>().HasData(DataSeed.Specializations);

        modelBuilder.Entity<Master>().HasData(DataSeed.Masters.Select(m => new
        {
            m.Id,
            m.FullName,
            m.Gender,
            m.BirthDate,
            m.PhoneNumber,
            m.PassportNumber,
            m.ExperienceYears
        }));
    }

    /// <summary>
    /// Настраивает общие поля клиентов и мастеров.
    /// </summary>
    /// <param name="entity">Настройки таблицы клиента или мастера.</param>
    /// <typeparam name="T">Тип клиента или мастера.</typeparam>
    private static void ConfigurePerson<T>(EntityTypeBuilder<T> entity)
        where T : Person
    {
        entity.Property(p => p.Id)
            .HasColumnName("id");

        entity.Property(p => p.FullName)
            .HasColumnName("full_name")
            .HasMaxLength(150);

        entity.Property(p => p.Gender)
            .HasColumnName("gender");

        entity.Property(p => p.BirthDate)
            .HasColumnName("birth_date");

        entity.Property(p => p.PhoneNumber)
            .HasColumnName("phone_number")
            .HasMaxLength(12);
    }

    /// <summary>
    /// Складывает дату начала и продолжительность услуги в MySQL.
    /// </summary>
    /// <param name="start">Время начала приёма.</param>
    /// <param name="duration">Продолжительность услуги.</param>
    /// <returns>Время окончания приёма.</returns>
    [DbFunction("ADDTIME", IsBuiltIn = true)]
    public static DateTime AddTime(
        DateTime start,
        TimeSpan duration)
    {
        throw new NotSupportedException();
    }
}