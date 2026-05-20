FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["src/TaskManager.API/TaskManager.API.csproj", "TaskManager.API/"]
COPY ["src/TaskManager.Application/TaskManager.Application.csproj", "TaskManager.Application/"]
COPY ["src/TaskManager.Domain/TaskManager.Domain.csproj", "TaskManager.Domain/"]
COPY ["src/TaskManager.Infrastructure/TaskManager.Infrastructure.csproj", "TaskManager.Infrastructure/"]

RUN dotnet restore "TaskManager.API/TaskManager.API.csproj"

COPY src/ .

RUN dotnet build "TaskManager.API/TaskManager.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "TaskManager.API/TaskManager.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TaskManager.API.dll"]
