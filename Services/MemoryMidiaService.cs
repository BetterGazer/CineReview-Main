using CineReview.Models;

namespace CineReview.Services;

class MemoryMidiaService : IMidiaService
{
    private static int CurrentId = 1;
    private static readonly List<Filme> Filmes = [];
    private static readonly List<Serie> Series = [];
    private static readonly List<Livro> Livros = [];

    public void CriarMidia(string titulo, int anoLancamento, out Filme filme)
    {
        filme = new Filme
        {
            Id = CurrentId++,
            Titulo = titulo,
            TipoMidia = "filme",
            AnoLancamento = anoLancamento
        };
        Filmes.Add(filme);
    }

    public void CriarMidia(string titulo, int qtTemporadas, out Serie serie)
    {
        serie = new Serie
        {
            Id = CurrentId++,
            Titulo = titulo,
            TipoMidia = "serie",
            QuantidadeTemporadas = qtTemporadas
        };
        Series.Add(serie);
    }

    public void CriarMidia(string titulo, string autor, out Livro livro)
    {
        livro = new Livro
        {
            Id = CurrentId++,
            Titulo = titulo,
            TipoMidia = "livro", // Corrigido (estava "serie")
            Autor = autor
        };
        Livros.Add(livro);
    }

    public Midia? BuscarPorId(int id)
    {
        List<Midia> midias = [.. Filmes, .. Series, .. Livros];
        return midias.FirstOrDefault(m => m.Id == id);
    }

    public List<Midia> ListarTodas(IReviewService reviewService)
    {
        List<Midia> midias = [.. Filmes, .. Series, .. Livros];

        foreach (var midia in midias)
            CarregarReviews(reviewService, midia);

        return [.. midias.OrderBy(m => m.Id)];
    }

    public List<Midia> ObterTopMidias(IReviewService reviewService, int quantidade = 10)
    {
        var midias = ListarTodas(reviewService);

        return [.. midias
            .OrderByDescending(m => m.CalcularNota())
            .ThenBy(m => m.Titulo)
            .Take(quantidade)];
    }

    public void MostrarMidias()
    {
        List<Midia> midias = [.. Filmes, .. Series, .. Livros]; // Corrigido (incluído Livros)
        var orderedMidias = midias.OrderBy(m => m.Id);

        foreach (var midia in orderedMidias) // Corrigido (usando orderedMidias)
        {
            Console.WriteLine(midia.ToString());
            Console.WriteLine("-------------------------");
        }
    }

    public void CarregarReviews(IReviewService reviewService, Midia midia)
    {
        var reviews = reviewService.PegarReviewsDaMidia(midia);
        midia.Reviews.Clear();
        midia.Reviews.AddRange(reviews);
    }
}