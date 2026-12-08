using CineReview.Services;  
using MySqlConnector;

namespace CineReview;

class Program 
{
    public static void Main()
    {
        /* Pega a senha local do .env para não deixar ela escrita no código. */
        DotNetEnv.Env.Load();

        var password = Environment.GetEnvironmentVariable("PASSWORD_MYSQL")
            ?? throw new InvalidOperationException("A variável PASSWORD_MYSQL não foi encontrada.");

        var connectionString = new MySqlConnectionStringBuilder
        {
            Server = "localhost",
            Port = 3306,
            Database = "cinereview",
            UserID = "root",
            Password = password
        }.ConnectionString;

        /* Troca os serviços em memória pelos que leem e gravam no MySQL. */
        IMidiaService midiaService = new MySQLMidiaService(connectionString);
        IReviewService reviewService = new MySQLReviewService(connectionString);

        var app = new Application(midiaService, reviewService);
        app.Run();
    }
}
