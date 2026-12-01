using Npgsql;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton(sp => NpgsqlDataSource.Create(builder.Configuration.GetConnectionString("Default")!));
var app = builder.Build();

await app.Services.GetRequiredService<NpgsqlDataSource>()
    .CreateCommand("create table if not exists items(id int generated always as identity primary key, name text not null)")
    .ExecuteNonQueryAsync();

app.MapGet("/items", GetItems);

app.MapPost("/items", async (Item item, NpgsqlDataSource db) =>
{
    await using var cmd = db.CreateCommand("insert into items(name) values ($1) returning id");
    cmd.Parameters.AddWithValue(item.Name);
    var id = (int)(await cmd.ExecuteScalarAsync())!;
    return Results.Created($"/items/{id}", item with { Id = id });
});

app.Run();

static async IAsyncEnumerable<Item> GetItems(NpgsqlDataSource db)
{
    await using var cmd = db.CreateCommand("select id, name from items order by id");
    await using var r = await cmd.ExecuteReaderAsync();
    while (await r.ReadAsync()) yield return new(r.GetInt32(0), r.GetString(1));
}

record Item(int Id, string Name);
