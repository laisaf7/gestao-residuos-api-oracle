using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcoCiclo.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence(
                name: "SEQ_COLETA");

            migrationBuilder.CreateSequence(
                name: "SEQ_COMERCIO");

            migrationBuilder.CreateSequence(
                name: "SEQ_DESCARTE");

            migrationBuilder.CreateSequence(
                name: "SEQ_ENTREGA_QR");

            migrationBuilder.CreateSequence(
                name: "SEQ_NOTIFICACAO");

            migrationBuilder.CreateSequence(
                name: "SEQ_PONTO_COLETA");

            migrationBuilder.CreateSequence(
                name: "SEQ_TIPO_RESIDUO");

            migrationBuilder.CreateSequence(
                name: "SEQ_TRANSACAO_MOEDA");

            migrationBuilder.CreateSequence(
                name: "SEQ_USUARIO");

            migrationBuilder.CreateTable(
                name: "COMERCIO",
                columns: table => new
                {
                    ID_COMERCIO = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValueSql: "SEQ_COMERCIO.NEXTVAL"),
                    NOME = table.Column<string>(type: "NVARCHAR2(120)", maxLength: 120, nullable: false),
                    CATEGORIA = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    DESCRICAO = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: true),
                    ENDERECO = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: true),
                    BAIRRO = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    SALDO_RECEBIDO = table.Column<decimal>(type: "DECIMAL(12,2)", precision: 12, scale: 2, nullable: false, defaultValueSql: "0"),
                    ATIVO = table.Column<string>(type: "CHAR(1)", nullable: false, defaultValueSql: "'S'")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_COMERCIO", x => x.ID_COMERCIO);
                    table.CheckConstraint("CK_COMERCIO_ATIVO", "ATIVO IN (''S'', ''N'')");
                });

            migrationBuilder.CreateTable(
                name: "TIPO_RESIDUO",
                columns: table => new
                {
                    ID_TIPO_RESIDUO = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValueSql: "SEQ_TIPO_RESIDUO.NEXTVAL"),
                    NOME = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    CATEGORIA = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    COR_IDENTIFICACAO = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: true),
                    DESTINACAO_CORRETA = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: false),
                    IMPACTO_AMBIENTAL = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    ATIVO = table.Column<string>(type: "CHAR(1)", nullable: false, defaultValueSql: "'S'"),
                    MOEDAS_POR_KG = table.Column<decimal>(type: "DECIMAL(8,2)", precision: 8, scale: 2, nullable: false, defaultValueSql: "1")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TIPO_RESIDUO", x => x.ID_TIPO_RESIDUO);
                    table.CheckConstraint("CK_TIPO_RESIDUO_ATIVO", "ATIVO IN (''S'', ''N'')");
                });

            migrationBuilder.CreateTable(
                name: "USUARIO",
                columns: table => new
                {
                    ID_USUARIO = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValueSql: "SEQ_USUARIO.NEXTVAL"),
                    USERNAME = table.Column<string>(type: "NVARCHAR2(60)", maxLength: 60, nullable: false),
                    PASSWORD = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: false),
                    ROLE = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: false),
                    ATIVO = table.Column<string>(type: "CHAR(1)", nullable: false, defaultValueSql: "'S'"),
                    SALDO_ECOMOEDAS = table.Column<decimal>(type: "DECIMAL(12,2)", precision: 12, scale: 2, nullable: false, defaultValueSql: "0")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_USUARIO", x => x.ID_USUARIO);
                    table.CheckConstraint("CK_USUARIO_ATIVO", "ATIVO IN (''S'', ''N'')");
                    table.CheckConstraint("CK_USUARIO_ROLE", "ROLE IN (''ADMIN'', ''USER'', ''ARTESAO'')");
                });

            migrationBuilder.CreateTable(
                name: "PONTO_COLETA",
                columns: table => new
                {
                    ID_PONTO_COLETA = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValueSql: "SEQ_PONTO_COLETA.NEXTVAL"),
                    ID_TIPO_RESIDUO = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    NOME = table.Column<string>(type: "NVARCHAR2(120)", maxLength: 120, nullable: false),
                    DESCRICAO = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: true),
                    ENDERECO = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: true),
                    BAIRRO = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    CIDADE = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    ESTADO = table.Column<string>(type: "NVARCHAR2(2)", maxLength: 2, nullable: true),
                    CEP = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: true),
                    LATITUDE = table.Column<decimal>(type: "DECIMAL(9,6)", precision: 9, scale: 6, nullable: true),
                    LONGITUDE = table.Column<decimal>(type: "DECIMAL(9,6)", precision: 9, scale: 6, nullable: true),
                    CAPACIDADE_KG = table.Column<decimal>(type: "DECIMAL(10,2)", precision: 10, scale: 2, nullable: false),
                    QUANTIDADE_ATUAL_KG = table.Column<decimal>(type: "DECIMAL(10,2)", precision: 10, scale: 2, nullable: false, defaultValueSql: "0"),
                    PERCENTUAL_OCUPACAO = table.Column<decimal>(type: "DECIMAL(6,2)", precision: 6, scale: 2, nullable: false, defaultValueSql: "0"),
                    LIMITE_ALERTA_PERCENTUAL = table.Column<decimal>(type: "DECIMAL(5,2)", precision: 5, scale: 2, nullable: false, defaultValueSql: "80"),
                    STATUS = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: false, defaultValueSql: "'DISPONIVEL'"),
                    DATA_INSTALACAO = table.Column<DateTime>(type: "DATE", nullable: false, defaultValueSql: "TRUNC(SYSDATE)"),
                    DATA_ULTIMA_COLETA = table.Column<DateTime>(type: "DATE", nullable: true),
                    ATIVO = table.Column<string>(type: "CHAR(1)", nullable: false, defaultValueSql: "'S'"),
                    ID_USUARIO_ARTESAO = table.Column<long>(type: "NUMBER(19)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PONTO_COLETA", x => x.ID_PONTO_COLETA);
                    table.CheckConstraint("CK_PONTO_ATIVO", "ATIVO IN (''S'', ''N'')");
                    table.CheckConstraint("CK_PONTO_CAPACIDADE", "CAPACIDADE_KG > 0");
                    table.CheckConstraint("CK_PONTO_LIMITE", "LIMITE_ALERTA_PERCENTUAL > 0 AND LIMITE_ALERTA_PERCENTUAL <= 100");
                    table.CheckConstraint("CK_PONTO_PERCENTUAL", "PERCENTUAL_OCUPACAO >= 0");
                    table.CheckConstraint("CK_PONTO_QUANTIDADE", "QUANTIDADE_ATUAL_KG >= 0");
                    table.CheckConstraint("CK_PONTO_STATUS", "STATUS IN (''DISPONIVEL'', ''ALERTA'', ''CHEIO'', ''EM_COLETA'', ''INATIVO'')");
                    table.ForeignKey(
                        name: "FK_PONTO_ARTESAO",
                        column: x => x.ID_USUARIO_ARTESAO,
                        principalTable: "USUARIO",
                        principalColumn: "ID_USUARIO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PONTO_TIPO_RESIDUO",
                        column: x => x.ID_TIPO_RESIDUO,
                        principalTable: "TIPO_RESIDUO",
                        principalColumn: "ID_TIPO_RESIDUO",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TRANSACAO_MOEDA",
                columns: table => new
                {
                    ID_TRANSACAO = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValueSql: "SEQ_TRANSACAO_MOEDA.NEXTVAL"),
                    ID_USUARIO = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    TIPO = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: false),
                    VALOR = table.Column<decimal>(type: "DECIMAL(12,2)", precision: 12, scale: 2, nullable: false),
                    DESCRICAO = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: false),
                    ID_COMERCIO = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    CODIGO_VOUCHER = table.Column<string>(type: "NVARCHAR2(12)", maxLength: 12, nullable: true),
                    DATA_TRANSACAO = table.Column<DateTime>(type: "TIMESTAMP", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TRANSACAO_MOEDA", x => x.ID_TRANSACAO);
                    table.CheckConstraint("CK_TRANSACAO_TIPO", "TIPO IN (''CREDITO'', ''VOUCHER'', ''TRANSFERENCIA'', ''COMPRA'', ''VENDA'')");
                    table.ForeignKey(
                        name: "FK_TRANSACAO_COMERCIO",
                        column: x => x.ID_COMERCIO,
                        principalTable: "COMERCIO",
                        principalColumn: "ID_COMERCIO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TRANSACAO_USUARIO",
                        column: x => x.ID_USUARIO,
                        principalTable: "USUARIO",
                        principalColumn: "ID_USUARIO",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "COLETA",
                columns: table => new
                {
                    ID_COLETA = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValueSql: "SEQ_COLETA.NEXTVAL"),
                    ID_PONTO_COLETA = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    DATA_SOLICITACAO = table.Column<DateTime>(type: "DATE", nullable: false, defaultValueSql: "TRUNC(SYSDATE)"),
                    DATA_AGENDADA = table.Column<DateTime>(type: "DATE", nullable: true),
                    DATA_COLETA = table.Column<DateTime>(type: "DATE", nullable: true),
                    QUANTIDADE_COLETADA_KG = table.Column<decimal>(type: "DECIMAL(10,2)", precision: 10, scale: 2, nullable: true),
                    STATUS = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: false, defaultValueSql: "'SOLICITADA'"),
                    DESTINO_FINAL = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: true),
                    OBSERVACAO = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_COLETA", x => x.ID_COLETA);
                    table.CheckConstraint("CK_COLETA_QUANTIDADE", "QUANTIDADE_COLETADA_KG IS NULL OR QUANTIDADE_COLETADA_KG >= 0");
                    table.CheckConstraint("CK_COLETA_STATUS", "STATUS IN (''SOLICITADA'', ''AGENDADA'', ''EM_ANDAMENTO'', ''CONCLUIDA'', ''CANCELADA'')");
                    table.ForeignKey(
                        name: "FK_COLETA_PONTO",
                        column: x => x.ID_PONTO_COLETA,
                        principalTable: "PONTO_COLETA",
                        principalColumn: "ID_PONTO_COLETA",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DESCARTE",
                columns: table => new
                {
                    ID_DESCARTE = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValueSql: "SEQ_DESCARTE.NEXTVAL"),
                    ID_PONTO_COLETA = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    ID_TIPO_RESIDUO = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    DATA_DESCARTE = table.Column<DateTime>(type: "DATE", nullable: false, defaultValueSql: "TRUNC(SYSDATE)"),
                    QUANTIDADE_KG = table.Column<decimal>(type: "DECIMAL(10,2)", precision: 10, scale: 2, nullable: false),
                    ORIGEM = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: true),
                    DESCARTE_CORRETO = table.Column<string>(type: "CHAR(1)", nullable: false, defaultValueSql: "'S'"),
                    OBSERVACAO = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: true),
                    ID_USUARIO = table.Column<long>(type: "NUMBER(19)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DESCARTE", x => x.ID_DESCARTE);
                    table.CheckConstraint("CK_DESCARTE_CORRETO", "DESCARTE_CORRETO IN (''S'', ''N'')");
                    table.CheckConstraint("CK_DESCARTE_QUANTIDADE", "QUANTIDADE_KG > 0");
                    table.ForeignKey(
                        name: "FK_DESCARTE_PONTO",
                        column: x => x.ID_PONTO_COLETA,
                        principalTable: "PONTO_COLETA",
                        principalColumn: "ID_PONTO_COLETA",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DESCARTE_TIPO",
                        column: x => x.ID_TIPO_RESIDUO,
                        principalTable: "TIPO_RESIDUO",
                        principalColumn: "ID_TIPO_RESIDUO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DESCARTE_USUARIO",
                        column: x => x.ID_USUARIO,
                        principalTable: "USUARIO",
                        principalColumn: "ID_USUARIO",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ENTREGA_QR",
                columns: table => new
                {
                    ID_ENTREGA_QR = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValueSql: "SEQ_ENTREGA_QR.NEXTVAL"),
                    CODIGO = table.Column<string>(type: "NVARCHAR2(36)", maxLength: 36, nullable: false),
                    ID_PONTO_COLETA = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    ID_TIPO_RESIDUO = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    QUANTIDADE_KG = table.Column<decimal>(type: "DECIMAL(10,2)", precision: 10, scale: 2, nullable: false),
                    DATA_CRIACAO = table.Column<DateTime>(type: "TIMESTAMP", nullable: false),
                    ID_USUARIO_RESGATE = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    DATA_RESGATE = table.Column<DateTime>(type: "TIMESTAMP", nullable: true),
                    DESCONTO_DISPONIVEL = table.Column<string>(type: "CHAR(1)", nullable: false, defaultValueSql: "'N'"),
                    DEMO = table.Column<string>(type: "CHAR(1)", nullable: false, defaultValueSql: "'N'")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ENTREGA_QR", x => x.ID_ENTREGA_QR);
                    table.CheckConstraint("CK_ENTREGA_QR_DEMO", "DEMO IN (''S'', ''N'')");
                    table.CheckConstraint("CK_ENTREGA_QR_DESCONTO", "DESCONTO_DISPONIVEL IN (''S'', ''N'')");
                    table.ForeignKey(
                        name: "FK_ENTREGA_QR_PONTO",
                        column: x => x.ID_PONTO_COLETA,
                        principalTable: "PONTO_COLETA",
                        principalColumn: "ID_PONTO_COLETA",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ENTREGA_QR_TIPO",
                        column: x => x.ID_TIPO_RESIDUO,
                        principalTable: "TIPO_RESIDUO",
                        principalColumn: "ID_TIPO_RESIDUO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ENTREGA_QR_USUARIO",
                        column: x => x.ID_USUARIO_RESGATE,
                        principalTable: "USUARIO",
                        principalColumn: "ID_USUARIO",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NOTIFICACAO",
                columns: table => new
                {
                    ID_NOTIFICACAO = table.Column<long>(type: "NUMBER(19)", nullable: false, defaultValueSql: "SEQ_NOTIFICACAO.NEXTVAL"),
                    ID_PONTO_COLETA = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    ID_COLETA = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    TIPO = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    TITULO = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: false),
                    MENSAGEM = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: false),
                    DATA_NOTIFICACAO = table.Column<DateTime>(type: "TIMESTAMP", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    LIDA = table.Column<string>(type: "CHAR(1)", nullable: false, defaultValueSql: "'N'"),
                    PRIORIDADE = table.Column<string>(type: "NVARCHAR2(10)", maxLength: 10, nullable: false, defaultValueSql: "'MEDIA'")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NOTIFICACAO", x => x.ID_NOTIFICACAO);
                    table.CheckConstraint("CK_NOTIFICACAO_LIDA", "LIDA IN (''S'', ''N'')");
                    table.CheckConstraint("CK_NOTIFICACAO_PRIORIDADE", "PRIORIDADE IN (''BAIXA'', ''MEDIA'', ''ALTA'')");
                    table.ForeignKey(
                        name: "FK_NOTIFICACAO_COLETA",
                        column: x => x.ID_COLETA,
                        principalTable: "COLETA",
                        principalColumn: "ID_COLETA",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NOTIFICACAO_PONTO",
                        column: x => x.ID_PONTO_COLETA,
                        principalTable: "PONTO_COLETA",
                        principalColumn: "ID_PONTO_COLETA",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IDX_COLETA_PONTO",
                table: "COLETA",
                column: "ID_PONTO_COLETA");

            migrationBuilder.CreateIndex(
                name: "IDX_COLETA_STATUS",
                table: "COLETA",
                column: "STATUS");

            migrationBuilder.CreateIndex(
                name: "IDX_DESCARTE_DATA",
                table: "DESCARTE",
                column: "DATA_DESCARTE");

            migrationBuilder.CreateIndex(
                name: "IDX_DESCARTE_PONTO",
                table: "DESCARTE",
                column: "ID_PONTO_COLETA");

            migrationBuilder.CreateIndex(
                name: "IDX_DESCARTE_TIPO",
                table: "DESCARTE",
                column: "ID_TIPO_RESIDUO");

            migrationBuilder.CreateIndex(
                name: "IDX_DESCARTE_USUARIO",
                table: "DESCARTE",
                column: "ID_USUARIO");

            migrationBuilder.CreateIndex(
                name: "IDX_ENTREGA_QR_USUARIO",
                table: "ENTREGA_QR",
                column: "ID_USUARIO_RESGATE");

            migrationBuilder.CreateIndex(
                name: "IX_ENTREGA_QR_ID_PONTO_COLETA",
                table: "ENTREGA_QR",
                column: "ID_PONTO_COLETA");

            migrationBuilder.CreateIndex(
                name: "IX_ENTREGA_QR_ID_TIPO_RESIDUO",
                table: "ENTREGA_QR",
                column: "ID_TIPO_RESIDUO");

            migrationBuilder.CreateIndex(
                name: "UK_ENTREGA_QR_CODIGO",
                table: "ENTREGA_QR",
                column: "CODIGO",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IDX_NOTIFICACAO_COLETA",
                table: "NOTIFICACAO",
                column: "ID_COLETA");

            migrationBuilder.CreateIndex(
                name: "IDX_NOTIFICACAO_DATA",
                table: "NOTIFICACAO",
                column: "DATA_NOTIFICACAO");

            migrationBuilder.CreateIndex(
                name: "IDX_NOTIFICACAO_PONTO",
                table: "NOTIFICACAO",
                column: "ID_PONTO_COLETA");

            migrationBuilder.CreateIndex(
                name: "IDX_PONTO_STATUS",
                table: "PONTO_COLETA",
                column: "STATUS");

            migrationBuilder.CreateIndex(
                name: "IDX_PONTO_TIPO_RESIDUO",
                table: "PONTO_COLETA",
                column: "ID_TIPO_RESIDUO");

            migrationBuilder.CreateIndex(
                name: "UK_PONTO_ARTESAO",
                table: "PONTO_COLETA",
                column: "ID_USUARIO_ARTESAO",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UK_TIPO_RESIDUO_NOME",
                table: "TIPO_RESIDUO",
                column: "NOME",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IDX_TRANSACAO_USUARIO_DATA",
                table: "TRANSACAO_MOEDA",
                columns: new[] { "ID_USUARIO", "DATA_TRANSACAO" });

            migrationBuilder.CreateIndex(
                name: "IX_TRANSACAO_MOEDA_ID_COMERCIO",
                table: "TRANSACAO_MOEDA",
                column: "ID_COMERCIO");

            migrationBuilder.CreateIndex(
                name: "UK_TRANSACAO_VOUCHER",
                table: "TRANSACAO_MOEDA",
                column: "CODIGO_VOUCHER",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UK_USUARIO_USERNAME",
                table: "USUARIO",
                column: "USERNAME",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DESCARTE");

            migrationBuilder.DropTable(
                name: "ENTREGA_QR");

            migrationBuilder.DropTable(
                name: "NOTIFICACAO");

            migrationBuilder.DropTable(
                name: "TRANSACAO_MOEDA");

            migrationBuilder.DropTable(
                name: "COLETA");

            migrationBuilder.DropTable(
                name: "COMERCIO");

            migrationBuilder.DropTable(
                name: "PONTO_COLETA");

            migrationBuilder.DropTable(
                name: "USUARIO");

            migrationBuilder.DropTable(
                name: "TIPO_RESIDUO");

            migrationBuilder.DropSequence(
                name: "SEQ_COLETA");

            migrationBuilder.DropSequence(
                name: "SEQ_COMERCIO");

            migrationBuilder.DropSequence(
                name: "SEQ_DESCARTE");

            migrationBuilder.DropSequence(
                name: "SEQ_ENTREGA_QR");

            migrationBuilder.DropSequence(
                name: "SEQ_NOTIFICACAO");

            migrationBuilder.DropSequence(
                name: "SEQ_PONTO_COLETA");

            migrationBuilder.DropSequence(
                name: "SEQ_TIPO_RESIDUO");

            migrationBuilder.DropSequence(
                name: "SEQ_TRANSACAO_MOEDA");

            migrationBuilder.DropSequence(
                name: "SEQ_USUARIO");
        }
    }
}
