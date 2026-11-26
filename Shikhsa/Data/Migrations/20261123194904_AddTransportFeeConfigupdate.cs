using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shikhsa.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTransportFeeConfigupdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TransportFeeDetail_TransportFeeConfig_TransportFeeConfigConfigId",
                table: "TransportFeeDetail");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TransportFeeDetail",
                table: "TransportFeeDetail");

            migrationBuilder.DropIndex(
                name: "IX_TransportFeeDetail_TransportFeeConfigConfigId",
                table: "TransportFeeDetail");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TransportFeeConfig",
                table: "TransportFeeConfig");

            migrationBuilder.DropColumn(
                name: "TransportFeeConfigConfigId",
                table: "TransportFeeDetail");

            migrationBuilder.DropColumn(
                name: "FeeBasis",
                table: "TransportFeeConfig");

            migrationBuilder.DropColumn(
                name: "FromMonth",
                table: "TransportFeeConfig");

            migrationBuilder.DropColumn(
                name: "ToMonth",
                table: "TransportFeeConfig");

            migrationBuilder.DropColumn(
                name: "VehicleName",
                table: "TransportFeeConfig");

            migrationBuilder.RenameTable(
                name: "TransportFeeDetail",
                newName: "TransportFeeConfigDetails");

            migrationBuilder.RenameTable(
                name: "TransportFeeConfig",
                newName: "TransportFeeConfigs");

            migrationBuilder.RenameColumn(
                name: "VehicleId",
                table: "TransportFeeConfigs",
                newName: "PricingModeId");

            migrationBuilder.RenameColumn(
                name: "OptionId",
                table: "TransportFeeConfigs",
                newName: "FeeBasisId");

            migrationBuilder.RenameColumn(
                name: "MaxFee",
                table: "TransportFeeConfigs",
                newName: "TwoWayAdditionalAmount");

            migrationBuilder.RenameColumn(
                name: "ConfigId",
                table: "TransportFeeConfigs",
                newName: "Id");

            migrationBuilder.AlterColumn<decimal>(
                name: "PerKmRate",
                table: "TransportFeeConfigs",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldPrecision: 18,
                oldScale: 2,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FeeTypeId",
                table: "TransportFeeConfigs",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BillingFrequencyId",
                table: "TransportFeeConfigs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CalculationRuleId",
                table: "TransportFeeConfigs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DirectionId",
                table: "TransportFeeConfigs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "EffectiveFrom",
                table: "TransportFeeConfigs",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<DateOnly>(
                name: "EffectiveTo",
                table: "TransportFeeConfigs",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<decimal>(
                name: "FixedAmount",
                table: "TransportFeeConfigs",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MaximumFee",
                table: "TransportFeeConfigs",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MinimumFee",
                table: "TransportFeeConfigs",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PerTripRate",
                table: "TransportFeeConfigs",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TwoWayMultiplier",
                table: "TransportFeeConfigs",
                type: "decimal(10,4)",
                precision: 10,
                scale: 4,
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_TransportFeeConfigDetails",
                table: "TransportFeeConfigDetails",
                column: "DetailId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TransportFeeConfigs",
                table: "TransportFeeConfigs",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "StudentTransportAssignmentHistory",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssignmentId = table.Column<int>(type: "int", nullable: false),
                    StudentId = table.Column<long>(type: "bigint", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    OldValuesJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NewValuesJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChangedBy = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentTransportAssignmentHistory", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StudentTransportAssignments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<long>(type: "bigint", nullable: false),
                    AcademicYearId = table.Column<int>(type: "int", nullable: false),
                    AssignmentModeId = table.Column<int>(type: "int", nullable: false),
                    RouteId = table.Column<int>(type: "int", nullable: true),
                    PickupStopId = table.Column<int>(type: "int", nullable: true),
                    DropStopId = table.Column<int>(type: "int", nullable: true),
                    ZoneId = table.Column<int>(type: "int", nullable: true),
                    VehicleId = table.Column<int>(type: "int", nullable: true),
                    DirectionId = table.Column<int>(type: "int", nullable: false),
                    EffectiveFrom = table.Column<DateOnly>(type: "date", nullable: false),
                    EffectiveTo = table.Column<DateOnly>(type: "date", nullable: true),
                    FeeConfigId = table.Column<int>(type: "int", nullable: true),
                    AgreedFee = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AddedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AddedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentTransportAssignments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TransportBillingPeriods",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AcademicYearId = table.Column<int>(type: "int", nullable: false),
                    BillingFrequencyId = table.Column<int>(type: "int", nullable: false),
                    PeriodName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    DueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    IsLocked = table.Column<bool>(type: "bit", nullable: false),
                    AddedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AddedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransportBillingPeriods", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TransportDrivers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DriverName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    MobileNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    LicenceNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    LicenceExpiryDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AddedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AddedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransportDrivers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TransportFeeAdjustments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DemandId = table.Column<int>(type: "int", nullable: false),
                    AdjustmentTypeId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false),
                    ApprovedBy = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    ApprovedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AddedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AddedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransportFeeAdjustments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TransportFeeDemands",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<long>(type: "bigint", nullable: false),
                    AcademicYearId = table.Column<int>(type: "int", nullable: false),
                    AssignmentId = table.Column<int>(type: "int", nullable: false),
                    BillingPeriodId = table.Column<int>(type: "int", nullable: false),
                    FeeConfigId = table.Column<int>(type: "int", nullable: false),
                    GrossAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DiscountAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    AdjustmentAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    NetAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PaidAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CalculationReference = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AddedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AddedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransportFeeDemands", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TransportFeeLedger",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<long>(type: "bigint", nullable: false),
                    DemandId = table.Column<int>(type: "int", nullable: true),
                    TransactionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TransactionType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Debit = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Credit = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Reference = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransportFeeLedger", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TransportFeeSlabs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FeeConfigId = table.Column<int>(type: "int", nullable: false),
                    MinKm = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    MaxKm = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Fee = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransportFeeSlabs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransportFeeSlabs_TransportFeeConfigs_FeeConfigId",
                        column: x => x.FeeConfigId,
                        principalTable: "TransportFeeConfigs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TransportRoutes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RouteCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    RouteName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    StartingPoint = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    EndingPoint = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    TotalDistanceKm = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: true),
                    EstimatedMinutes = table.Column<int>(type: "int", nullable: true),
                    AddedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AddedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransportRoutes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TransportStops",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StopCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    StopName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Latitude = table.Column<decimal>(type: "decimal(10,7)", precision: 10, scale: 7, nullable: true),
                    Longitude = table.Column<decimal>(type: "decimal(10,7)", precision: 10, scale: 7, nullable: true),
                    AddedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AddedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransportStops", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TransportVehicleAssignments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VehicleId = table.Column<int>(type: "int", nullable: false),
                    DriverId = table.Column<int>(type: "int", nullable: true),
                    RouteId = table.Column<int>(type: "int", nullable: true),
                    EffectiveFrom = table.Column<DateOnly>(type: "date", nullable: false),
                    EffectiveTo = table.Column<DateOnly>(type: "date", nullable: true),
                    ShiftName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AddedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AddedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransportVehicleAssignments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TransportVehicles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VehicleNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    VehicleName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    VehicleTypeId = table.Column<int>(type: "int", nullable: true),
                    SeatingCapacity = table.Column<int>(type: "int", nullable: false),
                    RegistrationNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    InsuranceExpiryDate = table.Column<DateOnly>(type: "date", nullable: true),
                    FitnessExpiryDate = table.Column<DateOnly>(type: "date", nullable: true),
                    PermitExpiryDate = table.Column<DateOnly>(type: "date", nullable: true),
                    PollutionExpiryDate = table.Column<DateOnly>(type: "date", nullable: true),
                    AddedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AddedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransportVehicles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TransportZones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ZoneCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ZoneName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    AddedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AddedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransportZones", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TransportRouteStops",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RouteId = table.Column<int>(type: "int", nullable: false),
                    StopId = table.Column<int>(type: "int", nullable: false),
                    SequenceNo = table.Column<int>(type: "int", nullable: false),
                    DistanceFromPreviousKm = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: true),
                    PickupTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    DropTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    IsPickupAllowed = table.Column<bool>(type: "bit", nullable: false),
                    IsDropAllowed = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransportRouteStops", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransportRouteStops_TransportRoutes_RouteId",
                        column: x => x.RouteId,
                        principalTable: "TransportRoutes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TransportRouteStops_TransportStops_StopId",
                        column: x => x.StopId,
                        principalTable: "TransportStops",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TransportZoneStops",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ZoneId = table.Column<int>(type: "int", nullable: false),
                    StopId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransportZoneStops", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransportZoneStops_TransportStops_StopId",
                        column: x => x.StopId,
                        principalTable: "TransportStops",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TransportZoneStops_TransportZones_ZoneId",
                        column: x => x.ZoneId,
                        principalTable: "TransportZones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TransportFeeConfigs_AcademicYearId_FeeTypeId_EffectiveFrom_EffectiveTo",
                table: "TransportFeeConfigs",
                columns: new[] { "AcademicYearId", "FeeTypeId", "EffectiveFrom", "EffectiveTo" });

            migrationBuilder.CreateIndex(
                name: "IX_StudentTransportAssignments_StudentId_AcademicYearId_EffectiveFrom_EffectiveTo",
                table: "StudentTransportAssignments",
                columns: new[] { "StudentId", "AcademicYearId", "EffectiveFrom", "EffectiveTo" });

            migrationBuilder.CreateIndex(
                name: "IX_TransportBillingPeriods_AcademicYearId_StartDate_EndDate",
                table: "TransportBillingPeriods",
                columns: new[] { "AcademicYearId", "StartDate", "EndDate" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TransportFeeDemands_StudentId_AssignmentId_BillingPeriodId",
                table: "TransportFeeDemands",
                columns: new[] { "StudentId", "AssignmentId", "BillingPeriodId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TransportFeeLedger_StudentId_TransactionDate",
                table: "TransportFeeLedger",
                columns: new[] { "StudentId", "TransactionDate" });

            migrationBuilder.CreateIndex(
                name: "IX_TransportFeeSlabs_FeeConfigId_MinKm_MaxKm",
                table: "TransportFeeSlabs",
                columns: new[] { "FeeConfigId", "MinKm", "MaxKm" });

            migrationBuilder.CreateIndex(
                name: "IX_TransportRoutes_RouteCode",
                table: "TransportRoutes",
                column: "RouteCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TransportRouteStops_RouteId_SequenceNo",
                table: "TransportRouteStops",
                columns: new[] { "RouteId", "SequenceNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TransportRouteStops_RouteId_StopId",
                table: "TransportRouteStops",
                columns: new[] { "RouteId", "StopId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TransportRouteStops_StopId",
                table: "TransportRouteStops",
                column: "StopId");

            migrationBuilder.CreateIndex(
                name: "IX_TransportStops_StopCode",
                table: "TransportStops",
                column: "StopCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TransportVehicleAssignments_VehicleId_EffectiveFrom",
                table: "TransportVehicleAssignments",
                columns: new[] { "VehicleId", "EffectiveFrom" });

            migrationBuilder.CreateIndex(
                name: "IX_TransportVehicles_VehicleNumber",
                table: "TransportVehicles",
                column: "VehicleNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TransportZones_ZoneCode",
                table: "TransportZones",
                column: "ZoneCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TransportZoneStops_StopId",
                table: "TransportZoneStops",
                column: "StopId");

            migrationBuilder.CreateIndex(
                name: "IX_TransportZoneStops_ZoneId_StopId",
                table: "TransportZoneStops",
                columns: new[] { "ZoneId", "StopId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StudentTransportAssignmentHistory");

            migrationBuilder.DropTable(
                name: "StudentTransportAssignments");

            migrationBuilder.DropTable(
                name: "TransportBillingPeriods");

            migrationBuilder.DropTable(
                name: "TransportDrivers");

            migrationBuilder.DropTable(
                name: "TransportFeeAdjustments");

            migrationBuilder.DropTable(
                name: "TransportFeeDemands");

            migrationBuilder.DropTable(
                name: "TransportFeeLedger");

            migrationBuilder.DropTable(
                name: "TransportFeeSlabs");

            migrationBuilder.DropTable(
                name: "TransportRouteStops");

            migrationBuilder.DropTable(
                name: "TransportVehicleAssignments");

            migrationBuilder.DropTable(
                name: "TransportVehicles");

            migrationBuilder.DropTable(
                name: "TransportZoneStops");

            migrationBuilder.DropTable(
                name: "TransportRoutes");

            migrationBuilder.DropTable(
                name: "TransportStops");

            migrationBuilder.DropTable(
                name: "TransportZones");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TransportFeeConfigs",
                table: "TransportFeeConfigs");

            migrationBuilder.DropIndex(
                name: "IX_TransportFeeConfigs_AcademicYearId_FeeTypeId_EffectiveFrom_EffectiveTo",
                table: "TransportFeeConfigs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TransportFeeConfigDetails",
                table: "TransportFeeConfigDetails");

            migrationBuilder.DropColumn(
                name: "BillingFrequencyId",
                table: "TransportFeeConfigs");

            migrationBuilder.DropColumn(
                name: "CalculationRuleId",
                table: "TransportFeeConfigs");

            migrationBuilder.DropColumn(
                name: "DirectionId",
                table: "TransportFeeConfigs");

            migrationBuilder.DropColumn(
                name: "EffectiveFrom",
                table: "TransportFeeConfigs");

            migrationBuilder.DropColumn(
                name: "EffectiveTo",
                table: "TransportFeeConfigs");

            migrationBuilder.DropColumn(
                name: "FixedAmount",
                table: "TransportFeeConfigs");

            migrationBuilder.DropColumn(
                name: "MaximumFee",
                table: "TransportFeeConfigs");

            migrationBuilder.DropColumn(
                name: "MinimumFee",
                table: "TransportFeeConfigs");

            migrationBuilder.DropColumn(
                name: "PerTripRate",
                table: "TransportFeeConfigs");

            migrationBuilder.DropColumn(
                name: "TwoWayMultiplier",
                table: "TransportFeeConfigs");

            migrationBuilder.RenameTable(
                name: "TransportFeeConfigs",
                newName: "TransportFeeConfig");

            migrationBuilder.RenameTable(
                name: "TransportFeeConfigDetails",
                newName: "TransportFeeDetail");

            migrationBuilder.RenameColumn(
                name: "TwoWayAdditionalAmount",
                table: "TransportFeeConfig",
                newName: "MaxFee");

            migrationBuilder.RenameColumn(
                name: "PricingModeId",
                table: "TransportFeeConfig",
                newName: "VehicleId");

            migrationBuilder.RenameColumn(
                name: "FeeBasisId",
                table: "TransportFeeConfig",
                newName: "OptionId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "TransportFeeConfig",
                newName: "ConfigId");

            migrationBuilder.AlterColumn<decimal>(
                name: "PerKmRate",
                table: "TransportFeeConfig",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,4)",
                oldPrecision: 18,
                oldScale: 4,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FeeTypeId",
                table: "TransportFeeConfig",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<byte>(
                name: "FeeBasis",
                table: "TransportFeeConfig",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<byte>(
                name: "FromMonth",
                table: "TransportFeeConfig",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "ToMonth",
                table: "TransportFeeConfig",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VehicleName",
                table: "TransportFeeConfig",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "TransportFeeConfigConfigId",
                table: "TransportFeeDetail",
                type: "int",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_TransportFeeConfig",
                table: "TransportFeeConfig",
                column: "ConfigId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TransportFeeDetail",
                table: "TransportFeeDetail",
                column: "DetailId");

            migrationBuilder.CreateIndex(
                name: "IX_TransportFeeDetail_TransportFeeConfigConfigId",
                table: "TransportFeeDetail",
                column: "TransportFeeConfigConfigId");

            migrationBuilder.AddForeignKey(
                name: "FK_TransportFeeDetail_TransportFeeConfig_TransportFeeConfigConfigId",
                table: "TransportFeeDetail",
                column: "TransportFeeConfigConfigId",
                principalTable: "TransportFeeConfig",
                principalColumn: "ConfigId");
        }
    }
}
