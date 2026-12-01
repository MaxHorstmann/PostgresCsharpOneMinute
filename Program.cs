using Dapper;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton(sp => NpgsqlDataSource.Create(builder.Configuration.GetConnectionString("Default")!));
var app = builder.Build();

var createTableCommands = new []
    {   
        @"CREATE TABLE IF NOT EXISTS Countries
        (
            Id INT PRIMARY KEY, 
            Name TEXT NOT NULL
        )",  
        @"INSERT INTO Countries (Id, Name) VALUES (1, 'USA') ON CONFLICT (Id) DO NOTHING",      
        @"INSERT INTO Countries (Id, Name) VALUES (2, 'Germany') ON CONFLICT (Id) DO NOTHING",      
        @"INSERT INTO Countries (Id, Name) VALUES (3, 'Brazil') ON CONFLICT (Id) DO NOTHING",      
        @"CREATE TABLE IF NOT EXISTS Items
        (
            Id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY, 
            Name TEXT NOT NULL,
            CountryId INT NOT NULL REFERENCES Countries(Id)
        )"
    };

foreach (var createTableCommand in createTableCommands)
{
    await app.Services.GetRequiredService<NpgsqlDataSource>()
        .CreateCommand(createTableCommand)
        .ExecuteNonQueryAsync();
}

app.MapGet("/items", async (NpgsqlDataSource db) =>
{
    await using var conn = await db.OpenConnectionAsync();
    return await conn.QueryAsync<Item>(
        @"SELECT Items.Id, Items.Name Name, Countries.Name Country 
         FROM Items 
         JOIN Countries ON Items.CountryId = Countries.Id
         ORDER BY Id"
        );
});

app.MapGet("/countries", async (NpgsqlDataSource db) => {
    await using var conn = await db.OpenConnectionAsync();
    return await conn.QueryAsync<Country>(@"SELECT Id, Name FROM Countries ORDER BY Id");
});

app.MapPost("/items", async (NewItem newItem, NpgsqlDataSource db) =>
{
    await using var conn = await db.OpenConnectionAsync();
    var id = await conn.ExecuteScalarAsync<int>("INSERT INTO Items(Name, CountryId) values (@Name, @CountryId) returning Id", newItem);
    return Results.Created($"/items/{id}", new { id });
});

app.Run();

record Item(int Id, string Name, string Country);
record NewItem(string Name, int CountryId);
record Country(int Id, string Name);
