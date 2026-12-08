namespace CineReview.Models;

abstract class Midia
{
    public required int Id { get; init; }
    public required string Titulo { get; set; }

    public required string TipoMidia { get; init; }
    public readonly List<Review> Reviews = [];

    public virtual double CalcularNota()
    {
        if (Reviews.Count == 0) return 0;
        
        var total = 0.0;
        foreach (var review in Reviews) 
            total += review.Nota;
        return total / Reviews.Count;
    }

    public override string ToString()
    {
        var resultado = $"{Id} - {Titulo}\n";
        resultado += $"Nota: {CalcularNota()}";
        return resultado;
    }
}
