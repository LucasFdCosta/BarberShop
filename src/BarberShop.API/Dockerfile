# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/BarberShop.API/BarberShop.API.csproj", "src/BarberShop.API/"]
COPY ["src/BarberShop.Application/BarberShop.Application.csproj", "src/BarberShop.Application/"]
COPY ["src/BarberShop.Communication/BarberShop.Communication.csproj", "src/BarberShop.Communication/"]
COPY ["src/BarberShop.Domain/BarberShop.Domain.csproj", "src/BarberShop.Domain/"]
COPY ["src/BarberShop.Exception/BarberShop.Exception.csproj", "src/BarberShop.Exception/"]
COPY ["src/BarberShop.Infrastructure/BarberShop.Infrastructure.csproj", "src/BarberShop.Infrastructure/"]
RUN dotnet restore "./src/BarberShop.API/BarberShop.API.csproj"
COPY . .
WORKDIR "/src/src/BarberShop.API"
RUN dotnet build "./BarberShop.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./BarberShop.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BarberShop.API.dll"]