using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class ExtractRolesAndStatuses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("roles_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "statuses",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("statuses_pkey", x => x.id);
                });

            migrationBuilder.InsertData(
                table: "roles",
                columns: new[] { "id", "code", "name" },
                values: new object[,]
                {
                    { 1, "Admin", "Администратор ресепшн" },
                    { 2, "Trainer", "Тренер" },
                    { 3, "Manager", "Управляющий клуба" }
                });

            migrationBuilder.InsertData(
                table: "statuses",
                columns: new[] { "id", "code", "name" },
                values: new object[,]
                {
                    { 1, "New", "Новая" },
                    { 2, "InProgress", "Подтверждена тренером" },
                    { 3, "Closed", "Проведена" },
                    { 4, "Cancelled", "Отменена" }
                });

            migrationBuilder.AddColumn<int>(
                name: "role_id",
                table: "users",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "status_id",
                table: "bookings",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.Sql(
                "UPDATE users SET role_id = r.id FROM roles AS r WHERE r.code = users.role;");

            migrationBuilder.Sql(
                "UPDATE bookings SET status_id = s.id FROM statuses AS s WHERE s.code = bookings.status;");

            migrationBuilder.DropCheckConstraint(
                name: "users_role_check",
                table: "users");

            migrationBuilder.DropIndex(
                name: "bookings_status_idx",
                table: "bookings");

            migrationBuilder.DropCheckConstraint(
                name: "bookings_status_check",
                table: "bookings");

            migrationBuilder.DropColumn(
                name: "role",
                table: "users");

            migrationBuilder.DropColumn(
                name: "status",
                table: "bookings");

            migrationBuilder.CreateIndex(
                name: "users_role_id_idx",
                table: "users",
                column: "role_id");

            migrationBuilder.CreateIndex(
                name: "bookings_status_id_idx",
                table: "bookings",
                column: "status_id");

            migrationBuilder.CreateIndex(
                name: "roles_code_key",
                table: "roles",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "statuses_code_key",
                table: "statuses",
                column: "code",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "bookings_status_id_fkey",
                table: "bookings",
                column: "status_id",
                principalTable: "statuses",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "users_role_id_fkey",
                table: "users",
                column: "role_id",
                principalTable: "roles",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "bookings_status_id_fkey",
                table: "bookings");

            migrationBuilder.DropForeignKey(
                name: "users_role_id_fkey",
                table: "users");

            migrationBuilder.DropTable(
                name: "roles");

            migrationBuilder.DropTable(
                name: "statuses");

            migrationBuilder.DropIndex(
                name: "users_role_id_idx",
                table: "users");

            migrationBuilder.DropIndex(
                name: "bookings_status_id_idx",
                table: "bookings");

            migrationBuilder.DropColumn(
                name: "role_id",
                table: "users");

            migrationBuilder.DropColumn(
                name: "status_id",
                table: "bookings");

            migrationBuilder.AddColumn<string>(
                name: "role",
                table: "users",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "status",
                table: "bookings",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "New");

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 1,
                column: "role",
                value: "Admin");

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 2,
                column: "role",
                value: "Trainer");

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 3,
                column: "role",
                value: "Trainer");

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 4,
                column: "role",
                value: "Manager");

            migrationBuilder.AddCheckConstraint(
                name: "users_role_check",
                table: "users",
                sql: "role IN ('Admin', 'Trainer', 'Manager')");

            migrationBuilder.CreateIndex(
                name: "bookings_status_idx",
                table: "bookings",
                column: "status");

            migrationBuilder.AddCheckConstraint(
                name: "bookings_status_check",
                table: "bookings",
                sql: "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
        }
    }
}
