using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WellMonitoringPractice.Migrations
{
    /// <inheritdoc />
    public partial class AccessAndPressureHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Recommendations_MeasurementId",
                table: "Recommendations");

            migrationBuilder.AddColumn<decimal>(
                name: "PressureLimit",
                table: "Measurements",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            // старые замеры получают предел из карточки скважины
            migrationBuilder.Sql("""
                UPDATE Measurements SET PressureLimit =
                    (SELECT MaxPressure FROM Wells WHERE Wells.Id = Measurements.WellId);
                """);

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Login = table.Column<string>(type: "TEXT", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: false),
                    Role = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Recommendations_MeasurementId",
                table: "Recommendations",
                column: "MeasurementId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Login",
                table: "Users",
                column: "Login",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Recommendations_MeasurementId",
                table: "Recommendations");

            migrationBuilder.DropColumn(
                name: "PressureLimit",
                table: "Measurements");

            migrationBuilder.CreateIndex(
                name: "IX_Recommendations_MeasurementId",
                table: "Recommendations",
                column: "MeasurementId");
        }
    }
}
