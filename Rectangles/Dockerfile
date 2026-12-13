# Build:  docker build -f Rectangles/Dockerfile -t rectangles-api .   (run from the repository root)
# Run:    docker run -p 8080:8080 -e ConnectionStrings__DefaultConnection="<connection string>" rectangles-api

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Rectangles/Rectangles.csproj", "Rectangles/"]
RUN dotnet restore "./Rectangles/Rectangles.csproj"
COPY . .
WORKDIR "/src/Rectangles"
RUN dotnet build "./Rectangles.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Rectangles.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Rectangles.dll"]
