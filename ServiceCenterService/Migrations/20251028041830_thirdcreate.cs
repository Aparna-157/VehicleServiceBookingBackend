using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceCenterService.Migrations
{
    /// <inheritdoc />
    public partial class thirdcreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MechanicServiceTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MechanicId = table.Column<int>(type: "int", nullable: false),
                    ServiceTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MechanicServiceTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MechanicServiceTypes_Mechanics_MechanicId",
                        column: x => x.MechanicId,
                        principalTable: "Mechanics",
                        principalColumn: "MechanicId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MechanicServiceTypes_ServiceTypes_ServiceTypeId",
                        column: x => x.ServiceTypeId,
                        principalTable: "ServiceTypes",
                        principalColumn: "ServiceTypeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Mechanics_ServiceCenterId",
                table: "Mechanics",
                column: "ServiceCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_MechanicServiceTypes_MechanicId",
                table: "MechanicServiceTypes",
                column: "MechanicId");

            migrationBuilder.CreateIndex(
                name: "IX_MechanicServiceTypes_ServiceTypeId",
                table: "MechanicServiceTypes",
                column: "ServiceTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Mechanics_ServiceCenters_ServiceCenterId",
                table: "Mechanics",
                column: "ServiceCenterId",
                principalTable: "ServiceCenters",
                principalColumn: "ServiceCenterId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Mechanics_ServiceCenters_ServiceCenterId",
                table: "Mechanics");

            migrationBuilder.DropTable(
                name: "MechanicServiceTypes");

            migrationBuilder.DropIndex(
                name: "IX_Mechanics_ServiceCenterId",
                table: "Mechanics");
        }
    }
}
