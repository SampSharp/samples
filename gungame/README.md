# Gun Game

Every three kills give you the next weapon. A kill with the knife sends your victim back one weapon. The first player to get past the Desert Eagle wins the round.

A SampSharp port of the `gungame` example of [open.mp](https://open.mp), originally made by NotUnlikeTheWaves, with contributions of AmyrAhmady.

## What it shows

- Progress of a player in a component
- Spectating your killer and respawning with a key
- Damage, game texts and a round which restarts without restarting the server

## Running it

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). The open.mp server with the SampSharp component comes with the `SampSharp.Sdk` package, so there is nothing else to install.

```bash
dotnet run --project src/GunGame
```

Connect with your open.mp or SA-MP client to `127.0.0.1:7777`. You can also open `GunGame.slnx` in Visual Studio or Rider and start debugging. See [the development server](https://sampsharp.net/docs/getting-started/development-server.html) for more options.

## Code

| File | Contents |
|---|---|
| `src/GunGame/Components/GunGameComponent.cs` | Level and kills of a player |
| `src/GunGame/Systems/GunGameSystem.cs` | The game |
