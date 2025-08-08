# Etapa base: Imagen ligera para ejecución
FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base
WORKDIR /app
EXPOSE 80

# Etapa build: Restaura y compila
FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
COPY ["FondosApi.WebApi/FondosApi.WebApi.csproj", "FondosApi.WebApi/"]
COPY ["FondosApi.Application/FondosApi.Application.csproj", "FondosApi.Application/"]
COPY ["FondosApi.Infrastructure/FondosApi.Infrastructure.csproj", "FondosApi.Infrastructure/"]
COPY ["FondosApi.Core/FondosApi.Core.csproj", "FondosApi.Core/"]
RUN dotnet restore "FondosApi.WebApi/FondosApi.WebApi.csproj"

# Copia el resto del código y publica
COPY . .
RUN dotnet publish "FondosApi.WebApi.csproj" -c Release -o /app/publish

# Etapa final: Copia los archivos publicados
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "FondosApi.WebApi.dll"]