using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BeautySalon.Infrastructure.EfCore.MigrationsMySql10;

/// <inheritdoc />
public partial class InitialMySql10 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterDatabase()
            .Annotation("MySQL:Charset", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "clients",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                loyalty_points = table.Column<int>(type: "int", nullable: false),
                full_name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                gender = table.Column<int>(type: "int", nullable: false),
                birth_date = table.Column<DateOnly>(type: "date", nullable: false),
                phone_number = table.Column<string>(type: "varchar(12)", maxLength: 12, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_clients", x => x.id);
            })
            .Annotation("MySQL:Charset", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "masters",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                passport_number = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false, collation: "utf8mb4_0900_as_ci"),
                experience_years = table.Column<int>(type: "int", nullable: false),
                full_name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                gender = table.Column<int>(type: "int", nullable: false),
                birth_date = table.Column<DateOnly>(type: "date", nullable: false),
                phone_number = table.Column<string>(type: "varchar(12)", maxLength: 12, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_masters", x => x.id);
            })
            .Annotation("MySQL:Charset", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "services",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                category = table.Column<int>(type: "int", nullable: false),
                price = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                duration = table.Column<TimeSpan>(type: "time(6)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_services", x => x.id);
            })
            .Annotation("MySQL:Charset", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "specializations",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_0900_as_ci")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_specializations", x => x.id);
            })
            .Annotation("MySQL:Charset", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "appointments",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                client_id = table.Column<int>(type: "int", nullable: false),
                master_id = table.Column<int>(type: "int", nullable: false),
                service_id = table.Column<int>(type: "int", nullable: false),
                start_date_time = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                is_regular_client = table.Column<bool>(type: "tinyint(1)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_appointments", x => x.id);
                table.ForeignKey(
                    name: "FK_appointments_clients_client_id",
                    column: x => x.client_id,
                    principalTable: "clients",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_appointments_masters_master_id",
                    column: x => x.master_id,
                    principalTable: "masters",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_appointments_services_service_id",
                    column: x => x.service_id,
                    principalTable: "services",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySQL:Charset", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "master_specializations",
            columns: table => new
            {
                master_id = table.Column<int>(type: "int", nullable: false),
                specialization_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_master_specializations", x => new { x.master_id, x.specialization_id });
                table.ForeignKey(
                    name: "FK_master_specializations_masters_master_id",
                    column: x => x.master_id,
                    principalTable: "masters",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_master_specializations_specializations_specialization_id",
                    column: x => x.specialization_id,
                    principalTable: "specializations",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySQL:Charset", "utf8mb4");

        migrationBuilder.Sql("""
    ALTER TABLE masters
    MODIFY passport_number varchar(20)
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_0900_as_ci NOT NULL;
    """);

        migrationBuilder.Sql("""
    ALTER TABLE specializations
    MODIFY name varchar(100)
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_0900_as_ci NOT NULL;
    """);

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

        migrationBuilder.CreateIndex(
            name: "IX_appointments_client_id",
            table: "appointments",
            column: "client_id");

        migrationBuilder.CreateIndex(
            name: "IX_appointments_master_id_start_date_time",
            table: "appointments",
            columns: new[] { "master_id", "start_date_time" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_appointments_service_id",
            table: "appointments",
            column: "service_id");

        migrationBuilder.CreateIndex(
            name: "IX_master_specializations_specialization_id",
            table: "master_specializations",
            column: "specialization_id");

        migrationBuilder.CreateIndex(
            name: "IX_masters_passport_number",
            table: "masters",
            column: "passport_number",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_specializations_name",
            table: "specializations",
            column: "name",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "appointments");

        migrationBuilder.DropTable(
            name: "master_specializations");

        migrationBuilder.DropTable(
            name: "clients");

        migrationBuilder.DropTable(
            name: "services");

        migrationBuilder.DropTable(
            name: "masters");

        migrationBuilder.DropTable(
            name: "specializations");
    }
}
