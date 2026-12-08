namespace CineReview.Models;

class Review
{
    public required int Id { get; init; }
    public required int Nota { get; init; }
    public required string Descricao { get; init; }
    public required int MidiaId { get; init; }
}
