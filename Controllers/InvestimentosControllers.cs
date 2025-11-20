using Microsoft.AspNetCore.Mvc;
using APIInvestimentoSimulacao.Models;
using APIInvestimentoSimulacao.Data;
using APIInvestimentoSimulacao.Services;
using System.Globalization;

namespace APIInvestimentoSimulacao.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class InvestimentosController : ControllerBase
    {

        [HttpPost("simular-investimento")]
        public IActionResult Simular([FromBody] SimulacaoRequest request)
        {
            var produto = FakeDatabase.Produtos.FirstOrDefault(p => p.Tipo == request.TipoProduto);
            if (produto == null)
                return NotFound("Produto não encontrado");

          
            double valorFinal = Math.Round(request.Valor * (1 + produto.Rentabilidade), 2);

            var simulacao = new Simulacao
            {
                Id = FakeDatabase.Simulacoes.Count + 1,           
                ClienteId = request.ClienteId,
                Produto = produto.Nome,
                ValorInvestido = request.Valor,
                ValorFinal = valorFinal,
                PrazoMeses = request.PrazoMeses,
                DataSimulacao = DateTime.UtcNow
            };

            FakeDatabase.Simulacoes.Add(simulacao);
            IncrementarTelemetria("simular-investimento");

            var response = new
            {
                produtoValidado = new
                {
                    id = produto.Id,
                    nome = produto.Nome,
                    tipo = produto.Tipo,
                    rentabilidade = produto.Rentabilidade,
                    risco = produto.Risco
                },
                resultadoSimulacao = new
                {
                    valorFinal = valorFinal.ToString("F2", CultureInfo.InvariantCulture),
                    prazoMeses = request.PrazoMeses
                },
                dataSimulacao = simulacao.DataSimulacao.ToString("yyyy-MM-ddTHH:mm:ss")
            };

            return Ok(response);
        }



        [HttpGet("simulacoes")]
        public IActionResult Simulacoes()
        {
            return Ok(FakeDatabase.Simulacoes);
        }

        [HttpGet("perfil-risco/{clienteId}")]
        public IActionResult Perfil(int clienteId)
        {
            IncrementarTelemetria("perfil-risco");
            var perfil = PerfilService.CalcularPerfil(clienteId);
            return Ok(perfil);
        }

        [HttpGet("produtos-recomendados/{perfil}")]
        public IActionResult Recomendados(string perfil)
        {
            var produtos = perfil switch
            {
                "Conservador" => FakeDatabase.Produtos.Where(p => p.Risco == "Baixo"),
                "Moderado" => FakeDatabase.Produtos,
                "Agressivo" => FakeDatabase.Produtos.Where(p => p.Risco == "Alto"),
                _ => Enumerable.Empty<Produto>()
            };

            return Ok(produtos);
        }

        [HttpGet("telemetria")]
        public IActionResult Telemetria()
        {
            return Ok(FakeDatabase.Telemetria.Select(kv => new
            {
                Nome = kv.Key,
                QuantidadeChamadas = kv.Value
            }));
        }

        private void IncrementarTelemetria(string nome)
        {
            if (!FakeDatabase.Telemetria.ContainsKey(nome))
                FakeDatabase.Telemetria[nome] = 0;

            FakeDatabase.Telemetria[nome]++;
        }
    }
}