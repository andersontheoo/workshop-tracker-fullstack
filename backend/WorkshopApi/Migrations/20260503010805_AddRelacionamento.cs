using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WorkshopApi.Migrations
{
    /// <inheritdoc />
    public partial class AddRelacionamento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ColaboradorId",
                table: "Colaboradores",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WorkshopId",
                table: "Colaboradores",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Colaboradores_ColaboradorId",
                table: "Colaboradores",
                column: "ColaboradorId");

            migrationBuilder.CreateIndex(
                name: "IX_Colaboradores_WorkshopId",
                table: "Colaboradores",
                column: "WorkshopId");

            migrationBuilder.AddForeignKey(
                name: "FK_Colaboradores_Colaboradores_ColaboradorId",
                table: "Colaboradores",
                column: "ColaboradorId",
                principalTable: "Colaboradores",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Colaboradores_Workshops_WorkshopId",
                table: "Colaboradores",
                column: "WorkshopId",
                principalTable: "Workshops",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Colaboradores_Colaboradores_ColaboradorId",
                table: "Colaboradores");

            migrationBuilder.DropForeignKey(
                name: "FK_Colaboradores_Workshops_WorkshopId",
                table: "Colaboradores");

            migrationBuilder.DropIndex(
                name: "IX_Colaboradores_ColaboradorId",
                table: "Colaboradores");

            migrationBuilder.DropIndex(
                name: "IX_Colaboradores_WorkshopId",
                table: "Colaboradores");

            migrationBuilder.DropColumn(
                name: "ColaboradorId",
                table: "Colaboradores");

            migrationBuilder.DropColumn(
                name: "WorkshopId",
                table: "Colaboradores");
        }
    }
}
