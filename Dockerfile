FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["SmartKidsGuard.API/SmartKidsGuard.API.csproj", "SmartKidsGuard.API/"]
COPY ["SmartKidsGuard.Core/SmartKidsGuard.Core.csproj", "SmartKidsGuard.Core/"]
COPY ["SmartKidsGuard.Repository/SmartKidsGuard.Repository.csproj", "SmartKidsGuard.Repository/"]
COPY ["SmartKidsGuard.Services/SmartKidsGuard.Service.csproj", "SmartKidsGuard.Services/"]
RUN dotnet restore "SmartKidsGuard.API/SmartKidsGuard.API.csproj"

COPY . .
RUN dotnet publish "SmartKidsGuard.API/SmartKidsGuard.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "SmartKidsGuard.API.dll"]