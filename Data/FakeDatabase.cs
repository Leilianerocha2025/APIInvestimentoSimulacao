using APIInvestimentoSimulacao.Models;

namespace APIInvestimentoSimulacao.Data
{
    public static class FakeDatabase
    {
        public static List<Produto> Produtos = new()
        {
            new Produto { Id = 1, Nome = "CDB Caixa 2026", Tipo = "CDB", Rentabilidade = 0.12, Risco = "Baixo" },
            new Produto { Id = 2, Nome = "Fundo XPTO", Tipo = "Fundo", Rentabilidade = 0.18, Risco = "Alto" }
        };

        public static List<Simulacao> Simulacoes = new();
        public static Dictionary<string, int> Telemetria = new();
    }
}

