FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj files and restore dependencies
COPY ["src/FeeService.API/FeeService.API.csproj", "FeeService.API/"]
COPY ["src/FeeService.Application/FeeService.Application.csproj", "FeeService.Application/"]
COPY ["src/FeeService.Domain/FeeService.Domain.csproj", "FeeService.Domain/"]
COPY ["src/FeeService.Infrastructure/FeeService.Infrastructure.csproj", "FeeService.Infrastructure/"]

RUN dotnet restore "FeeService.API/FeeService.API.csproj"

# Copy everything else and build
COPY src/ .
WORKDIR "/src/FeeService.API"
RUN dotnet build "FeeService.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "FeeService.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "FeeService.API.dll"]
