# Dunno

A CLI for saving shell commands that are easy to forget, with a description and tags, so there's no need to google them again.

.NET 10, SQLite, Dapper.

## Try it

```bash
dotnet run --project Dunno.Cli -- add docker --args "ps -a" --desc "all containers, even stopped" --tags "docker,containers"
dotnet run --project Dunno.Cli -- list
dotnet run --project Dunno.Cli -- list docker
dotnet run --project Dunno.Cli -- list tag docker
dotnet run --project Dunno.Cli -- tag
```

Output:

```
1. docker ps -a
   all containers, even stopped
   #docker #containers
```

The database is created automatically at `~/.local/share/dunno/dunno.db`. Set `DUNNO_DB` to put it somewhere else.

## Web API

The same binary can also run as a small web API:

```bash
dotnet run --project Dunno.Cli -- serve
```

It listens on `http://localhost:5080`. Use `--urls` to change that:

```bash
dotnet run --project Dunno.Cli -- serve --urls http://localhost:8080
```

### `GET /api/commands`

Returns all saved commands. Add `?tag=<name>` to return only commands with that tag (case-insensitive).

```bash
curl "localhost:5080/api/commands"
curl "localhost:5080/api/commands?tag=docker"
```

```json
[
  {
    "id": 1,
    "executable": "docker",
    "arguments": "ps -a",
    "fullCommand": "docker ps -a",
    "description": "all containers, even stopped",
    "createdAt": "2026-12-03T15:28:54",
    "tags": ["docker", "containers"]
  }
]
```

An unknown tag returns `200` with an empty array.

## Web UI

A small React frontend lives in `Dunno.Web`. It needs Node.js and talks to the API above, so start `serve` first:

```bash
dotnet run --project Dunno.Cli -- serve
```

Then, in a second terminal:

```bash
cd Dunno.Web
npm install
npm run dev
```

Open the URL Vite prints (usually `http://localhost:5173`). In dev mode, Vite proxies `/api` to `http://localhost:5080`. If you run `serve` with a different `--urls`, update the proxy in `Dunno.Web/vite.config.ts`.

To type-check and build the frontend into `Dunno.Web/dist`:

```bash
npm run build
```

`serve` does not host the built frontend. It only serves the API.

## Tests

```bash
dotnet test
```
