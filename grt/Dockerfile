FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy all project files
COPY ["GrtTorchBearer.API.csproj", "."]
COPY ["../GrtTorchBearer.Core/GrtTorchBearer.Core.csproj", "../GrtTorchBearer.Core/"]
COPY ["../GrtTorchBearer.Infrastructure/GrtTorchBearer.Infrastructure.csproj", "../GrtTorchBearer.Infrastructure/"]

# Restore all dependencies
RUN dotnet restore "GrtTorchBearer.API.csproj"

COPY . .
WORKDIR "/src"
RUN dotnet build "GrtTorchBearer.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "GrtTorchBearer.API.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=publish /app/publish .
EXPOSE 5000
ENTRYPOINT ["dotnet", "GrtTorchBearer.API.dll"]