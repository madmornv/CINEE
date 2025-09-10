using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CINEE.Migrations
{
    /// <inheritdoc />
    public partial class AddUserToCalificacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Calificaciones",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Calificaciones_UserId",
                table: "Calificaciones",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Calificaciones_AspNetUsers_UserId",
                table: "Calificaciones",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Calificaciones_AspNetUsers_UserId",
                table: "Calificaciones");

            migrationBuilder.DropIndex(
                name: "IX_Calificaciones_UserId",
                table: "Calificaciones");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Calificaciones");
        }
    }
}
