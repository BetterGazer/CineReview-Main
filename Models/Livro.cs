namespace CineReview.Models;

class Livro: Midia
{
    public required string Autor { get; set; }

    public override string ToString()
    {
        var resultado = $"{base.ToString()}\n";
        resultado += $"{Autor}";

        return resultado;
    }
}