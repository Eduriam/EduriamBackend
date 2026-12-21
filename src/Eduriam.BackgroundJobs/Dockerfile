FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG TARGETARCH
WORKDIR /src
COPY Directory.Build.props Directory.Packages.props ./
COPY src/Eduriam.BackgroundJobs/Eduriam.BackgroundJobs.csproj src/Eduriam.BackgroundJobs/
COPY src/Eduriam.Notifications/Eduriam.Notifications.csproj src/Eduriam.Notifications/
RUN dotnet restore src/Eduriam.BackgroundJobs/Eduriam.BackgroundJobs.csproj -a "$TARGETARCH"
COPY . .
RUN dotnet publish src/Eduriam.BackgroundJobs/Eduriam.BackgroundJobs.csproj -c Release -a "$TARGETARCH" -o /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY deploy/healthcheck.sh /app/healthcheck.sh
COPY --from=build /app/publish .
ENV PORT=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Eduriam.BackgroundJobs.dll"]
