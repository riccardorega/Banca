FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copia configurazione NuGet e pacchetti locali dalla root della solution
COPY ["microservizi/banca-transazioni/NuGet.config", "microservizi/banca-transazioni/"]
COPY ["microservizi/banca-transazioni/.nupkgs/", "microservizi/banca-transazioni/.nupkgs/"]

# Copia i csproj dei progetti effettivamente referenziati (rimosso Banca.Transazioni.Shared se ora è un pacchetto NuGet)
COPY ["microservizi/banca-transazioni/Banca.Transazioni.Api/Banca.Transazioni.Api.csproj", "microservizi/banca-transazioni/Banca.Transazioni.Api/"]
COPY ["microservizi/banca-transazioni/Banca.Transazioni.Business/Banca.Transazioni.Business.csproj", "microservizi/banca-transazioni/Banca.Transazioni.Business/"]
COPY ["microservizi/banca-transazioni/Banca.Transazioni.Repository/Banca.Transazioni.Repository.csproj", "microservizi/banca-transazioni/Banca.Transazioni.Repository/"]

RUN dotnet restore "microservizi/banca-transazioni/Banca.Transazioni.Api/Banca.Transazioni.Api.csproj" --configfile "microservizi/banca-transazioni/NuGet.config"
COPY . .
WORKDIR "/src/microservizi/banca-transazioni/Banca.Transazioni.Api"
RUN dotnet build "Banca.Transazioni.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Banca.Transazioni.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Banca.Transazioni.Api.dll"]