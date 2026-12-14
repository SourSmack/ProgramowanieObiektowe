using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hygrotherm.DAL.Migrations
{
    /// <inheritdoc />
    public partial class HamSampleComposition : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Measurements_ScanSessionId_Timestamp",
                table: "Measurements");

            migrationBuilder.CreateIndex(
                name: "IX_Measurements_ScanSessionId",
                table: "Measurements",
                column: "ScanSessionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Measurements_ScanSessionId",
                table: "Measurements");

            migrationBuilder.CreateIndex(
                name: "IX_Measurements_ScanSessionId_Timestamp",
                table: "Measurements",
                columns: new[] { "ScanSessionId", "Timestamp" });
        }
    }
}
