using CineReview.Models;
using CineReview.Services;

namespace CineReview;

class Application(IMidiaService midiaService, IReviewService reviewService)
{
    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== CINE REVIEW ===");
            Console.WriteLine("1. Adicionar nova mídia");
            Console.WriteLine("2. Ver todas as mídias e notas");
            Console.WriteLine("3. Avaliar uma mídia");
            Console.WriteLine("4. Ver avaliações de uma mídia");
            Console.WriteLine("5. Ver Top 10 mídias");
            Console.WriteLine("0. Sair");
            Console.Write("\nEscolha uma opção: ");

            var opcao = Console.ReadLine();
            Console.Clear();

            switch (opcao)
            {
                case "1":
                    AdicionarMidia();
                    break;
                case "2":
                    ListarMidias();
                    break;
                case "3":
                    AvaliarMidia();
                    break;
                case "4":
                    VerReviewsDeUmaMidia();
                    break;
                case "5":
                    MostrarTop10();
                    break;
                case "0":
                    Console.WriteLine("Saindo...");
                    return;
                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

            Pausar();
        }
    }

    private void AdicionarMidia()
    {
        Console.WriteLine("=== ADICIONAR MÍDIA ===");
        Console.WriteLine("1. Filme");
        Console.WriteLine("2. Série");
        Console.WriteLine("3. Livro");
        Console.Write("\nTipo de mídia: ");
        var tipo = Console.ReadLine();

        if (tipo is not ("1" or "2" or "3"))
        {
            Console.WriteLine("Tipo inválido.");
            return;
        }

        var titulo = LerTextoObrigatorio("Título: ");

        switch (tipo)
        {
            case "1":
                var ano = LerInteiro("Ano de lançamento: ");
                midiaService.CriarMidia(titulo, ano, out Filme filme);
                Console.WriteLine($"\nFilme '{filme.Titulo}' (ID: {filme.Id}) cadastrado com sucesso!");
                break;

            case "2":
                var temporadas = LerInteiro("Quantidade de temporadas: ", min: 1);
                midiaService.CriarMidia(titulo, temporadas, out Serie serie);
                Console.WriteLine($"\nSérie '{serie.Titulo}' (ID: {serie.Id}) cadastrada com sucesso!");
                break;

            case "3":
                var autor = LerTextoObrigatorio("Autor: ");
                midiaService.CriarMidia(titulo, autor, out Livro livro);
                Console.WriteLine($"\nLivro '{livro.Titulo}' (ID: {livro.Id}) cadastrado com sucesso!");
                break;
        }
    }

    private void ListarMidias()
    {
        Console.WriteLine("=== MÍDIAS CADASTRADAS ===\n");
        var midias = midiaService.ListarTodas(reviewService);

        if (midias.Count == 0)
        {
            Console.WriteLine("Nenhuma mídia cadastrada.");
            return;
        }

        foreach (var midia in midias)
        {
            Console.WriteLine($"[{midia.TipoMidia.ToUpper()}]");
            Console.WriteLine(midia);
            Console.WriteLine($"Total de avaliações: {midia.Reviews.Count}");
            Console.WriteLine("-------------------------");
        }
    }

    private void AvaliarMidia()
    {
        Console.WriteLine("=== AVALIAR MÍDIA ===\n");
        var midia = SelecionarMidia();
        if (midia is null) return;

        var nota = LerInteiro($"Nota para '{midia.Titulo}' (0 a 10): ", min: 0, max: 10);
        var descricao = LerTextoObrigatorio("Comentário da avaliação: ");

        reviewService.AvaliarMidia(midia, nota, descricao);
        midiaService.CarregarReviews(reviewService, midia);

        Console.WriteLine($"\nAvaliação registrada! Nova nota média: {midia.CalcularNota():F1}");
    }

    private void VerReviewsDeUmaMidia()
    {
        Console.WriteLine("=== AVALIAÇÕES DA MÍDIA ===\n");
        var midia = SelecionarMidia();
        if (midia is null) return;

        midiaService.CarregarReviews(reviewService, midia);

        Console.WriteLine($"\n{midia}");
        Console.WriteLine("=========================");

        if (midia.Reviews.Count == 0)
        {
            Console.WriteLine("Esta mídia ainda não possui avaliações.");
            return;
        }

        foreach (var review in midia.Reviews)
        {
            Console.WriteLine($"Nota: {review.Nota}/10");
            Console.WriteLine($"Comentário: {review.Descricao}");
            Console.WriteLine("-------------------------");
        }
    }

    private void MostrarTop10()
    {
        Console.WriteLine("=== TOP 10 MÍDIAS ===\n");
        var topMidias = midiaService.ObterTopMidias(reviewService, 10);

        if (topMidias.Count == 0)
        {
            Console.WriteLine("Nenhuma mídia cadastrada.");
            return;
        }

        for (var i = 0; i < topMidias.Count; i++)
        {
            var midia = topMidias[i];
            Console.WriteLine($"{i + 1}º lugar - {midia.Titulo} ({midia.TipoMidia}) | Nota: {midia.CalcularNota():F1} ({midia.Reviews.Count} avaliações)");
        }
    }

    private Midia? SelecionarMidia()
    {
        var midias = midiaService.ListarTodas(reviewService);
        if (midias.Count == 0)
        {
            Console.WriteLine("Nenhuma mídia cadastrada.");
            return null;
        }

        foreach (var m in midias)
            Console.WriteLine($"{m.Id} - {m.Titulo} ({m.TipoMidia})");

        var id = LerInteiro("\nDigite o ID da mídia: ");
        var selecionada = midiaService.BuscarPorId(id);

        if (selecionada is null)
            Console.WriteLine("Mídia não encontrada.");

        return selecionada;
    }

    private static string LerTextoObrigatorio(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var entrada = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(entrada))
                return entrada;

            Console.WriteLine("Este campo não pode ficar vazio.");
        }
    }

    private static int LerInteiro(string prompt, int? min = null, int? max = null)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out var valor))
            {
                if (min.HasValue && valor < min.Value)
                {
                    Console.WriteLine($"O valor deve ser no mínimo {min.Value}.");
                    continue;
                }
                if (max.HasValue && valor > max.Value)
                {
                    Console.WriteLine($"O valor deve ser no máximo {max.Value}.");
                    continue;
                }
                return valor;
            }

            Console.WriteLine("Digite um número inteiro válido.");
        }
    }

    private static void Pausar()
    {
        Console.WriteLine("\nPressione qualquer tecla para continuar...");
        Console.ReadKey();
    }
}