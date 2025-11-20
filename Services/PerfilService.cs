using APIInvestimentoSimulacao.Models;
using APIInvestimentoSimulacao.Data;

namespace APIInvestimentoSimulacao.Services
{
    public static class PerfilService
    {
        public static PerfilRisco CalcularPerfil(int clienteId)
        {
            var historico = FakeDatabase.Simulacoes
                .Where(s => s.ClienteId == clienteId)
                .ToList();

            int pontuacao = historico.Count * 10;

            string perfil = pontuacao switch
            {
                <= 30 => "Conservador",
                <= 70 => "Moderado",
                _ => "Agressivo"
            };

            string descricao = perfil switch
            {
                "Conservador" => "Baixa movimentação, foco em liquidez.",
                "Moderado" => "Equilíbrio entre segurança e rentabilidade.",
                _ => "Busca por alta rentabilidade, maior risco."
            };

            return new PerfilRisco
            {
                ClienteId = clienteId,
                Perfil = perfil,
                Pontuacao = pontuacao,
                Descricao = descricao
            };
        }
    }
}

