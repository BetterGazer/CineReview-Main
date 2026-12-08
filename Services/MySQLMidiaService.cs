using CineReview.Models;
using MySqlConnector;

namespace CineReview.Services;

class MySQLMidiaService(string connectionString) : IMidiaService
{
    private readonly string _connectionString = connectionString;

    /* Cada tipo é salvo na mesma tabela, preenchendo só os campos que se aplicam. */
    public void CriarMidia(string titulo, int anoLancamento, out Filme filme)
    {
        var id = InserirMidia(titulo, "Filme", anoLancamento, null, null);
        filme = new Filme
        {
            Id = id,
            Titulo = titulo,
            TipoMidia = "Filme",
            AnoLancamento = anoLancamento
        };
    }

    public void CriarMidia(string titulo, int qtTemporadas, out Serie serie)
    {
        var id = InserirMidia(titulo, "Serie", null, null, qtTemporadas);
        serie = new Serie
        {
            Id = id,
            Titulo = titulo,
            TipoMidia = "Serie",
            QuantidadeTemporadas = qtTemporadas
        };
    }

    public void CriarMidia(string titulo, string autor, out Livro livro)
    {
        var id = InserirMidia(titulo, "Livro", null, autor, null);
        livro = new Livro
        {
            Id = id,
            Titulo = titulo,
            TipoMidia = "Livro",
            Autor = autor
        };
    }

    public Midia? BuscarPorId(int id)
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        using var command = new MySqlCommand(
            "SELECT Id, Titulo, TipoMidia, AnoLancamento, Autor, QuantidadeTemporadas " +
            "FROM Midias WHERE Id = @id",
            connection);
        command.Parameters.AddWithValue("@id", id);

        using var reader = command.ExecuteReader();
        return reader.Read() ? MapearMidia(reader) : null;
    }

    public List<Midia> ListarTodas(IReviewService reviewService)
    {
        var midias = BuscarTodas();

        foreach (var midia in midias)
            CarregarReviews(reviewService, midia);

        return midias;
    }

    public List<Midia> ObterTopMidias(IReviewService reviewService, int quantidade = 10)
    {
        return [.. ListarTodas(reviewService)
            .OrderByDescending(midia => midia.CalcularNota())
            .ThenBy(midia => midia.Titulo)
            .Take(quantidade)];
    }

    public void MostrarMidias()
    {
        foreach (var midia in BuscarTodas())
        {
            Console.WriteLine(midia);
            Console.WriteLine("-------------------------");
        }
    }

    public void CarregarReviews(IReviewService reviewService, Midia midia)
    {
        var reviews = reviewService.PegarReviewsDaMidia(midia);
        midia.Reviews.Clear();
        midia.Reviews.AddRange(reviews);
    }

    /* Insere a mídia com parâmetros e pega o ID que o MySQL gerou. */
    private int InserirMidia(
        string titulo,
        string tipoMidia,
        int? anoLancamento,
        string? autor,
        int? quantidadeTemporadas)
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        using var command = new MySqlCommand(
            "INSERT INTO Midias (Titulo, TipoMidia, AnoLancamento, Autor, QuantidadeTemporadas) " +
            "VALUES (@titulo, @tipoMidia, @anoLancamento, @autor, @quantidadeTemporadas)",
            connection);
        command.Parameters.AddWithValue("@titulo", titulo);
        command.Parameters.AddWithValue("@tipoMidia", tipoMidia);
        command.Parameters.AddWithValue("@anoLancamento", (object?)anoLancamento ?? DBNull.Value);
        command.Parameters.AddWithValue("@autor", (object?)autor ?? DBNull.Value);
        command.Parameters.AddWithValue("@quantidadeTemporadas", (object?)quantidadeTemporadas ?? DBNull.Value);
        command.ExecuteNonQuery();

        using var idCommand = new MySqlCommand("SELECT LAST_INSERT_ID()", connection);
        return Convert.ToInt32(idCommand.ExecuteScalar());
    }

    private List<Midia> BuscarTodas()
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        using var command = new MySqlCommand(
            "SELECT Id, Titulo, TipoMidia, AnoLancamento, Autor, QuantidadeTemporadas " +
            "FROM Midias ORDER BY Id",
            connection);
        using var reader = command.ExecuteReader();

        var midias = new List<Midia>();
        while (reader.Read())
            midias.Add(MapearMidia(reader));

        return midias;
    }

    /* Converte a linha do banco no modelo de mídia correspondente. */
    private static Midia MapearMidia(MySqlDataReader reader)
    {
        var id = reader.GetInt32(0);
        var titulo = reader.GetString(1);
        var tipoMidia = reader.GetString(2);

        return tipoMidia.ToLowerInvariant() switch
        {
            "filme" => new Filme
            {
                Id = id,
                Titulo = titulo,
                TipoMidia = tipoMidia,
                AnoLancamento = LerInteiroObrigatorio(reader, 3, "AnoLancamento")
            },
            "livro" => new Livro
            {
                Id = id,
                Titulo = titulo,
                TipoMidia = tipoMidia,
                Autor = LerTextoObrigatorio(reader, 4, "Autor")
            },
            "serie" => new Serie
            {
                Id = id,
                Titulo = titulo,
                TipoMidia = tipoMidia,
                QuantidadeTemporadas = LerInteiroObrigatorio(reader, 5, "QuantidadeTemporadas")
            },
            _ => throw new InvalidOperationException($"Tipo de mídia desconhecido no banco: {tipoMidia}.")
        };
    }

    private static int LerInteiroObrigatorio(MySqlDataReader reader, int ordinal, string coluna)
    {
        if (reader.IsDBNull(ordinal))
            throw new InvalidOperationException($"A coluna {coluna} está vazia para uma mídia que a exige.");

        return reader.GetInt32(ordinal);
    }

    private static string LerTextoObrigatorio(MySqlDataReader reader, int ordinal, string coluna)
    {
        if (reader.IsDBNull(ordinal))
            throw new InvalidOperationException($"A coluna {coluna} está vazia para uma mídia que a exige.");

        return reader.GetString(ordinal);
    }
}
