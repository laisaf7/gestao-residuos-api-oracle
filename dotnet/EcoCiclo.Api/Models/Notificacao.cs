namespace EcoCiclo.Api.Models;

/// <summary>Alerta automatico (limite de ocupacao, descarte incorreto, coleta concluida).</summary>
public class Notificacao
{
    public long Id { get; set; }
    public long PontoColetaId { get; set; }
    public PontoColeta PontoColeta { get; set; } = null!;
    public long? ColetaId { get; set; }
    public Coleta? Coleta { get; set; }
    public string Tipo { get; set; } = null!;
    public string Titulo { get; set; } = null!;
    public string Mensagem { get; set; } = null!;
    public DateTime DataNotificacao { get; set; } = DateTime.Now;
    public bool Lida { get; set; }
    public Prioridade Prioridade { get; set; } = Prioridade.MEDIA;
}
