using CineReview.Models;
using MySqlConnector;

namespace CineReview.Services;

class MySQLReviewService(string connectionString) : IReviewService
{
    private readonly string _connectionString = connectionString;

    /* Salva a avaliação ligada à mídia e retorna o ID gerado pelo banco. */
    public Review AvaliarMidia(Midia midia, int nota, string desc)
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        using var command = new MySqlCommand(
            "INSERT INTO Reviews (Nota, Descricao, MidiaId) VALUES (@nota, @descricao, @midiaId)",
            connection);
        command.Parameters.AddWithValue("@nota", nota);
        command.Parameters.AddWithValue("@descricao", desc);
        command.Parameters.AddWithValue("@midiaId", midia.Id);
        command.ExecuteNonQuery();

        using var idCommand = new MySqlCommand("SELECT LAST_INSERT_ID()", connection);
        return new Review
        {
            Id = Convert.ToInt32(idCommand.ExecuteScalar()),
            Nota = nota,
            Descricao = desc,
            MidiaId = midia.Id
        };
    }

    /* Busca as avaliações da mídia em ordem de cadastro. */
    public List<Review> PegarReviewsDaMidia(Midia midia)
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        using var command = new MySqlCommand(
            "SELECT Id, Nota, Descricao, MidiaId FROM Reviews WHERE MidiaId = @midiaId ORDER BY Id",
            connection);
        command.Parameters.AddWithValue("@midiaId", midia.Id);

        using var reader = command.ExecuteReader();
        var reviews = new List<Review>();

        while (reader.Read())
        {
            reviews.Add(new Review
            {
                Id = reader.GetInt32(0),
                Nota = reader.GetInt32(1),
                Descricao = reader.GetString(2),
                MidiaId = reader.GetInt32(3)
            });
        }

        return reviews;
    }
}
