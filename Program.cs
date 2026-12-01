using Dapper;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton(sp => NpgsqlDataSource.Create(builder.Configuration.GetConnectionString("Default")!));
var app = builder.Build();

await app.Services.GetRequiredService<NpgsqlDataSource>()
    .CreateCommand(
        @"CREATE TABLE IF NOT EXISTS ITEMS
        (
            ID INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY, 
            NAME TEXT NOT NULL
        )")
    .ExecuteNonQueryAsync();

app.MapGet("/items", async (NpgsqlDataSource db) =>
{
    await using var conn = await db.OpenConnectionAsync();
    return await conn.QueryAsync<Item>("select id, name from items order by id");
});

app.MapPost("/items", async (Item item, NpgsqlDataSource db) =>
{
    await using var conn = await db.OpenConnectionAsync();
    var id = await conn.ExecuteScalarAsync<int>("insert into items(name) values (@Name) returning id", item);
    return Results.Created($"/items/{id}", item with { Id = id });
});

app.Run();

record Item(int Id, string Name);
