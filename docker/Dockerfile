# The version has to match the SampSharp.Sdk package version in the project file
ARG SAMPSHARP_VERSION=1.0.0-prerelease3

# Build the game mode
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/DockerSample/DockerSample.csproj ./
RUN dotnet restore
COPY src/DockerSample/ ./
RUN dotnet publish -c Release -o /publish --no-restore

# The SampSharp image has no .NET runtime, take it from Microsoft's image
FROM --platform=linux/amd64 mcr.microsoft.com/dotnet/runtime:10.0 AS dotnet

# The open.mp server with the SampSharp component
FROM --platform=linux/amd64 ghcr.io/ikkentim/sampsharp:${SAMPSHARP_VERSION}
COPY --from=dotnet /usr/share/dotnet /usr/share/dotnet
COPY --from=build /publish gamemode
COPY config.json .
