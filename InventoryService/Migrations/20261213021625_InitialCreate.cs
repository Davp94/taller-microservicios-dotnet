using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace InventoryService.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "sucursales",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "varchar(100)", nullable: false),
                    direccion = table.Column<string>(type: "varchar(255)", nullable: false),
                    telefono = table.Column<string>(type: "varchar(20)", nullable: false),
                    ciudad = table.Column<string>(type: "varchar(100)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sucursales", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "almacenes",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    codigo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    descripcion = table.Column<string>(type: "text", nullable: true),
                    sucursal_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_almacenes", x => x.id);
                    table.ForeignKey(
                        name: "FK_almacenes_sucursales_sucursal_id",
                        column: x => x.sucursal_id,
                        principalTable: "sucursales",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "inventarios",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    cantidad_actual = table.Column<int>(type: "integer", nullable: false),
                    fecha_actualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    producto_id = table.Column<int>(type: "integer", nullable: false),
                    almacen_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_inventarios", x => x.id);
                    table.ForeignKey(
                        name: "FK_inventarios_almacenes_almacen_id",
                        column: x => x.almacen_id,
                        principalTable: "almacenes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "sucursales",
                columns: new[] { "id", "ciudad", "direccion", "nombre", "telefono" },
                values: new object[] { 1, "La Paz", "Calle Principal 123", "Sucursal Principal", "0000000000" });

            migrationBuilder.InsertData(
                table: "almacenes",
                columns: new[] { "id", "codigo", "descripcion", "nombre", "sucursal_id" },
                values: new object[] { 1, "ALM-001", "Almacen por defecto", "Almacen Principal", 1 });

            migrationBuilder.CreateIndex(
                name: "IX_almacenes_sucursal_id",
                table: "almacenes",
                column: "sucursal_id");

            migrationBuilder.CreateIndex(
                name: "IX_inventarios_almacen_id",
                table: "inventarios",
                column: "almacen_id");

            migrationBuilder.CreateIndex(
                name: "IX_inventarios_producto_id_almacen_id",
                table: "inventarios",
                columns: new[] { "producto_id", "almacen_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "inventarios");

            migrationBuilder.DropTable(
                name: "almacenes");

            migrationBuilder.DropTable(
                name: "sucursales");
        }
    }
}
