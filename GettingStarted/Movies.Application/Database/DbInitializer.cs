using Dapper;

namespace Movies.Application.Database;

public class DbInitializer
{
    private readonly IDbConnectionFactory _dbConnectionFactory;

    public DbInitializer(IDbConnectionFactory dbConnectionFactory)
    {
        _dbConnectionFactory = dbConnectionFactory;
    }

    public async Task InitializeAsync()
    {
        using var connection = await _dbConnectionFactory.CreateConnectionAsync();

        await CreateMoviesTableAsync(connection);
        await CreateGenresTableAsync(connection);
        await CreateRatingsTableAsync(connection);
        await CreateIndexesAsync(connection);
    }

    private static async Task CreateMoviesTableAsync(System.Data.IDbConnection connection)
    {
        await connection.ExecuteAsync("""
            CREATE TABLE IF NOT EXISTS Movies (
                Id UUID PRIMARY KEY,
                Title TEXT NOT NULL,
                Slug TEXT NOT NULL,
                YearOFRelease INT NOT NULL
            );
        """);
    }

    private static async Task CreateGenresTableAsync(System.Data.IDbConnection connection)
    {
        await connection.ExecuteAsync("""
            CREATE TABLE IF NOT EXISTS Genres (
                MovieId UUID REFERENCES Movies(Id),
                Name TEXT NOT NULL
            );
        """);
    }

    private static async Task CreateRatingsTableAsync(System.Data.IDbConnection connection)
    {
        await connection.ExecuteAsync("""
            CREATE TABLE IF NOT EXISTS Ratings (
                UserId UUID,
                MovieId UUID REFERENCES Movies(Id),
                Rating INTEGER NOT NULL,
                PRIMARY KEY (UserId, MovieId)
            );
        """);
    }

    private static async Task CreateIndexesAsync(System.Data.IDbConnection connection)
    {
        await connection.ExecuteAsync("""
            CREATE UNIQUE INDEX CONCURRENTLY IF NOT EXISTS Movies_Slug_IDX
            ON Movies (Slug);
        """);
    }
}
