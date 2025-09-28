#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Eduriam.Api/Eduriam.Api.csproj", "Eduriam.Api/"]
COPY ["Eduriam.Application/Eduriam.Application.csproj", "Eduriam.Application/"]
COPY ["Eduriam.Data/Eduriam.Data.csproj", "Eduriam.Data/"]
RUN dotnet restore "Eduriam.Api/Eduriam.Api.csproj"
COPY . .
WORKDIR "/src/Eduriam.Api"
RUN dotnet build "Eduriam.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Eduriam.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Eduriam.Api.dll"]
