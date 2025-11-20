namespace APIInvestimentoSimulacao.Models
{
    public class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Tipo { get; set; }
        public double Rentabilidade { get; set; }
        public string Risco { get; set; }
    }
}