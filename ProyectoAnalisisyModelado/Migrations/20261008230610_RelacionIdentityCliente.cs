using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyectoAnalisisyModelado.Migrations
{
    /// <inheritdoc />
    public partial class RelacionIdentityCliente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IdUsuario",
                table: "Clientes",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false);

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_IdUsuario",
                table: "Clientes",
                column: "IdUsuario",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Clientes_AspNetUsers_IdUsuario",
                table: "Clientes",
                column: "IdUsuario",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clientes_AspNetUsers_IdUsuario",
                table: "Clientes");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_IdUsuario",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "IdUsuario",
                table: "Clientes");
        }
    }
}
