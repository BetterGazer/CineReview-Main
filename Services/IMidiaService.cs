using CineReview.Models;

namespace CineReview.Services;

interface IMidiaService
{
    void CriarMidia(string titulo, int anoLancamento, out Filme filme);
    void CriarMidia(string titulo, int qtTemporadas, out Serie serie);
    void CriarMidia(string titulo, string autor, out Livro livro);

    Midia? BuscarPorId(int id);
    List<Midia> ListarTodas(IReviewService reviewService);
    List<Midia> ObterTopMidias(IReviewService reviewService, int quantidade = 10);

    void MostrarMidias();
    void CarregarReviews(IReviewService reviewService, Midia midia);
}