# Simple TDM

A team deathmatch which moves to the next of three indoor maps every five minutes. Earn money with kills and spend it in the weapon shop.

A SampSharp port of the `simpletdm` example of [open.mp](https://open.mp) by BrunoBM16 and AmyrAhmady.

## What it shows

- Teams, spawns in interiors and a countdown on a text draw
- Message and list dialogs with `async`/`await`
- Money and player commands

## Commands

| Command | |
|---|---|
| `/help` | List the commands |
| `/shop` | Buy a weapon |
| `/kill` | Kill yourself |

## Running it

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). The open.mp server with the SampSharp component comes with the `SampSharp.Sdk` package, so there is nothing else to install.

```bash
dotnet run --project src/SimpleTdm
```

Connect with your open.mp or SA-MP client to `127.0.0.1:7777`. You can also open `SimpleTdm.slnx` in Visual Studio or Rider and start debugging. See [the development server](https://sampsharp.net/docs/getting-started/development-server.html) for more options.

## Code

| Folder | Contents |
|---|---|
| `src/SimpleTdm/Data` | Maps and teams |
| `src/SimpleTdm/Systems` | The match and the commands |
