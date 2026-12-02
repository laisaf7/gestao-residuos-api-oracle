using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcoCiclo.Api.Data.Migrations
{
    /// <summary>
    /// Dados de exemplo: tipos de residuo, ecopontos, historico, usuarios de demonstracao
    /// (admin/admin123, usuario/user123, artesao/artesao123), comercios e codigos QR demo.
    /// O SQL fica em Data/Seed/DadosExemplo.sql (recurso embutido na dll).
    /// </summary>
    public partial class DadosExemplo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var recurso = typeof(DadosExemplo).Assembly.GetManifestResourceStream("EcoCiclo.Api.Data.Seed.DadosExemplo.sql")
                ?? throw new InvalidOperationException("Recurso DadosExemplo.sql nao encontrado na dll");
            using var leitor = new StreamReader(recurso);
            migrationBuilder.Sql(leitor.ReadToEnd().Replace("\r", ""));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Ordem inversa das chaves estrangeiras
            migrationBuilder.Sql("""
                BEGIN
                    DELETE FROM TRANSACAO_MOEDA;
                    DELETE FROM ENTREGA_QR;
                    DELETE FROM NOTIFICACAO;
                    DELETE FROM COLETA;
                    DELETE FROM DESCARTE;
                    DELETE FROM COMERCIO;
                    DELETE FROM PONTO_COLETA;
                    DELETE FROM USUARIO;
                    DELETE FROM TIPO_RESIDUO;
                END;
                -- fim (o provider Oracle remove o ultimo ";" do comando)
                """);
        }
    }
}
