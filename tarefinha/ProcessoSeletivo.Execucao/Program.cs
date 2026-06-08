using System;
using ProcessoSeletivo.Dominio.Modelos;
using ProcessoSeletivo.Dominio.Servicos;

namespace ProcessoSeletivo.Execucao
{
    class Program
    {
        static void Main(string[] args)
        {
            string candidato = "Cler Elis Andrade";
            var gerenciador = new GerenciadorProcessoSeletivo();

            gerenciador.AdicionarEtapa(new AnaliseDocumental("Fase 1 - Documentos", candidato, peso: 1.0, nota: 9.0, avaliador: "Clara do RH", qtdDocs: 8));
            gerenciador.AdicionarEtapa(new ProvaTecnica("Fase 2 - Teste C#", candidato, peso: 3.0, nota: 8.5, avaliador: "Thiago Dev", linguagem: "C# / .NET"));
            gerenciador.AdicionarEtapa(new Entrevista("Fase 3 - Conversa Gestão", candidato, peso: 2.0, nota: 9.5, avaliador: "Bruna Gerente", modalidade: "Remota via Zed"));
            gerenciador.AdicionarEtapa(new AvaliacaoCurriculo("Fase 4 - Currículo", candidato, peso: 1.5, nota: 7.0, avaliador: "Clara do RH", experiencias: 4));

            gerenciador.GerarRelatorioFinal();
        }
    }
}
