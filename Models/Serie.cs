namespace CineReview.Models;

class Serie: Midia
{
    public required int QuantidadeTemporadas { get; set; }

    public override string ToString()
    {
        var resultado = base.ToString() + '\n';
        resultado += $"{QuantidadeTemporadas} temporadas";
        return resultado;
    }
}
