FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Universidad.Api/Universidad.Api.csproj", "Universidad.Api/"]
COPY ["Universidad.Application/Universidad.Application.csproj", "Universidad.Application/"]
COPY ["Universidad.Domain/Universidad.Domain.csproj", "Universidad.Domain/"]
COPY ["Universidad.Infrastructure/Universidad.Infrastructure.csproj", "Universidad.Infrastructure/"]
RUN dotnet restore "Universidad.Api/Universidad.Api.csproj"
COPY . .
WORKDIR "/src/Universidad.Api"
RUN dotnet build "./Universidad.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Universidad.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Universidad.Api.dll"]
