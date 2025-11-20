namespace APIInvestimentoSimulacao.Models
{
    public class SimulacaoRequest
    {
        public int ClienteId { get; set; }
        public double Valor { get; set; }
        public int PrazoMeses { get; set; }
        public string TipoProduto { get; set; }
    }
}

