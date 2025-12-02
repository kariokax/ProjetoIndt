namespace PropostaService.Domain.Entities;

public class Proposta
{
    private Proposta()
    {
        ClienteDocumento = string.Empty;
    }

    public Proposta(Guid id, string clienteDocumento, decimal premio)
    {
        Id = id == Guid.Empty ? Guid.NewGuid() : id;
        Status = PropostaStatus.EmAnalise;
        CriadaEm = DateTime.UtcNow;
        ClienteDocumento = clienteDocumento;
        Premio = premio;
    }

    public Guid Id { get; private set; }
    public PropostaStatus Status { get; private set; }
    public DateTime CriadaEm { get; private set; }
    public string ClienteDocumento { get; private set; }
    public decimal Premio { get; private set; }

    public void AlterarStatus(PropostaStatus novoStatus)
    {
        Status = novoStatus;
    }
}
