using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Projeto_Final_API_Usuarios.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Nome = table.Column<string>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    SenhaHash = table.Column<string>(type: "TEXT", nullable: false),
                    Ativo = table.Column<bool>(type: "INTEGER", nullable: false),
                    CriadoEm = table.Column<string>(type: "TEXT", nullable: false),
                    AtualizadoEm = table.Column<string>(type: "TEXT", nullable: true),
                    Cargo = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "Id", "Ativo", "AtualizadoEm", "Cargo", "CriadoEm", "Email", "Nome", "SenhaHash" },
                values: new object[,]
                {
                    { new Guid("075568d8-2c99-400e-93e0-8bb23b2c0925"), true, null, "Pintor", "09-07-2026 16:45:00", "leonardo.davinci@monalisa.com", "Leonardo Da Vinci", "#Senha_12457845" },
                    { new Guid("57d11c73-d5a0-4b8d-a752-749cc82378cc"), true, null, "Cantor", "27-02-2026 11:14:00", "elvis.presley@naomorreu.com", "Elvis Presley", "#Senha_87654321" },
                    { new Guid("7c7590ae-6997-4e74-9d70-5f9a92271909"), true, null, "Escritor", "16-10-2025 15:30:00", "carlos.drumont@andrade.com", "Carlos Drumont", "#Senha_12345678" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Usuarios");
        }
    }
}
