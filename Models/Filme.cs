namespace CineReview.Models;

class Filme: Midia
{
    public required int AnoLancamento { get; set; }
    
    public override string ToString()
    {
        var resultado = base.ToString() + '\n';
        resultado += $"Ano: {this.AnoLancamento}";
        return resultado;
    }
}
