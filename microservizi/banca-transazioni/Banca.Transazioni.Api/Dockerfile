FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG NUGET_USER
ARG NUGET_TOKEN
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["microservizi/banca-transazioni/NuGet.config", "."]
COPY ["microservizi/banca-transazioni/Banca.Transazioni.Api/Banca.Transazioni.Api.csproj", "microservizi/banca-transazioni/Banca.Transazioni.Api/"]
COPY ["microservizi/banca-transazioni/Banca.Transazioni.Business/Banca.Transazioni.Business.csproj", "microservizi/banca-transazioni/Banca.Transazioni.Business/"]
COPY ["microservizi/banca-transazioni/Banca.Transazioni.Repository/Banca.Transazioni.Repository.csproj", "microservizi/banca-transazioni/Banca.Transazioni.Repository/"]
RUN dotnet restore "microservizi/banca-transazioni/Banca.Transazioni.Api/Banca.Transazioni.Api.csproj"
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