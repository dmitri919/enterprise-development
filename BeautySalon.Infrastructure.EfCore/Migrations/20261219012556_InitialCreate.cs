using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BeautySalon.Infrastructure.EfCore.Migrations;

/// <inheritdoc />
public partial class InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterDatabase()
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "clients",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                loyalty_points = table.Column<int>(type: "int", nullable: false),
                full_name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                gender = table.Column<int>(type: "int", nullable: false),
                birth_date = table.Column<DateOnly>(type: "date", nullable: false),
                phone_number = table.Column<string>(type: "varchar(12)", maxLength: 12, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_clients", x => x.id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "masters",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                passport_number = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false, collation: "utf8mb4_0900_as_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                experience_years = table.Column<int>(type: "int", nullable: false),
                full_name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                gender = table.Column<int>(type: "int", nullable: false),
                birth_date = table.Column<DateOnly>(type: "date", nullable: false),
                phone_number = table.Column<string>(type: "varchar(12)", maxLength: 12, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_masters", x => x.id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "services",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                category = table.Column<int>(type: "int", nullable: false),
                price = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                duration = table.Column<TimeSpan>(type: "time(6)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_services", x => x.id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "specializations",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_0900_as_ci")
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_specializations", x => x.id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "appointments",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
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
            .Annotation("MySql:CharSet", "utf8mb4");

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
            .Annotation("MySql:CharSet", "utf8mb4");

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
