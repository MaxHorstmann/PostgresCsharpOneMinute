# PostgresCsharpOneMinute
Reviving my "one minute max idea - quickly spin up a C# / Postgres app

A minimal ASP.NET (.NET 10) JSON API backed by Postgres, using raw Npgsql. The whole app is `Program.cs`.

## Run

Requires Docker. No local .NET SDK needed.

```sh
docker compose up --build
```

This starts Postgres (port 5432) and the app (port 8080). The `items` table is created automatically on startup.

## Try it

```sh
curl -X POST localhost:8080/items -H 'Content-Type: application/json' -d '{"name":"hello"}'
curl localhost:8080/items
```

## Connect a DB client (e.g. DBeaver)

Host `localhost`, port `5432`, database `app`, user `postgres`, password `pw`.

## Stop

```sh
docker compose down      # keep the data
docker compose down -v   # also delete the data volume
```
