namespace EcoCiclo.Api.Models;

// Gravados no banco como texto (VARCHAR2), com CHECK limitando os valores

public enum StatusPonto { DISPONIVEL, ALERTA, CHEIO, EM_COLETA, INATIVO }

public enum StatusColeta { SOLICITADA, AGENDADA, EM_ANDAMENTO, CONCLUIDA, CANCELADA }

public enum Prioridade { BAIXA, MEDIA, ALTA }

public enum TipoTransacao { CREDITO, VOUCHER, TRANSFERENCIA, COMPRA, VENDA }

public static class Perfis
{
    public const string Admin = "ADMIN";
    public const string Usuario = "USER";
    public const string Artesao = "ARTESAO";
}
