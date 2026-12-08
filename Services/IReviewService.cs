using CineReview.Models;

namespace CineReview.Services;

interface IReviewService
{
    public Review AvaliarMidia(Midia midia, int nota, string desc);
    public List<Review> PegarReviewsDaMidia(Midia midia);
}