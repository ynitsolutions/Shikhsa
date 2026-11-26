
using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shikhsa.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTransportVehicleMasterAndMapping : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Remove old assignment index
            migrationBuilder.DropIndex(
                name: "IX_StudentTransportAssignments_StudentId_AcademicYearId_EffectiveFrom_EffectiveTo",
                table: "StudentTransportAssignments");

            // Remove obsolete columns
            migrationBuilder.DropColumn(
                name: "PollutionExpiryDate",
                table: "TransportVehicles");

            migrationBuilder.DropColumn(
                name: "AgreedFee",
                table: "StudentTransportAssignments");

            migrationBuilder.DropColumn(
                name: "AssignmentModeId",
                table: "StudentTransportAssignments");

            migrationBuilder.DropColumn(
                name: "DirectionId",
                table: "StudentTransportAssignments");

            migrationBuilder.DropColumn(
                name: "DropStopId",
                table: "StudentTransportAssignments");

            migrationBuilder.DropColumn(
                name: "ZoneId",
                table: "StudentTransportAssignments");

            migrationBuilder.DropColumn(
                name: "PickupStopId",
                table: "StudentTransportAssignments");

            migrationBuilder.DropColumn(
                name: "Remarks",
                table: "StudentTransportAssignments");

            migrationBuilder.DropColumn(
                name: "RouteId",
                table: "StudentTransportAssignments");

            // Rename existing columns
            migrationBuilder.RenameColumn(
                name: "VehicleTypeId",
                table: "TransportVehicles",
                newName: "ManufacturingYear");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "TransportVehicles",
                newName: "VehicleId");

            migrationBuilder.RenameColumn(
                name: "FeeConfigId",
                table: "StudentTransportAssignments",
                newName: "TransportFeeConfigId");

            // Transport vehicle column modifications
            migrationBuilder.AlterColumn<string>(
                name: "VehicleName",
                table: "TransportVehicles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "SeatingCapacity",
                table: "TransportVehicles",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "RegistrationNumber",
                table: "TransportVehicles",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "PermitExpiryDate",
                table: "TransportVehicles",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "InsuranceExpiryDate",
                table: "TransportVehicles",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "FitnessExpiryDate",
                table: "TransportVehicles",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InsuranceNumber",
                table: "TransportVehicles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Make",
                table: "TransportVehicles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Model",
                table: "TransportVehicles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Remarks",
                table: "TransportVehicles",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VehicleType",
                table: "TransportVehicles",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            // Fee heading mapping
            migrationBuilder.AddColumn<long>(
                name: "FeeHeadingId",
                table: "TransportFeeConfigs",
                type: "bigint",
                nullable: true);

            // Student distance fields
            migrationBuilder.AddColumn<decimal>(
                name: "DistanceFromSchool",
                table: "Tbl_StudentsRegistrations",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DistanceFromSchool",
                table: "Tbl_Students",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            // VehicleId: nullable to required
            // No default value because the assignment table is empty.
            migrationBuilder.AlterColumn<int>(
                name: "VehicleId",
                table: "StudentTransportAssignments",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            // Create transport fee configuration vehicle mapping
            migrationBuilder.CreateTable(
                name: "TransportFeeConfigVehicles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),

                    TransportFeeConfigId = table.Column<int>(
                        type: "int",
                        nullable: false),

                    VehicleId = table.Column<int>(
                        type: "int",
                        nullable: false),

                    AddedDate = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: false),

                    UpdatedDate = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: true),

                    AddedBy = table.Column<string>(
                        type: "nvarchar(max)",
                        nullable: true),

                    UpdatedBy = table.Column<string>(
                        type: "nvarchar(max)",
                        nullable: true),

                    IsActive = table.Column<bool>(
                        type: "bit",
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_TransportFeeConfigVehicles",
                        x => x.Id);

                    table.ForeignKey(
                        name: "FK_TransportFeeConfigVehicles_TransportFeeConfigs_TransportFeeConfigId",
                        column: x => x.TransportFeeConfigId,
                        principalTable: "TransportFeeConfigs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);

                    table.ForeignKey(
                        name: "FK_TransportFeeConfigVehicles_TransportVehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalTable: "TransportVehicles",
                        principalColumn: "VehicleId",
                        onDelete: ReferentialAction.Restrict);
                });

            // Indexes
            migrationBuilder.CreateIndex(
                name: "IX_TransportFeeConfigs_FeeHeadingId",
                table: "TransportFeeConfigs",
                column: "FeeHeadingId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentTransportAssignments_AcademicYearId",
                table: "StudentTransportAssignments",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentTransportAssignments_StudentId",
                table: "StudentTransportAssignments",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentTransportAssignments_TransportFeeConfigId",
                table: "StudentTransportAssignments",
                column: "TransportFeeConfigId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentTransportAssignments_VehicleId",
                table: "StudentTransportAssignments",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_TransportFeeConfigVehicles_TransportFeeConfigId_VehicleId",
                table: "TransportFeeConfigVehicles",
                columns: new[]
                {
                    "TransportFeeConfigId",
                    "VehicleId"
                },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TransportFeeConfigVehicles_VehicleId",
                table: "TransportFeeConfigVehicles",
                column: "VehicleId");

            // Foreign keys
            migrationBuilder.AddForeignKey(
                name: "FK_StudentTransportAssignments_Batches_AcademicYearId",
                table: "StudentTransportAssignments",
                column: "AcademicYearId",
                principalTable: "Batches",
                principalColumn: "BatchId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentTransportAssignments_Tbl_Students_StudentId",
                table: "StudentTransportAssignments",
                column: "StudentId",
                principalTable: "Tbl_Students",
                principalColumn: "StudentId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentTransportAssignments_TransportFeeConfigs_TransportFeeConfigId",
                table: "StudentTransportAssignments",
                column: "TransportFeeConfigId",
                principalTable: "TransportFeeConfigs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentTransportAssignments_TransportVehicles_VehicleId",
                table: "StudentTransportAssignments",
                column: "VehicleId",
                principalTable: "TransportVehicles",
                principalColumn: "VehicleId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TransportFeeConfigs_FeeHeadings_FeeHeadingId",
                table: "TransportFeeConfigs",
                column: "FeeHeadingId",
                principalTable: "FeeHeadings",
                principalColumn: "FeeHeadingId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Remove foreign keys
            migrationBuilder.DropForeignKey(
                name: "FK_StudentTransportAssignments_Batches_AcademicYearId",
                table: "StudentTransportAssignments");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentTransportAssignments_Tbl_Students_StudentId",
                table: "StudentTransportAssignments");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentTransportAssignments_TransportFeeConfigs_TransportFeeConfigId",
                table: "StudentTransportAssignments");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentTransportAssignments_TransportVehicles_VehicleId",
                table: "StudentTransportAssignments");

            migrationBuilder.DropForeignKey(
                name: "FK_TransportFeeConfigs_FeeHeadings_FeeHeadingId",
                table: "TransportFeeConfigs");

            // Drop new table
            migrationBuilder.DropTable(
                name: "TransportFeeConfigVehicles");

            // Drop indexes
            migrationBuilder.DropIndex(
                name: "IX_TransportFeeConfigs_FeeHeadingId",
                table: "TransportFeeConfigs");

            migrationBuilder.DropIndex(
                name: "IX_StudentTransportAssignments_AcademicYearId",
                table: "StudentTransportAssignments");

            migrationBuilder.DropIndex(
                name: "IX_StudentTransportAssignments_StudentId",
                table: "StudentTransportAssignments");

            migrationBuilder.DropIndex(
                name: "IX_StudentTransportAssignments_TransportFeeConfigId",
                table: "StudentTransportAssignments");

            migrationBuilder.DropIndex(
                name: "IX_StudentTransportAssignments_VehicleId",
                table: "StudentTransportAssignments");

            // Remove added columns
            migrationBuilder.DropColumn(
                name: "InsuranceNumber",
                table: "TransportVehicles");

            migrationBuilder.DropColumn(
                name: "Make",
                table: "TransportVehicles");

            migrationBuilder.DropColumn(
                name: "Model",
                table: "TransportVehicles");

            migrationBuilder.DropColumn(
                name: "Remarks",
                table: "TransportVehicles");

            migrationBuilder.DropColumn(
                name: "VehicleType",
                table: "TransportVehicles");

            migrationBuilder.DropColumn(
                name: "FeeHeadingId",
                table: "TransportFeeConfigs");

            migrationBuilder.DropColumn(
                name: "DistanceFromSchool",
                table: "Tbl_StudentsRegistrations");

            migrationBuilder.DropColumn(
                name: "DistanceFromSchool",
                table: "Tbl_Students");

            // Restore VehicleId nullable
            migrationBuilder.AlterColumn<int>(
                name: "VehicleId",
                table: "StudentTransportAssignments",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            // Rename columns back
            migrationBuilder.RenameColumn(
                name: "ManufacturingYear",
                table: "TransportVehicles",
                newName: "VehicleTypeId");

            migrationBuilder.RenameColumn(
                name: "VehicleId",
                table: "TransportVehicles",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "TransportFeeConfigId",
                table: "StudentTransportAssignments",
                newName: "FeeConfigId");

            // Restore ZoneId
            migrationBuilder.AddColumn<int>(
                name: "ZoneId",
                table: "StudentTransportAssignments",
                type: "int",
                nullable: true);

            // Restore vehicle columns
            migrationBuilder.AlterColumn<string>(
                name: "VehicleName",
                table: "TransportVehicles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<int>(
                name: "SeatingCapacity",
                table: "TransportVehicles",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RegistrationNumber",
                table: "TransportVehicles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "PermitExpiryDate",
                table: "TransportVehicles",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "InsuranceExpiryDate",
                table: "TransportVehicles",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "FitnessExpiryDate",
                table: "TransportVehicles",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "PollutionExpiryDate",
                table: "TransportVehicles",
                type: "date",
                nullable: true);

            // Restore old assignment columns
            migrationBuilder.AddColumn<decimal>(
                name: "AgreedFee",
                table: "StudentTransportAssignments",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AssignmentModeId",
                table: "StudentTransportAssignments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DirectionId",
                table: "StudentTransportAssignments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DropStopId",
                table: "StudentTransportAssignments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PickupStopId",
                table: "StudentTransportAssignments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Remarks",
                table: "StudentTransportAssignments",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RouteId",
                table: "StudentTransportAssignments",
                type: "int",
                nullable: true);

            // Restore original index
            migrationBuilder.CreateIndex(
                name: "IX_StudentTransportAssignments_StudentId_AcademicYearId_EffectiveFrom_EffectiveTo",
                table: "StudentTransportAssignments",
                columns: new[]
                {
                    "StudentId",
                    "AcademicYearId",
                    "EffectiveFrom",
                    "EffectiveTo"
                });
        }
    }
}
