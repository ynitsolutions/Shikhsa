using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Shikhsa.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTransportFeeConfigMaster : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsCustom",
                table: "FeeFrequencies",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Months",
                table: "FeeFrequencies",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TransportCalculationRules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RequiresSlabs = table.Column<bool>(type: "bit", nullable: false),
                    RequiresPerKmRate = table.Column<bool>(type: "bit", nullable: false),
                    RequiresPerTripRate = table.Column<bool>(type: "bit", nullable: false),
                    RequiresFixedAmount = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    AddedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AddedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransportCalculationRules", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TransportFeeBases",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RequiresRoute = table.Column<bool>(type: "bit", nullable: false),
                    RequiresStop = table.Column<bool>(type: "bit", nullable: false),
                    RequiresDistance = table.Column<bool>(type: "bit", nullable: false),
                    RequiresZone = table.Column<bool>(type: "bit", nullable: false),
                    RequiresTrip = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    AddedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AddedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransportFeeBases", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "FeeFrequencies",
                keyColumn: "FrequencyId",
                keyValue: 1,
                columns: new[] { "IsCustom", "Months" },
                values: new object[] { false, 0 });

            migrationBuilder.UpdateData(
                table: "FeeFrequencies",
                keyColumn: "FrequencyId",
                keyValue: 2,
                columns: new[] { "IsCustom", "Months" },
                values: new object[] { false, 1 });

            migrationBuilder.UpdateData(
                table: "FeeFrequencies",
                keyColumn: "FrequencyId",
                keyValue: 3,
                columns: new[] { "IsCustom", "Months" },
                values: new object[] { false, 3 });

            migrationBuilder.UpdateData(
                table: "FeeFrequencies",
                keyColumn: "FrequencyId",
                keyValue: 4,
                columns: new[] { "IsCustom", "Months" },
                values: new object[] { false, 6 });

            migrationBuilder.UpdateData(
                table: "FeeFrequencies",
                keyColumn: "FrequencyId",
                keyValue: 5,
                columns: new[] { "IsCustom", "Months" },
                values: new object[] { false, 12 });

            migrationBuilder.InsertData(
                table: "TransportCalculationRules",
                columns: new[] { "Id", "AddedBy", "AddedDate", "Code", "Description", "IsActive", "Name", "RequiresFixedAmount", "RequiresPerKmRate", "RequiresPerTripRate", "RequiresSlabs", "SortOrder", "UpdatedBy", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "FIXED", null, true, "Fixed Amount", true, false, false, false, 1, null, null },
                    { 2, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "DISTANCE_SLAB", null, true, "Distance Slab", false, false, false, true, 2, null, null },
                    { 3, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "PER_KM", null, true, "Per KM", false, true, false, false, 3, null, null },
                    { 4, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "PER_TRIP", null, true, "Per Trip", false, false, true, false, 4, null, null },
                    { 5, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "ZONE", null, true, "Zone Based", false, false, false, false, 5, null, null },
                    { 6, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "ROUTE", null, true, "Route Based", false, false, false, false, 6, null, null },
                    { 7, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "STOP", null, true, "Stop Based", false, false, false, false, 7, null, null }
                });

            migrationBuilder.InsertData(
                table: "TransportFeeBases",
                columns: new[] { "Id", "AddedBy", "AddedDate", "Code", "Description", "IsActive", "Name", "RequiresDistance", "RequiresRoute", "RequiresStop", "RequiresTrip", "RequiresZone", "SortOrder", "UpdatedBy", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "ROUTE", null, true, "Route Based", false, true, false, false, false, 1, null, null },
                    { 2, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "STOP", null, true, "Stop Based", false, false, true, false, false, 2, null, null },
                    { 3, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "DISTANCE", null, true, "Distance Based", true, false, false, false, false, 3, null, null },
                    { 4, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "ZONE", null, true, "Zone Based", false, false, false, false, true, 4, null, null },
                    { 5, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "FIXED", null, true, "Fixed Fee", false, false, false, false, false, 5, null, null },
                    { 6, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "TRIP", null, true, "Trip Based", false, false, false, true, false, 6, null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TransportCalculationRules");

            migrationBuilder.DropTable(
                name: "TransportFeeBases");

            migrationBuilder.DropColumn(
                name: "IsCustom",
                table: "FeeFrequencies");

            migrationBuilder.DropColumn(
                name: "Months",
                table: "FeeFrequencies");
        }
    }
}
