FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["RickAndMortyBackend.Api/RickAndMortyBackend.Api.csproj", "RickAndMortyBackend.Api/"]
RUN dotnet restore "RickAndMortyBackend.Api/RickAndMortyBackend.Api.csproj"
COPY . .
WORKDIR "/src/RickAndMortyBackend.Api"
RUN dotnet publish "RickAndMortyBackend.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "RickAndMortyBackend.Api.dll"]