FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY RPSGame/RPSGame.csproj RPSGame/
RUN dotnet restore RPSGame/RPSGame.csproj

COPY . .
WORKDIR /src/RPSGame
RUN dotnet publish RPSGame.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://0.0.0.0:${PORT:-8080}
EXPOSE 8080

ENTRYPOINT ["dotnet", "RPSGame.dll"]
