FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies
COPY ["TalentoPlus.Api/TalentoPlus.Api.csproj", "TalentoPlus.Api/"]
RUN dotnet restore "TalentoPlus.Api/TalentoPlus.Api.csproj"

# Copy everything else and build
COPY . .
WORKDIR "/src/TalentoPlus.Api"
RUN dotnet build "TalentoPlus.Api.csproj" -c Release -o /app/build

# Publish
FROM build AS publish
RUN dotnet publish "TalentoPlus.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Final stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=publish /app/publish .

# Expose port
EXPOSE 8080

ENTRYPOINT ["dotnet", "TalentoPlus.Api.dll"]
