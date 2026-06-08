using System;
using System.Collections.Generic;
using ProcessoSeletivo.Dominio.Modelos;

namespace ProcessoSeletivo.Dominio.Servicos
{
    public class GerenciadorProcessoSeletivo
    {

        private readonly List<EtapaProcessoSeletivo> _etapas = new List<EtapaProcessoSeletivo>();

        public void AdicionarEtapa(EtapaProcessoSeletivo etapa)
        {
            _etapas.Add(etapa);
        }

        public void GerarRelatorioFinal()
        {
            Console.WriteLine("=================== RELATÓRIO DO CANDIDATO ===================");


            foreach (var etapa in _etapas)
            {
                Console.WriteLine(etapa.ExibirResumoBase());
                Console.WriteLine($"  -> Parecer: {etapa.GerarParecer()}");
                Console.WriteLine($"  -> Pontuação Ponderada: {etapa.CalcularPontuacaoPonderada():F1}");
                Console.WriteLine($"  -> Recomendações: {etapa.IndicarRecomendacoes()}");
                Console.WriteLine(new string('-', 60));
            }

            Console.WriteLine($"PONTUAÇÃO TOTAL DO PROCESSO: {CalcularNotaFinal():F1}");
            Console.WriteLine("==============================================================");
        }

        public double CalcularNotaFinal()
        {
            double total = 0;
            foreach (var etapa in _etapas)
            {
                total += etapa.CalcularPontuacaoPonderada();
            }
            return total;
        }
    }
}
