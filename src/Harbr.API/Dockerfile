FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/Harbr.API/Harbr.API.csproj", "src/Harbr.API/"]
COPY ["src/Harbr.Application/Harbr.Application.csproj", "src/Harbr.Application/"]
COPY ["src/Harbr.Domain/Harbr.Domain.csproj", "src/Harbr.Domain/"]
COPY ["src/Harbr.Infrastructure/Harbr.Infrastructure.csproj", "src/Harbr.Infrastructure/"]

RUN dotnet restore "src/Harbr.API/Harbr.API.csproj"

COPY . .

RUN dotnet publish "src/Harbr.API/Harbr.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Harbr.API.dll"]
