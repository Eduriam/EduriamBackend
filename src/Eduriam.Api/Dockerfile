FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Directory.Build.props", "."]
COPY ["Directory.Packages.props", "."]
COPY ["src/Aspire.ServiceDefaults/Aspire.ServiceDefaults.csproj", "src/Aspire.ServiceDefaults/"]
COPY ["src/Eduriam.Api/Eduriam.Api.csproj", "src/Eduriam.Api/"]
COPY ["src/Eduriam.Application/Eduriam.Application.csproj", "src/Eduriam.Application/"]
COPY ["src/Eduriam.Data/Eduriam.Data.csproj", "src/Eduriam.Data/"]
COPY ["src/Eduriam.Resources/Eduriam.Resources.csproj", "src/Eduriam.Resources/"]
RUN dotnet restore "src/Eduriam.Api/Eduriam.Api.csproj"
COPY . .
WORKDIR "/src/src/Eduriam.Api"
RUN dotnet build "Eduriam.Api.csproj" -c Release -o /app/build

FROM build AS publish
WORKDIR "/src/src/Eduriam.Api"
RUN dotnet publish "Eduriam.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Eduriam.Api.dll"]
