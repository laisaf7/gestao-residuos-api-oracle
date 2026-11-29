using EcoCiclo.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace EcoCiclo.Api.Data;

/// <summary>
/// Mapeamento para o Oracle com os mesmos nomes de tabela/coluna da fase anterior
/// (maiusculas, chaves por sequence, booleanos em CHAR(1) 'S'/'N').
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TipoResiduo> TiposResiduo => Set<TipoResiduo>();
    public DbSet<PontoColeta> PontosColeta => Set<PontoColeta>();
    public DbSet<Descarte> Descartes => Set<Descarte>();
    public DbSet<Coleta> Coletas => Set<Coleta>();
    public DbSet<Notificacao> Notificacoes => Set<Notificacao>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Comercio> Comercios => Set<Comercio>();
    public DbSet<EntregaQr> EntregasQr => Set<EntregaQr>();
    public DbSet<TransacaoMoeda> TransacoesMoeda => Set<TransacaoMoeda>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<TipoResiduo>(e =>
        {
            Tabela(e, "TIPO_RESIDUO", "ID_TIPO_RESIDUO", "SEQ_TIPO_RESIDUO");
            e.Property(x => x.Nome).HasColumnName("NOME").HasMaxLength(100);
            e.Property(x => x.Categoria).HasColumnName("CATEGORIA").HasMaxLength(50);
            e.Property(x => x.CorIdentificacao).HasColumnName("COR_IDENTIFICACAO").HasMaxLength(30);
            e.Property(x => x.DestinacaoCorreta).HasColumnName("DESTINACAO_CORRETA").HasMaxLength(300);
            e.Property(x => x.ImpactoAmbiental).HasColumnName("IMPACTO_AMBIENTAL").HasMaxLength(500);
            e.Property(x => x.Ativo).HasColumnName("ATIVO").Padrao("'S'");
            e.Property(x => x.MoedasPorKg).HasColumnName("MOEDAS_POR_KG").HasPrecision(8, 2).Padrao("1");
            e.HasIndex(x => x.Nome).IsUnique().HasDatabaseName("UK_TIPO_RESIDUO_NOME");
            SimNaoCheck(e, "CK_TIPO_RESIDUO_ATIVO", "ATIVO");
        });

        mb.Entity<PontoColeta>(e =>
        {
            Tabela(e, "PONTO_COLETA", "ID_PONTO_COLETA", "SEQ_PONTO_COLETA");
            e.Property(x => x.TipoResiduoId).HasColumnName("ID_TIPO_RESIDUO");
            e.Property(x => x.Nome).HasColumnName("NOME").HasMaxLength(120);
            e.Property(x => x.Descricao).HasColumnName("DESCRICAO").HasMaxLength(300);
            e.Property(x => x.Endereco).HasColumnName("ENDERECO").HasMaxLength(200);
            e.Property(x => x.Bairro).HasColumnName("BAIRRO").HasMaxLength(100);
            e.Property(x => x.Cidade).HasColumnName("CIDADE").HasMaxLength(100);
            e.Property(x => x.Estado).HasColumnName("ESTADO").HasMaxLength(2);
            e.Property(x => x.Cep).HasColumnName("CEP").HasMaxLength(10);
            e.Property(x => x.Latitude).HasColumnName("LATITUDE").HasPrecision(9, 6);
            e.Property(x => x.Longitude).HasColumnName("LONGITUDE").HasPrecision(9, 6);
            e.Property(x => x.CapacidadeKg).HasColumnName("CAPACIDADE_KG").HasPrecision(10, 2);
            e.Property(x => x.QuantidadeAtualKg).HasColumnName("QUANTIDADE_ATUAL_KG").HasPrecision(10, 2).Padrao("0");
            e.Property(x => x.PercentualOcupacao).HasColumnName("PERCENTUAL_OCUPACAO").HasPrecision(6, 2).Padrao("0");
            e.Property(x => x.LimiteAlertaPercentual).HasColumnName("LIMITE_ALERTA_PERCENTUAL").HasPrecision(5, 2).Padrao("80");
            e.Property(x => x.Status).HasColumnName("STATUS").HasConversion<string>().HasMaxLength(20).Padrao("'DISPONIVEL'");
            e.Property(x => x.DataInstalacao).HasColumnName("DATA_INSTALACAO").HasColumnType("DATE").Padrao("TRUNC(SYSDATE)");
            e.Property(x => x.DataUltimaColeta).HasColumnName("DATA_ULTIMA_COLETA").HasColumnType("DATE");
            e.Property(x => x.Ativo).HasColumnName("ATIVO").Padrao("'S'");
            e.Property(x => x.ArtesaoId).HasColumnName("ID_USUARIO_ARTESAO");
            e.HasOne(x => x.TipoResiduo).WithMany().HasForeignKey(x => x.TipoResiduoId).HasConstraintName("FK_PONTO_TIPO_RESIDUO");
            e.HasOne(x => x.Artesao).WithMany().HasForeignKey(x => x.ArtesaoId).HasConstraintName("FK_PONTO_ARTESAO");
            e.HasIndex(x => x.TipoResiduoId).HasDatabaseName("IDX_PONTO_TIPO_RESIDUO");
            e.HasIndex(x => x.Status).HasDatabaseName("IDX_PONTO_STATUS");
            // Um atelie por artesao (varios NULL sao permitidos no Oracle)
            e.HasIndex(x => x.ArtesaoId).IsUnique().HasDatabaseName("UK_PONTO_ARTESAO").HasFilter(null);
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_PONTO_CAPACIDADE", "CAPACIDADE_KG > 0");
                t.HasCheckConstraint("CK_PONTO_QUANTIDADE", "QUANTIDADE_ATUAL_KG >= 0");
                t.HasCheckConstraint("CK_PONTO_PERCENTUAL", "PERCENTUAL_OCUPACAO >= 0");
                t.HasCheckConstraint("CK_PONTO_LIMITE", "LIMITE_ALERTA_PERCENTUAL > 0 AND LIMITE_ALERTA_PERCENTUAL <= 100");
                t.HasCheckConstraint("CK_PONTO_STATUS", EnumCheck<StatusPonto>("STATUS"));
            });
            SimNaoCheck(e, "CK_PONTO_ATIVO", "ATIVO");
        });

        mb.Entity<Descarte>(e =>
        {
            Tabela(e, "DESCARTE", "ID_DESCARTE", "SEQ_DESCARTE");
            e.Property(x => x.PontoColetaId).HasColumnName("ID_PONTO_COLETA");
            e.Property(x => x.TipoResiduoId).HasColumnName("ID_TIPO_RESIDUO");
            e.Property(x => x.DataDescarte).HasColumnName("DATA_DESCARTE").HasColumnType("DATE").Padrao("TRUNC(SYSDATE)");
            e.Property(x => x.QuantidadeKg).HasColumnName("QUANTIDADE_KG").HasPrecision(10, 2);
            e.Property(x => x.Origem).HasColumnName("ORIGEM").HasMaxLength(100);
            e.Property(x => x.DescarteCorreto).HasColumnName("DESCARTE_CORRETO").Padrao("'S'");
            e.Property(x => x.Observacao).HasColumnName("OBSERVACAO").HasMaxLength(500);
            e.Property(x => x.UsuarioId).HasColumnName("ID_USUARIO");
            e.HasOne(x => x.PontoColeta).WithMany().HasForeignKey(x => x.PontoColetaId).HasConstraintName("FK_DESCARTE_PONTO");
            e.HasOne(x => x.TipoResiduo).WithMany().HasForeignKey(x => x.TipoResiduoId).HasConstraintName("FK_DESCARTE_TIPO");
            e.HasOne(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioId).HasConstraintName("FK_DESCARTE_USUARIO");
            e.HasIndex(x => x.PontoColetaId).HasDatabaseName("IDX_DESCARTE_PONTO");
            e.HasIndex(x => x.TipoResiduoId).HasDatabaseName("IDX_DESCARTE_TIPO");
            e.HasIndex(x => x.DataDescarte).HasDatabaseName("IDX_DESCARTE_DATA");
            e.HasIndex(x => x.UsuarioId).HasDatabaseName("IDX_DESCARTE_USUARIO");
            e.ToTable(t => t.HasCheckConstraint("CK_DESCARTE_QUANTIDADE", "QUANTIDADE_KG > 0"));
            SimNaoCheck(e, "CK_DESCARTE_CORRETO", "DESCARTE_CORRETO");
        });

        mb.Entity<Coleta>(e =>
        {
            Tabela(e, "COLETA", "ID_COLETA", "SEQ_COLETA");
            e.Property(x => x.PontoColetaId).HasColumnName("ID_PONTO_COLETA");
            e.Property(x => x.DataSolicitacao).HasColumnName("DATA_SOLICITACAO").HasColumnType("DATE").Padrao("TRUNC(SYSDATE)");
            e.Property(x => x.DataAgendada).HasColumnName("DATA_AGENDADA").HasColumnType("DATE");
            e.Property(x => x.DataColeta).HasColumnName("DATA_COLETA").HasColumnType("DATE");
            e.Property(x => x.QuantidadeColetadaKg).HasColumnName("QUANTIDADE_COLETADA_KG").HasPrecision(10, 2);
            e.Property(x => x.Status).HasColumnName("STATUS").HasConversion<string>().HasMaxLength(20).Padrao("'SOLICITADA'");
            e.Property(x => x.DestinoFinal).HasColumnName("DESTINO_FINAL").HasMaxLength(300);
            e.Property(x => x.Observacao).HasColumnName("OBSERVACAO").HasMaxLength(500);
            e.HasOne(x => x.PontoColeta).WithMany().HasForeignKey(x => x.PontoColetaId).HasConstraintName("FK_COLETA_PONTO");
            e.HasIndex(x => x.PontoColetaId).HasDatabaseName("IDX_COLETA_PONTO");
            e.HasIndex(x => x.Status).HasDatabaseName("IDX_COLETA_STATUS");
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_COLETA_QUANTIDADE", "QUANTIDADE_COLETADA_KG IS NULL OR QUANTIDADE_COLETADA_KG >= 0");
                t.HasCheckConstraint("CK_COLETA_STATUS", EnumCheck<StatusColeta>("STATUS"));
            });
        });

        mb.Entity<Notificacao>(e =>
        {
            Tabela(e, "NOTIFICACAO", "ID_NOTIFICACAO", "SEQ_NOTIFICACAO");
            e.Property(x => x.PontoColetaId).HasColumnName("ID_PONTO_COLETA");
            e.Property(x => x.ColetaId).HasColumnName("ID_COLETA");
            e.Property(x => x.Tipo).HasColumnName("TIPO").HasMaxLength(40);
            e.Property(x => x.Titulo).HasColumnName("TITULO").HasMaxLength(150);
            e.Property(x => x.Mensagem).HasColumnName("MENSAGEM").HasMaxLength(500);
            e.Property(x => x.DataNotificacao).HasColumnName("DATA_NOTIFICACAO").HasColumnType("TIMESTAMP").Padrao("CURRENT_TIMESTAMP");
            e.Property(x => x.Lida).HasColumnName("LIDA").Padrao("'N'");
            e.Property(x => x.Prioridade).HasColumnName("PRIORIDADE").HasConversion<string>().HasMaxLength(10).Padrao("'MEDIA'");
            e.HasOne(x => x.PontoColeta).WithMany().HasForeignKey(x => x.PontoColetaId).HasConstraintName("FK_NOTIFICACAO_PONTO");
            e.HasOne(x => x.Coleta).WithMany().HasForeignKey(x => x.ColetaId).HasConstraintName("FK_NOTIFICACAO_COLETA");
            e.HasIndex(x => x.PontoColetaId).HasDatabaseName("IDX_NOTIFICACAO_PONTO");
            e.HasIndex(x => x.ColetaId).HasDatabaseName("IDX_NOTIFICACAO_COLETA");
            e.HasIndex(x => x.DataNotificacao).HasDatabaseName("IDX_NOTIFICACAO_DATA");
            e.ToTable(t => t.HasCheckConstraint("CK_NOTIFICACAO_PRIORIDADE", EnumCheck<Prioridade>("PRIORIDADE")));
            SimNaoCheck(e, "CK_NOTIFICACAO_LIDA", "LIDA");
        });

        mb.Entity<Usuario>(e =>
        {
            Tabela(e, "USUARIO", "ID_USUARIO", "SEQ_USUARIO");
            e.Property(x => x.Username).HasColumnName("USERNAME").HasMaxLength(60);
            e.Property(x => x.SenhaHash).HasColumnName("PASSWORD").HasMaxLength(200);
            e.Property(x => x.Perfil).HasColumnName("ROLE").HasMaxLength(20);
            e.Property(x => x.Ativo).HasColumnName("ATIVO").Padrao("'S'");
            e.Property(x => x.SaldoEcoMoedas).HasColumnName("SALDO_ECOMOEDAS").HasPrecision(12, 2).Padrao("0");
            e.HasIndex(x => x.Username).IsUnique().HasDatabaseName("UK_USUARIO_USERNAME");
            e.ToTable(t => t.HasCheckConstraint("CK_USUARIO_ROLE",
                $"ROLE IN ({Literais(Perfis.Admin, Perfis.Usuario, Perfis.Artesao)})"));
            SimNaoCheck(e, "CK_USUARIO_ATIVO", "ATIVO");
        });

        mb.Entity<Comercio>(e =>
        {
            Tabela(e, "COMERCIO", "ID_COMERCIO", "SEQ_COMERCIO");
            e.Property(x => x.Nome).HasColumnName("NOME").HasMaxLength(120);
            e.Property(x => x.Categoria).HasColumnName("CATEGORIA").HasMaxLength(50);
            e.Property(x => x.Descricao).HasColumnName("DESCRICAO").HasMaxLength(300);
            e.Property(x => x.Endereco).HasColumnName("ENDERECO").HasMaxLength(200);
            e.Property(x => x.Bairro).HasColumnName("BAIRRO").HasMaxLength(100);
            e.Property(x => x.SaldoRecebido).HasColumnName("SALDO_RECEBIDO").HasPrecision(12, 2).Padrao("0");
            e.Property(x => x.Ativo).HasColumnName("ATIVO").Padrao("'S'");
            SimNaoCheck(e, "CK_COMERCIO_ATIVO", "ATIVO");
        });

        mb.Entity<EntregaQr>(e =>
        {
            Tabela(e, "ENTREGA_QR", "ID_ENTREGA_QR", "SEQ_ENTREGA_QR");
            e.Property(x => x.Codigo).HasColumnName("CODIGO").HasMaxLength(36);
            e.Property(x => x.PontoColetaId).HasColumnName("ID_PONTO_COLETA");
            e.Property(x => x.TipoResiduoId).HasColumnName("ID_TIPO_RESIDUO");
            e.Property(x => x.QuantidadeKg).HasColumnName("QUANTIDADE_KG").HasPrecision(10, 2);
            e.Property(x => x.DataCriacao).HasColumnName("DATA_CRIACAO").HasColumnType("TIMESTAMP");
            e.Property(x => x.UsuarioResgateId).HasColumnName("ID_USUARIO_RESGATE");
            e.Property(x => x.DataResgate).HasColumnName("DATA_RESGATE").HasColumnType("TIMESTAMP");
            e.Property(x => x.DescontoDisponivel).HasColumnName("DESCONTO_DISPONIVEL").Padrao("'N'");
            e.Property(x => x.Demo).HasColumnName("DEMO").Padrao("'N'");
            e.HasOne(x => x.PontoColeta).WithMany().HasForeignKey(x => x.PontoColetaId).HasConstraintName("FK_ENTREGA_QR_PONTO");
            e.HasOne(x => x.TipoResiduo).WithMany().HasForeignKey(x => x.TipoResiduoId).HasConstraintName("FK_ENTREGA_QR_TIPO");
            e.HasOne(x => x.UsuarioResgate).WithMany().HasForeignKey(x => x.UsuarioResgateId).HasConstraintName("FK_ENTREGA_QR_USUARIO");
            e.HasIndex(x => x.Codigo).IsUnique().HasDatabaseName("UK_ENTREGA_QR_CODIGO");
            e.HasIndex(x => x.UsuarioResgateId).HasDatabaseName("IDX_ENTREGA_QR_USUARIO");
            SimNaoCheck(e, "CK_ENTREGA_QR_DESCONTO", "DESCONTO_DISPONIVEL");
            SimNaoCheck(e, "CK_ENTREGA_QR_DEMO", "DEMO");
        });

        mb.Entity<TransacaoMoeda>(e =>
        {
            Tabela(e, "TRANSACAO_MOEDA", "ID_TRANSACAO", "SEQ_TRANSACAO_MOEDA");
            e.Property(x => x.UsuarioId).HasColumnName("ID_USUARIO");
            e.Property(x => x.Tipo).HasColumnName("TIPO").HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.Valor).HasColumnName("VALOR").HasPrecision(12, 2);
            e.Property(x => x.Descricao).HasColumnName("DESCRICAO").HasMaxLength(200);
            e.Property(x => x.ComercioId).HasColumnName("ID_COMERCIO");
            e.Property(x => x.CodigoVoucher).HasColumnName("CODIGO_VOUCHER").HasMaxLength(12);
            e.Property(x => x.DataTransacao).HasColumnName("DATA_TRANSACAO").HasColumnType("TIMESTAMP");
            e.HasOne(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioId).HasConstraintName("FK_TRANSACAO_USUARIO");
            e.HasOne(x => x.Comercio).WithMany().HasForeignKey(x => x.ComercioId).HasConstraintName("FK_TRANSACAO_COMERCIO");
            e.HasIndex(x => x.CodigoVoucher).IsUnique().HasDatabaseName("UK_TRANSACAO_VOUCHER").HasFilter(null);
            // Historico da carteira: filtra por usuario e ordena pela data
            e.HasIndex(x => new { x.UsuarioId, x.DataTransacao }).HasDatabaseName("IDX_TRANSACAO_USUARIO_DATA");
            e.ToTable(t => t.HasCheckConstraint("CK_TRANSACAO_TIPO", EnumCheck<TipoTransacao>("TIPO")));
        });

        foreach (var entidade in mb.Model.GetEntityTypes())
        {
            // Booleanos como CHAR(1) 'S'/'N', padrao herdado da modelagem Oracle
            foreach (var p in entidade.GetProperties().Where(p => p.ClrType == typeof(bool)))
            {
                p.SetValueConverter(SimNao);
                p.SetColumnType("CHAR(1)");
            }
            // Sem exclusao em cascata: apagar um ponto com historico deve falhar, nao apagar o historico
            foreach (var fk in entidade.GetForeignKeys())
                fk.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }

    private static readonly ValueConverter<bool, string> SimNao = new BoolToStringConverter("N", "S");

    /// <summary>Tabela, chave primaria e sequence que gera a chave.</summary>
    private static void Tabela<T>(EntityTypeBuilder<T> e, string tabela, string colunaId, string sequence) where T : class
    {
        e.ToTable(tabela);
        e.HasKey("Id").HasName("PK_" + tabela);
        e.Metadata.Model.AddSequence(sequence);
        e.Property<long>("Id").HasColumnName(colunaId).HasDefaultValueSql(sequence + ".NEXTVAL");
    }

    private static void SimNaoCheck<T>(EntityTypeBuilder<T> e, string nome, string coluna) where T : class =>
        e.ToTable(t => t.HasCheckConstraint(nome, $"{coluna} IN ({Literais("S", "N")})"));

    private static string EnumCheck<TEnum>(string coluna) where TEnum : struct, Enum =>
        $"{coluna} IN ({Literais(Enum.GetNames<TEnum>())})";

    // Aspas dobradas: o provider Oracle poe o CREATE TABLE dentro de EXECUTE IMMEDIATE '...'
    // sem escapar o texto do CHECK. Ao executar, ''S'' volta a ser 'S'.
    private static string Literais(params string[] valores) =>
        string.Join(", ", valores.Select(v => $"''{v}''"));
}

internal static class PropriedadeExtensoes
{
    /// <summary>
    /// DEFAULT no banco (como no DDL original, usado por INSERTs em SQL puro), mas o EF
    /// sempre envia o valor do C#: sem ValueGeneratedNever, um false/0 viraria o default.
    /// Aqui as aspas sao simples: o provider escapa o DEFAULT (so o CHECK fica sem escape).
    /// </summary>
    public static PropertyBuilder<T> Padrao<T>(this PropertyBuilder<T> p, string sql) =>
        p.HasDefaultValueSql(sql).ValueGeneratedNever();
}
