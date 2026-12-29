# Neverending Derby

Drive on platforms high above the desert and try not to fall off. Every ten minutes a different vehicle is used.

A SampSharp port of the `derby` example of [open.mp](https://open.mp) by Laronic and AmyrAhmady.

## What it shows

- A vehicle for each player as a child of the player entity, so it is destroyed when the player leaves
- Timers, map objects and a camera which moves with class selection

## Commands

| Command | |
|---|---|
| `/kill` | Start again |

## Running it

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). The open.mp server with the SampSharp component comes with the `SampSharp.Sdk` package, so there is nothing else to install.

```bash
dotnet run --project src/Derby
```

Connect with your open.mp or SA-MP client to `127.0.0.1:7777`. You can also open `Derby.slnx` in Visual Studio or Rider and start debugging. See [the development server](https://sampsharp.net/docs/getting-started/development-server.html) for more options.

## Code

| Folder | Contents |
|---|---|
| `src/Derby/Data` | Spawn and camera locations |
| `src/Derby/Components` | View of a player |
| `src/Derby/Systems` | Arena, class selection and the game |
