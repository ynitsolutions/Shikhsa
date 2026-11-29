using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shikhsa.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddStudentTransportAssignmentMultipleFees : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StudentTransportAssignmentFees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssignmentId = table.Column<int>(type: "int", nullable: false),
                    TransportFeeConfigId = table.Column<int>(type: "int", nullable: false),
                    AddedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AddedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentTransportAssignmentFees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentTransportAssignmentFees_StudentTransportAssignments_AssignmentId",
                        column: x => x.AssignmentId,
                        principalTable: "StudentTransportAssignments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentTransportAssignmentFees_TransportFeeConfigs_TransportFeeConfigId",
                        column: x => x.TransportFeeConfigId,
                        principalTable: "TransportFeeConfigs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StudentTransportAssignmentFees_AssignmentId_TransportFeeConfigId",
                table: "StudentTransportAssignmentFees",
                columns: new[] { "AssignmentId", "TransportFeeConfigId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentTransportAssignmentFees_TransportFeeConfigId",
                table: "StudentTransportAssignmentFees",
                column: "TransportFeeConfigId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StudentTransportAssignmentFees");
        }
    }
}
