using System;

namespace ProcessoSeletivo.Dominio.Modelos
{
    public abstract class EtapaProcessoSeletivo
    {
        public string Nome { get; private set; }
        public string Candidato { get; private set; }
        public double Peso { get; private set; }
        public double Nota { get; private set; }
        public string Avaliador { get; private set; }

        protected EtapaProcessoSeletivo(string nome, string candidato, double peso, double nota, string avaliador)
        {
            if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("Nome inválido.");
            if (string.IsNullOrWhiteSpace(candidato)) throw new ArgumentException("Candidato inválido.");
            if (string.IsNullOrWhiteSpace(avaliador)) throw new ArgumentException("Avaliador inválido.");
            if (peso <= 0) throw new ArgumentException("O peso deve ser maior que zero.");
            if (nota < 0 || nota > 10) throw new ArgumentException("A nota deve ser entre 0 e 10.");

            Nome = nome;
            Candidato = candidato;
            Peso = peso;
            Nota = nota;
            Avaliador = avaliador;
        }

        public string ExibirResumoBase()
        {
            return $"Etapa: {Nome} | Avaliador: {Avaliador} | Nota: {Nota:F1} (Peso: {Peso})";
        }

        // Métodos abstratos polimórficos
        public abstract string GerarParecer();
        public abstract double CalcularPontuacaoPonderada();
        public abstract string IndicarRecomendacoes();
    }

    public class AnaliseDocumental : EtapaProcessoSeletivo
    {
        public int QtdDocumentosAvaliados { get; private set; }

        public AnaliseDocumental(string nome, string candidato, double peso, double nota, string avaliador, int qtdDocs)
            : base(nome, candidato, peso, nota, avaliador)
        {
            QtdDocumentosAvaliados = qtdDocs;
        }

        public override string GerarParecer() => $"Validou {QtdDocumentosAvaliados} documentos. " + (Nota >= 7 ? "Tudo OK." : "Documentação pendente.");
        public override double CalcularPontuacaoPonderada() => Nota * Peso;
        public override string IndicarRecomendacoes() => Nota < 7 ? "Contatar candidato para regularizar docs." : "Avançar para próxima fase.";
    }

    public class ProvaTecnica : EtapaProcessoSeletivo
    {
        public string LinguagemFerramenta { get; private set; }

        public ProvaTecnica(string nome, string candidato, double peso, double nota, string avaliador, string linguagem)
            : base(nome, candidato, peso, nota, avaliador)
        {
            LinguagemFerramenta = linguagem;
        }

        public override string GerarParecer() => $"Prova técnica de {LinguagemFerramenta}. Desempenho " + (Nota >= 7 ? "aprovado." : "insuficiente.");
        public override double CalcularPontuacaoPonderada() => Nota * Peso;
        public override string IndicarRecomendacoes() => Nota < 7 ? "Recomenda-se curso de nivelamento." : "Perfil técnico excelente.";
    }

    public class Entrevista : EtapaProcessoSeletivo
    {
        public string Modalidade { get; private set; }

        public Entrevista(string nome, string candidato, double peso, double nota, string avaliador, string modalidade)
            : base(nome, candidato, peso, nota, avaliador)
        {
            Modalidade = modalidade;
        }

        public override string GerarParecer() => $"Entrevista realizada de forma {Modalidade}.";
        public override double CalcularPontuacaoPonderada() => Nota * Peso;
        public override string IndicarRecomendacoes() => Nota < 6 ? "Soft skills abaixo do esperado." : "Ótima comunicação e fit cultural.";
    }

    public class AvaliacaoCurriculo : EtapaProcessoSeletivo
    {
        public int ExperienciasConsideradas { get; private set; }

        public AvaliacaoCurriculo(string nome, string candidato, double peso, double nota, string avaliador, int experiencias)
            : base(nome, candidato, peso, nota, avaliador)
        {
            ExperienciasConsideradas = experiencias;
        }

        public override string GerarParecer() => $"Análise de currículo focou em {ExperienciasConsideradas} experiências passadas.";
        public override double CalcularPontuacaoPonderada() => Nota * Peso;
        public override string IndicarRecomendacoes() => ExperienciasConsideradas < 2 ? "Pouco tempo de mercado." : "Histórico profissional sólido.";
    }
}
