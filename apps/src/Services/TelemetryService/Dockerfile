FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Services/TelemetryService ./Services/TelemetryService
COPY Shared ./Shared
WORKDIR /src/Services/TelemetryService
RUN rm -rf obj bin
RUN dotnet restore "TelemetryService.csproj"
RUN dotnet publish "TelemetryService.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "TelemetryService.dll"]
