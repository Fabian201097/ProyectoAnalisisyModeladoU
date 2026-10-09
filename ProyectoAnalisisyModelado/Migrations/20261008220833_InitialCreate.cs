using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyectoAnalisisyModelado.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clientes",
                columns: table => new
                {
                    idCliente = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nombreCliente = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    apellidosCliente = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    correoCliente = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    telefonoCliente = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    fechaNacimientoCliente = table.Column<DateTime>(type: "datetime2", nullable: true),
                    generoCliente = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    direccionCliente = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    cuentaActiva = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clientes", x => x.idCliente);
                });

            migrationBuilder.CreateTable(
                name: "EstadosMembresia",
                columns: table => new
                {
                    idEstadoMembresia = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nombreEstado = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadosMembresia", x => x.idEstadoMembresia);
                });

            migrationBuilder.CreateTable(
                name: "TiposMembresia",
                columns: table => new
                {
                    idTipoMembresia = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nombreMembresia = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    descripcionMembresia = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    precio = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposMembresia", x => x.idTipoMembresia);
                });

            migrationBuilder.CreateTable(
                name: "ClienteMembresia",
                columns: table => new
                {
                    idClienteMembresia = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    idCliente = table.Column<int>(type: "int", nullable: false),
                    idTipoMembresia = table.Column<int>(type: "int", nullable: false),
                    idEstadoMembresia = table.Column<int>(type: "int", nullable: false),
                    fechaInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    fechaVencimiento = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClienteMembresia", x => x.idClienteMembresia);
                    table.ForeignKey(
                        name: "FK_ClienteMembresia_Clientes_idCliente",
                        column: x => x.idCliente,
                        principalTable: "Clientes",
                        principalColumn: "idCliente",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClienteMembresia_EstadosMembresia_idEstadoMembresia",
                        column: x => x.idEstadoMembresia,
                        principalTable: "EstadosMembresia",
                        principalColumn: "idEstadoMembresia",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClienteMembresia_TiposMembresia_idTipoMembresia",
                        column: x => x.idTipoMembresia,
                        principalTable: "TiposMembresia",
                        principalColumn: "idTipoMembresia",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClienteMembresia_idCliente",
                table: "ClienteMembresia",
                column: "idCliente");

            migrationBuilder.CreateIndex(
                name: "IX_ClienteMembresia_idEstadoMembresia",
                table: "ClienteMembresia",
                column: "idEstadoMembresia");

            migrationBuilder.CreateIndex(
                name: "IX_ClienteMembresia_idTipoMembresia",
                table: "ClienteMembresia",
                column: "idTipoMembresia");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClienteMembresia");

            migrationBuilder.DropTable(
                name: "Clientes");

            migrationBuilder.DropTable(
                name: "EstadosMembresia");

            migrationBuilder.DropTable(
                name: "TiposMembresia");
        }
    }
}
