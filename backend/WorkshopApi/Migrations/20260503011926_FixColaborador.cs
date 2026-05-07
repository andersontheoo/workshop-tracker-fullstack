using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WorkshopApi.Migrations
{
    /// <inheritdoc />
    public partial class FixColaborador : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Colaboradores_Colaboradores_ColaboradorId",
                table: "Colaboradores");

            migrationBuilder.DropIndex(
                name: "IX_Colaboradores_ColaboradorId",
                table: "Colaboradores");

            migrationBuilder.DropColumn(
                name: "ColaboradorId",
                table: "Colaboradores");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ColaboradorId",
                table: "Colaboradores",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Colaboradores_ColaboradorId",
                table: "Colaboradores",
                column: "ColaboradorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Colaboradores_Colaboradores_ColaboradorId",
                table: "Colaboradores",
                column: "ColaboradorId",
                principalTable: "Colaboradores",
                principalColumn: "Id");
        }
    }
}
