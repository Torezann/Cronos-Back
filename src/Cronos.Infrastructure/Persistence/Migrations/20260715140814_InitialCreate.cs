using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cronos.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "metas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nome = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    descricao = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    data_meta = table.Column<DateOnly>(type: "date", nullable: true),
                    fixada = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_metas", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "materias",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    meta_id = table.Column<Guid>(type: "uuid", nullable: false),
                    nome = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    nome_curto = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    cor = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: false),
                    peso = table.Column<int>(type: "integer", nullable: false, defaultValue: 3),
                    questoes_respondidas = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_materias", x => x.id);
                    table.ForeignKey(
                        name: "FK_materias_metas_meta_id",
                        column: x => x.meta_id,
                        principalTable: "metas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "itens_cronograma",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    materia_id = table.Column<Guid>(type: "uuid", nullable: false),
                    dia_semana = table.Column<int>(type: "integer", nullable: false),
                    horario = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    duracao_minutos = table.Column<int>(type: "integer", nullable: false, defaultValue: 60),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_itens_cronograma", x => x.id);
                    table.ForeignKey(
                        name: "FK_itens_cronograma_materias_materia_id",
                        column: x => x.materia_id,
                        principalTable: "materias",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "sessoes_estudo",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    materia_id = table.Column<Guid>(type: "uuid", nullable: false),
                    data = table.Column<DateOnly>(type: "date", nullable: false),
                    data_original = table.Column<DateOnly>(type: "date", nullable: true),
                    horario = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    duracao_minutos = table.Column<int>(type: "integer", nullable: false, defaultValue: 60),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    observacao = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false, defaultValue: ""),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sessoes_estudo", x => x.id);
                    table.ForeignKey(
                        name: "FK_sessoes_estudo_materias_materia_id",
                        column: x => x.materia_id,
                        principalTable: "materias",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_itens_cronograma_materia_id",
                table: "itens_cronograma",
                column: "materia_id");

            migrationBuilder.CreateIndex(
                name: "IX_itens_cronograma_usuario_id",
                table: "itens_cronograma",
                column: "usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_materias_meta_id",
                table: "materias",
                column: "meta_id");

            migrationBuilder.CreateIndex(
                name: "IX_materias_usuario_id",
                table: "materias",
                column: "usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_metas_usuario_id",
                table: "metas",
                column: "usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_sessoes_estudo_materia_id",
                table: "sessoes_estudo",
                column: "materia_id");

            migrationBuilder.CreateIndex(
                name: "IX_sessoes_estudo_usuario_id",
                table: "sessoes_estudo",
                column: "usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_sessoes_estudo_usuario_id_data",
                table: "sessoes_estudo",
                columns: new[] { "usuario_id", "data" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "itens_cronograma");

            migrationBuilder.DropTable(
                name: "sessoes_estudo");

            migrationBuilder.DropTable(
                name: "materias");

            migrationBuilder.DropTable(
                name: "metas");
        }
    }
}
