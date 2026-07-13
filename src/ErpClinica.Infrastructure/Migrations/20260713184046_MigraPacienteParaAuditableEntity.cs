using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ErpClinica.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MigraPacienteParaAuditableEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAtUtc",
                table: "Pacientes",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "Pacientes",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModifiedAtUtc",
                table: "Pacientes",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastModifiedBy",
                table: "Pacientes",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "lancamentos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Descricao = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Valor = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    Tipo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    DataVencimento = table.Column<DateOnly>(type: "date", nullable: false),
                    DataPagamento = table.Column<DateOnly>(type: "date", nullable: true),
                    PacienteId = table.Column<Guid>(type: "uuid", nullable: true),
                    AgendamentoId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    LastModifiedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lancamentos", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_lancamentos_DataVencimento",
                table: "lancamentos",
                column: "DataVencimento");

            migrationBuilder.CreateIndex(
                name: "IX_lancamentos_PacienteId",
                table: "lancamentos",
                column: "PacienteId");

            migrationBuilder.CreateIndex(
                name: "IX_lancamentos_Status",
                table: "lancamentos",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "lancamentos");

            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                table: "Pacientes");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Pacientes");

            migrationBuilder.DropColumn(
                name: "LastModifiedAtUtc",
                table: "Pacientes");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "Pacientes");
        }
    }
}
