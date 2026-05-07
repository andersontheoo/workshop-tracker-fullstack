using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WorkshopApi.Migrations
{
    /// <inheritdoc />
    public partial class AddColaboradorWorkshop : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Colaboradores_Workshops_WorkshopId",
                table: "Colaboradores");

            migrationBuilder.DropIndex(
                name: "IX_Colaboradores_WorkshopId",
                table: "Colaboradores");

            migrationBuilder.DropColumn(
                name: "WorkshopId",
                table: "Colaboradores");

            migrationBuilder.CreateTable(
                name: "ColaboradorWorkshops",
                columns: table => new
                {
                    ColaboradorId = table.Column<int>(type: "int", nullable: false),
                    WorkshopId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ColaboradorWorkshops", x => new { x.WorkshopId, x.ColaboradorId });
                    table.ForeignKey(
                        name: "FK_ColaboradorWorkshops_Colaboradores_ColaboradorId",
                        column: x => x.ColaboradorId,
                        principalTable: "Colaboradores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ColaboradorWorkshops_Workshops_WorkshopId",
                        column: x => x.WorkshopId,
                        principalTable: "Workshops",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ColaboradorWorkshops_ColaboradorId",
                table: "ColaboradorWorkshops",
                column: "ColaboradorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ColaboradorWorkshops");

            migrationBuilder.AddColumn<int>(
                name: "WorkshopId",
                table: "Colaboradores",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Colaboradores_WorkshopId",
                table: "Colaboradores",
                column: "WorkshopId");

            migrationBuilder.AddForeignKey(
                name: "FK_Colaboradores_Workshops_WorkshopId",
                table: "Colaboradores",
                column: "WorkshopId",
                principalTable: "Workshops",
                principalColumn: "Id");
        }
    }
}
