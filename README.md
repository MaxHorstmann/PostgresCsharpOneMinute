# PostgresCsharpOneMinute
Reviving my "one minute max idea - quickly spin up a C# / Postgres app

A minimal ASP.NET (.NET 10) JSON API backed by Postgres, using Npgsql and Dapper. The whole app is `Program.cs`.

## Run

Requires Docker. No local .NET SDK needed.

```sh
docker compose up --build
```

This starts Postgres (port 5432) and the app (port 8080). The `countries` and `items` tables are created automatically on startup, and `countries` is seeded with 1 = USA, 2 = Germany, 3 = Brazil.

Table creation uses `create table if not exists`, so it never alters an existing table. After changing the schema in `Program.cs`, reset the database with `docker compose down -v`.

## API

- `GET /items` returns all items with their country name.
- `POST /items` creates an item from `{"name": "...", "countryId": <id>}` and returns the new id. An unknown `countryId` fails the foreign key check (HTTP 500).

## Try it

```sh
curl -i -X POST localhost:8080/items -H 'Content-Type: application/json' -d '{"name":"hello","countryId":2}'
curl localhost:8080/items
```

`-i` shows the status line and headers (`201 Created` and a `Location` header), which is useful because the response body is only the new id.

## Connect a DB client (e.g. DBeaver)

Host `localhost`, port `5432`, database `app`, user `postgres`, password `pw`.

## Stop

```sh
docker compose down      # keep the data
docker compose down -v   # also delete the data volume
```
