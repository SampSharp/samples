# Docker

How to put a SampSharp game mode in a Docker image. The game mode itself does next to nothing: the [`Dockerfile`](Dockerfile) is the point.

The image is built on `ghcr.io/ikkentim/sampsharp`, which contains the x64 open.mp server and the SampSharp component for `linux/amd64`. It has no .NET runtime, so the Dockerfile adds the one the game mode targets.

## Running it

You only need [Docker](https://docs.docker.com/get-docker/). In this folder:

```bash
docker build -t sampsharp-sample .
```

```bash
docker run -it -p 7777:7777/udp sampsharp-sample
```

Connect with your open.mp or SA-MP client to `127.0.0.1:7777`.

## Using it for your own game mode

1. Copy `Dockerfile`, `.dockerignore` and `config.json` next to your project.
2. Change `DockerSample` in the `Dockerfile` and `config.json` to the name of your project, and the paths to where your code is.
3. Set `SAMPSHARP_VERSION` to the version of your `SampSharp.Sdk` package, as the component and the libraries have to be compatible.

Data which your game mode writes to `scriptfiles` is lost with the container. Mount a volume to keep it:

```bash
docker run -it -p 7777:7777/udp -v sampsharp-data:/server/scriptfiles sampsharp-sample
```

See [deployment](https://sampsharp.net/docs/host-configuration/deployment.html) for bans, extra components, image tags and running as an unprivileged user.

You can also run the game mode without Docker, with `dotnet run --project src/DockerSample`.
