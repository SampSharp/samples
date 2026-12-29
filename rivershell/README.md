# Rivershell

A team game on a river: steal the boat of the enemy and bring it back to your own base. The first team with five captures wins the round.

A SampSharp port of the Rivershell game mode by Kye which ships with SA-MP, based on [sample-gm-rivershell](https://github.com/SampSharp/sample-gm-rivershell).

## What it shows

- Teams with their own player classes, and a shared `Teams` service from dependency injection
- Checkpoints, vehicle parameters per player and removing buildings of the game
- State of a player in components, and a timer which lets dead players watch their killer
- A component on the boats which have to be captured, so their events only handle those vehicles

## Running it

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). The open.mp server with the SampSharp component comes with the `SampSharp.Sdk` package, so there is nothing else to install.

```bash
dotnet run --project src/Rivershell
```

Connect with your open.mp or SA-MP client to `127.0.0.1:7777`. You can also open `Rivershell.slnx` in Visual Studio or Rider and start debugging. See [the development server](https://sampsharp.net/docs/getting-started/development-server.html) for more options.

## Code

| Folder | Contents |
|---|---|
| `src/Rivershell/Data` | Settings and teams |
| `src/Rivershell/Components` | State of a player |
| `src/Rivershell/Systems` | Classes, map objects, vehicles, objective, respawning and resupplying |
