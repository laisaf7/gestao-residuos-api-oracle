# API EcoCiclo em .NET 8. Build a partir da pasta dotnet/:  docker build -t ecociclo-api .

# ---------- Etapa 1: build com o SDK ----------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
# Restaura antes de copiar o codigo: a camada de pacotes fica em cache
COPY EcoCiclo.Api/EcoCiclo.Api.csproj EcoCiclo.Api/
RUN dotnet restore EcoCiclo.Api/EcoCiclo.Api.csproj
COPY EcoCiclo.Api/ EcoCiclo.Api/
RUN dotnet publish EcoCiclo.Api/EcoCiclo.Api.csproj -c Release -o /app --no-restore

# ---------- Etapa 2: so o runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
# Usuario sem privilegios que ja vem na imagem oficial
USER $APP_UID
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "EcoCiclo.Api.dll"]
