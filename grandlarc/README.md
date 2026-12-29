# Grand Larceny

Pick Los Santos, San Fierro or Las Venturas and live there: a freeroam game mode with vehicles all over San Andreas, a real time clock and shops on the radar.

A SampSharp port of the Grand Larceny game mode which ships with SA-MP, based on [sample-ecs-grandlarc](https://github.com/SampSharp/sample-ecs-grandlarc).

## What it shows

- A city selection screen with spectator camera, keys and text draws, before the normal class selection
- Loading vehicles from files in `scriptfiles`
- Map icons, chat bubbles, money and a `/me` command

## Commands

| Command | |
|---|---|
| `/me <action>` | Show an action above your head |

## Running it

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). The open.mp server with the SampSharp component comes with the `SampSharp.Sdk` package, so there is nothing else to install.

```bash
dotnet run --project src/GrandLarceny
```

Connect with your open.mp or SA-MP client to `127.0.0.1:7777`. You can also open `GrandLarceny.slnx` in Visual Studio or Rider and start debugging. See [the development server](https://sampsharp.net/docs/getting-started/development-server.html) for more options.

## Code

| Folder | Contents |
|---|---|
| `src/GrandLarceny/Data` | Cities, spawn locations and the vehicle file reader |
| `src/GrandLarceny/Components` | State of a player |
| `src/GrandLarceny/Systems` | City and class selection, players, chat, clock, map icons and vehicles |
| `src/GrandLarceny/openmp/scriptfiles` | Vehicle locations, copied to the server on every build |

The files with vehicle locations come from the SA-MP server package.
