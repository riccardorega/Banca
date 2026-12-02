FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copia configurazione NuGet e pacchetti locali
COPY ["microservizi/banca-conti/NuGet.config", "microservizi/banca-conti/"]
COPY ["microservizi/banca-conti/.nupkgs/", "microservizi/banca-conti/.nupkgs/"]

# Copia i csproj dei progetti effettivamente referenziati (rimosso Banca.Conti.Shared se ora è un pacchetto NuGet)
COPY ["microservizi/banca-conti/Banca.Conti.Api/Banca.Conti.Api.csproj", "microservizi/banca-conti/Banca.Conti.Api/"]
COPY ["microservizi/banca-conti/Banca.Conti.Business/Banca.Conti.Business.csproj", "microservizi/banca-conti/Banca.Conti.Business/"]
COPY ["microservizi/banca-conti/Banca.Conti.Repository/Banca.Conti.Repository.csproj", "microservizi/banca-conti/Banca.Conti.Repository/"]

RUN dotnet restore "microservizi/banca-conti/Banca.Conti.Api/Banca.Conti.Api.csproj" --configfile "microservizi/banca-conti/NuGet.config"
COPY . .
WORKDIR "/src/microservizi/banca-conti/Banca.Conti.Api"
RUN dotnet build "Banca.Conti.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Banca.Conti.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Banca.Conti.Api.dll"]