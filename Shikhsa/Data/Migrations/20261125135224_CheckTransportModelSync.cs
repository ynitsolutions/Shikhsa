using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shikhsa.Data.Migrations
{
    /// <inheritdoc />
    public partial class CheckTransportModelSync : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_StudentTransportAssignments_StudentId",
                table: "StudentTransportAssignments");

            migrationBuilder.AlterColumn<int>(
                name: "AssignmentId",
                table: "TransportFeeDemands",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "StudentTransportAssignments",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<int>(
                name: "AssignmentId",
                table: "StudentTransportAssignmentHistory",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.CreateIndex(
                name: "IX_StudentTransportAssignments_StudentId_AcademicYearId_EffectiveFrom_EffectiveTo",
                table: "StudentTransportAssignments",
                columns: new[] { "StudentId", "AcademicYearId", "EffectiveFrom", "EffectiveTo" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_StudentTransportAssignments_StudentId_AcademicYearId_EffectiveFrom_EffectiveTo",
                table: "StudentTransportAssignments");

            migrationBuilder.AlterColumn<long>(
                name: "AssignmentId",
                table: "TransportFeeDemands",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "StudentTransportAssignments",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<long>(
                name: "AssignmentId",
                table: "StudentTransportAssignmentHistory",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_StudentTransportAssignments_StudentId",
                table: "StudentTransportAssignments",
                column: "StudentId");
        }
    }
}
