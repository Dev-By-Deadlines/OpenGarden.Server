# 🌱 OpenGarden

[![CI](https://github.com/dev-by-deadlines/OpenGarden.Server/actions/workflows/ci.yml/badge.svg)](https://github.com/dev-by-deadlines/OpenGarden.Server/actions/workflows/ci.yml)

**A garden made of pixels.**

One shared canvas, like r/place. You plant a tiny pixel, it grows over time until it fills its whole cell, and you harvest ripe pixels to get seeds for more. Energy limits what you can do, and nobody owns anything.

> 🚧 **Early development.** The server is working: auth, planting, harvesting, energy, chunked world loading and real-time updates.

## How it plays

1. **Jump in as a guest.** No signup. You start with a few seeds of every color.
2. **Plant** a seed to place a pixel on the shared map.
3. **Let it grow.** A new pixel starts small and fills its cell by its ripe time.
4. **Harvest** pixels to collect more seeds. Ripe ones give the most.
5. **Watch your energy.** Every action costs it, and it regenerates over time.
6. **Register** whenever you want a bigger energy cap, faster regeneration, and to keep your progress.

## How it works

- **Shared and unowned.** Any player can harvest any pixel. To replace one, harvest it first.
- **Server-authoritative.** The server validates every action: cell state, energy, seeds and rate limits.
- **Chunked world.** Clients load only the chunks around their view and get live updates for those chunks over SignalR.
- **Growth is client-side.** The server only sends each pixel's ripe time, and every client computes the same growth from it.
- **Tunable.** Game values such as map size, growth time and energy are defaults in code and can be overridden with an optional `game.json`, so balance changes need only a restart. See the [Development Guide](dev/README.md).

## Built with

ASP.NET Core · SignalR · PostgreSQL · Entity Framework Core

Tested with xUnit and Testcontainers against a real PostgreSQL instance. GitHub Actions runs the tests on every push and publishes the server image to GitHub Container Registry.

## Docs

- [Auth Contract](docs/AUTH_CONTRACT.md): How login, guest accounts, and token refresh work.
- [Hub Contract](docs/HUB_CONTRACT.md): SignalR methods, events, and data structures.
- [Development Guide](dev/README.md): Running the published server image and dev setup.

## Run it

Want to try the server without building it? Follow the [Development Guide](dev/README.md).
