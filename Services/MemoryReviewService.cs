using CineReview.Models;

namespace CineReview.Services;

class MemoryReviewService: IReviewService
{
    private static int CurrentId = 1;
    private static readonly List<Review> Reviews = [];

    public Review AvaliarMidia(Midia midia, int nota, string desc)
    {
        var review = new Review()
        {
            Id = CurrentId,
            Nota = nota,
            Descricao = desc,
            MidiaId = midia.Id
        };
        CurrentId++;
        Reviews.Add(review);
        return review;
    }

    public List<Review> PegarReviewsDaMidia(Midia midia)
    {
        var reviews = from review in Reviews
            where review.MidiaId == midia.Id
            select review;
        
        return [.. reviews];
    }
}