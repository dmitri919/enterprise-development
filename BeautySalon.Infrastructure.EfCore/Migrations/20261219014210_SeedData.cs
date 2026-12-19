using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BeautySalon.Infrastructure.EfCore.Migrations;

/// <inheritdoc />
public partial class SeedData : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "clients",
            columns: new[] { "id", "birth_date", "full_name", "gender", "loyalty_points", "phone_number" },
            values: new object[,]
            {
                { 1, new DateOnly(1995, 5, 20), "Иванова Мария Сергеевна", 1, 10, "+79991110001" },
                { 2, new DateOnly(1988, 11, 2), "Петров Дмитрий Алексеевич", 0, 11, "+79991110002" },
                { 3, new DateOnly(2000, 1, 15), "Сидорова Анна Викторовна", 1, 12, "+79991110003" },
                { 4, new DateOnly(1975, 7, 30), "Кузнецов Сергей Павлович", 0, 13, "+79991110004" },
                { 5, new DateOnly(1992, 3, 11), "Морозова Елена Дмитриевна", 1, 14, "+79991110005" },
                { 6, new DateOnly(1985, 9, 25), "Волков Андрей Игоревич", 0, 15, "+79991110006" },
                { 7, new DateOnly(1998, 12, 5), "Новикова Ольга Николаевна", 1, 16, "+79991110007" },
                { 8, new DateOnly(1990, 6, 18), "Федоров Максим Юрьевич", 0, 17, "+79991110008" },
                { 9, new DateOnly(1983, 4, 27), "Захарова Ирина Александровна", 1, 18, "+79991110009" },
                { 10, new DateOnly(2001, 8, 9), "Белов Кирилл Романович", 0, 19, "+79991110010" }
            });

        migrationBuilder.InsertData(
            table: "masters",
            columns: new[] { "id", "birth_date", "experience_years", "full_name", "gender", "passport_number", "phone_number" },
            values: new object[,]
            {
                { 11, new DateOnly(1990, 3, 15), 8, "Петрова Анна Викторовна", 1, "1234 567890", "+79992220001" },
                { 12, new DateOnly(1982, 5, 4), 3, "Соколов Игорь Михайлович", 0, "1234 567891", "+79992220002" },
                { 13, new DateOnly(1978, 10, 20), 12, "Михайлова Татьяна Сергеевна", 1, "1234 567892", "+79992220003" },
                { 14, new DateOnly(1991, 2, 14), 5, "Козлов Дмитрий Андреевич", 0, "1234 567893", "+79992220004" },
                { 15, new DateOnly(1999, 6, 30), 1, "Лебедева Мария Ивановна", 1, "1234 567894", "+79992220005" },
                { 16, new DateOnly(1980, 12, 1), 7, "Орлов Алексей Петрович", 0, "1234 567895", "+79992220006" },
                { 17, new DateOnly(1994, 9, 17), 2, "Егорова Светлана Николаевна", 1, "1234 567896", "+79992220007" },
                { 18, new DateOnly(1976, 1, 25), 10, "Павлов Роман Дмитриевич", 0, "1234 567897", "+79992220008" },
                { 19, new DateOnly(1997, 11, 11), 4, "Семенова Дарья Александровна", 1, "1234 567898", "+79992220009" },
                { 20, new DateOnly(1987, 8, 8), 6, "Громов Виктор Сергеевич", 0, "1234 567899", "+79992220010" }
            });

        migrationBuilder.InsertData(
            table: "services",
            columns: new[] { "id", "category", "duration", "name", "price" },
            values: new object[,]
            {
                { 21, 1, new TimeSpan(0, 1, 0, 0, 0), "Маникюр классический", 1500m },
                { 22, 1, new TimeSpan(0, 1, 30, 0, 0), "Педикюр", 2000m },
                { 23, 0, new TimeSpan(0, 1, 30, 0, 0), "Женская стрижка", 2500m },
                { 24, 0, new TimeSpan(0, 1, 0, 0, 0), "Мужская стрижка", 1800m },
                { 25, 0, new TimeSpan(0, 3, 0, 0, 0), "Окрашивание волос", 5000m },
                { 26, 2, new TimeSpan(0, 1, 15, 0, 0), "Чистка лица", 3500m },
                { 27, 2, new TimeSpan(0, 0, 45, 0, 0), "Уходовая маска для лица", 2200m },
                { 28, 3, new TimeSpan(0, 1, 30, 0, 0), "Вечерний макияж", 4000m },
                { 29, 4, new TimeSpan(0, 1, 0, 0, 0), "Депиляция ног", 3000m },
                { 30, 6, new TimeSpan(0, 2, 0, 0, 0), "СПА-программа", 7000m }
            });

        migrationBuilder.InsertData(
            table: "specializations",
            columns: new[] { "id", "name" },
            values: new object[,]
            {
                { 1, "Мастер маникюра" },
                { 2, "Педикюр" },
                { 3, "Парикмахер" },
                { 4, "Косметолог" },
                { 5, "Уход за лицом" },
                { 6, "Барбер" },
                { 7, "Визажист" },
                { 8, "Массажист" },
                { 9, "СПА-специалист" },
                { 10, "Ногтевой сервис" },
                { 11, "Окрашивание волос" },
                { 12, "Эпиляция" },
                { 13, "Уход за телом" }
            });

        migrationBuilder.InsertData(
            table: "master_specializations",
            columns: new[] { "master_id", "specialization_id" },
            values: new object[,]
            {
                { 11, 1 },
                { 11, 2 },
                { 12, 3 },
                { 13, 4 },
                { 13, 5 },
                { 14, 3 },
                { 14, 6 },
                { 15, 7 },
                { 16, 8 },
                { 16, 9 },
                { 17, 10 },
                { 18, 3 },
                { 18, 11 },
                { 19, 12 },
                { 19, 13 },
                { 20, 8 },
                { 20, 9 }
            });

        var seedDate = new DateTime(2026, 12, 19);

        DateTime At(int daysAgo, int hour, int minute = 0) =>
            seedDate.AddDays(-daysAgo).AddHours(hour).AddMinutes(minute);

        migrationBuilder.InsertData(
            table: "appointments",
            columns: new[]
            {
        "id", "client_id", "master_id", "service_id",
        "start_date_time", "is_regular_client"
            },
            values: new object[,]
            {
        { 31, 1, 11, 21, At(0, 9), true },
        { 32, 2, 11, 22, At(0, 11, 30), false },
        { 33, 3, 11, 21, At(0, 13, 30), true },
        { 34, 4, 11, 23, At(0, 16), false },
        { 35, 1, 12, 21, At(1, 10), true },
        { 36, 2, 13, 22, At(1, 12), false },
        { 37, 3, 14, 23, At(2, 14), true },
        { 38, 4, 15, 21, At(2, 9, 30), false },
        { 39, 5, 16, 22, At(3, 11), true },
        { 40, 6, 17, 24, At(3, 13), false },
        { 41, 7, 18, 24, At(4, 15), true },
        { 42, 8, 19, 25, At(5, 10), false },
        { 43, 8, 20, 26, At(10, 12), true },
        { 44, 9, 12, 25, At(12, 9), false }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        for (var id = 31; id <= 44; id++)
        {
            migrationBuilder.DeleteData(
                table: "appointments",
                keyColumn: "id",
                keyValue: id);
        }

        migrationBuilder.DeleteData(
            table: "clients",
            keyColumn: "id",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "clients",
            keyColumn: "id",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "clients",
            keyColumn: "id",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "clients",
            keyColumn: "id",
            keyValue: 4);

        migrationBuilder.DeleteData(
            table: "clients",
            keyColumn: "id",
            keyValue: 5);

        migrationBuilder.DeleteData(
            table: "clients",
            keyColumn: "id",
            keyValue: 6);

        migrationBuilder.DeleteData(
            table: "clients",
            keyColumn: "id",
            keyValue: 7);

        migrationBuilder.DeleteData(
            table: "clients",
            keyColumn: "id",
            keyValue: 8);

        migrationBuilder.DeleteData(
            table: "clients",
            keyColumn: "id",
            keyValue: 9);

        migrationBuilder.DeleteData(
            table: "clients",
            keyColumn: "id",
            keyValue: 10);

        migrationBuilder.DeleteData(
            table: "master_specializations",
            keyColumns: new[] { "master_id", "specialization_id" },
            keyValues: new object[] { 11, 1 });

        migrationBuilder.DeleteData(
            table: "master_specializations",
            keyColumns: new[] { "master_id", "specialization_id" },
            keyValues: new object[] { 11, 2 });

        migrationBuilder.DeleteData(
            table: "master_specializations",
            keyColumns: new[] { "master_id", "specialization_id" },
            keyValues: new object[] { 12, 3 });

        migrationBuilder.DeleteData(
            table: "master_specializations",
            keyColumns: new[] { "master_id", "specialization_id" },
            keyValues: new object[] { 13, 4 });

        migrationBuilder.DeleteData(
            table: "master_specializations",
            keyColumns: new[] { "master_id", "specialization_id" },
            keyValues: new object[] { 13, 5 });

        migrationBuilder.DeleteData(
            table: "master_specializations",
            keyColumns: new[] { "master_id", "specialization_id" },
            keyValues: new object[] { 14, 3 });

        migrationBuilder.DeleteData(
            table: "master_specializations",
            keyColumns: new[] { "master_id", "specialization_id" },
            keyValues: new object[] { 14, 6 });

        migrationBuilder.DeleteData(
            table: "master_specializations",
            keyColumns: new[] { "master_id", "specialization_id" },
            keyValues: new object[] { 15, 7 });

        migrationBuilder.DeleteData(
            table: "master_specializations",
            keyColumns: new[] { "master_id", "specialization_id" },
            keyValues: new object[] { 16, 8 });

        migrationBuilder.DeleteData(
            table: "master_specializations",
            keyColumns: new[] { "master_id", "specialization_id" },
            keyValues: new object[] { 16, 9 });

        migrationBuilder.DeleteData(
            table: "master_specializations",
            keyColumns: new[] { "master_id", "specialization_id" },
            keyValues: new object[] { 17, 10 });

        migrationBuilder.DeleteData(
            table: "master_specializations",
            keyColumns: new[] { "master_id", "specialization_id" },
            keyValues: new object[] { 18, 3 });

        migrationBuilder.DeleteData(
            table: "master_specializations",
            keyColumns: new[] { "master_id", "specialization_id" },
            keyValues: new object[] { 18, 11 });

        migrationBuilder.DeleteData(
            table: "master_specializations",
            keyColumns: new[] { "master_id", "specialization_id" },
            keyValues: new object[] { 19, 12 });

        migrationBuilder.DeleteData(
            table: "master_specializations",
            keyColumns: new[] { "master_id", "specialization_id" },
            keyValues: new object[] { 19, 13 });

        migrationBuilder.DeleteData(
            table: "master_specializations",
            keyColumns: new[] { "master_id", "specialization_id" },
            keyValues: new object[] { 20, 8 });

        migrationBuilder.DeleteData(
            table: "master_specializations",
            keyColumns: new[] { "master_id", "specialization_id" },
            keyValues: new object[] { 20, 9 });

        migrationBuilder.DeleteData(
            table: "services",
            keyColumn: "id",
            keyValue: 21);

        migrationBuilder.DeleteData(
            table: "services",
            keyColumn: "id",
            keyValue: 22);

        migrationBuilder.DeleteData(
            table: "services",
            keyColumn: "id",
            keyValue: 23);

        migrationBuilder.DeleteData(
            table: "services",
            keyColumn: "id",
            keyValue: 24);

        migrationBuilder.DeleteData(
            table: "services",
            keyColumn: "id",
            keyValue: 25);

        migrationBuilder.DeleteData(
            table: "services",
            keyColumn: "id",
            keyValue: 26);

        migrationBuilder.DeleteData(
            table: "services",
            keyColumn: "id",
            keyValue: 27);

        migrationBuilder.DeleteData(
            table: "services",
            keyColumn: "id",
            keyValue: 28);

        migrationBuilder.DeleteData(
            table: "services",
            keyColumn: "id",
            keyValue: 29);

        migrationBuilder.DeleteData(
            table: "services",
            keyColumn: "id",
            keyValue: 30);

        migrationBuilder.DeleteData(
            table: "masters",
            keyColumn: "id",
            keyValue: 11);

        migrationBuilder.DeleteData(
            table: "masters",
            keyColumn: "id",
            keyValue: 12);

        migrationBuilder.DeleteData(
            table: "masters",
            keyColumn: "id",
            keyValue: 13);

        migrationBuilder.DeleteData(
            table: "masters",
            keyColumn: "id",
            keyValue: 14);

        migrationBuilder.DeleteData(
            table: "masters",
            keyColumn: "id",
            keyValue: 15);

        migrationBuilder.DeleteData(
            table: "masters",
            keyColumn: "id",
            keyValue: 16);

        migrationBuilder.DeleteData(
            table: "masters",
            keyColumn: "id",
            keyValue: 17);

        migrationBuilder.DeleteData(
            table: "masters",
            keyColumn: "id",
            keyValue: 18);

        migrationBuilder.DeleteData(
            table: "masters",
            keyColumn: "id",
            keyValue: 19);

        migrationBuilder.DeleteData(
            table: "masters",
            keyColumn: "id",
            keyValue: 20);

        migrationBuilder.DeleteData(
            table: "specializations",
            keyColumn: "id",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "specializations",
            keyColumn: "id",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "specializations",
            keyColumn: "id",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "specializations",
            keyColumn: "id",
            keyValue: 4);

        migrationBuilder.DeleteData(
            table: "specializations",
            keyColumn: "id",
            keyValue: 5);

        migrationBuilder.DeleteData(
            table: "specializations",
            keyColumn: "id",
            keyValue: 6);

        migrationBuilder.DeleteData(
            table: "specializations",
            keyColumn: "id",
            keyValue: 7);

        migrationBuilder.DeleteData(
            table: "specializations",
            keyColumn: "id",
            keyValue: 8);

        migrationBuilder.DeleteData(
            table: "specializations",
            keyColumn: "id",
            keyValue: 9);

        migrationBuilder.DeleteData(
            table: "specializations",
            keyColumn: "id",
            keyValue: 10);

        migrationBuilder.DeleteData(
            table: "specializations",
            keyColumn: "id",
            keyValue: 11);

        migrationBuilder.DeleteData(
            table: "specializations",
            keyColumn: "id",
            keyValue: 12);

        migrationBuilder.DeleteData(
            table: "specializations",
            keyColumn: "id",
            keyValue: 13);
    }
}
