FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Services/TelemetryGateway ./Services/TelemetryGateway
COPY Shared ./Shared
WORKDIR /src/Services/TelemetryGateway
RUN rm -rf obj bin
RUN dotnet restore "TelemetryGateway.csproj"
RUN dotnet publish "TelemetryGateway.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "TelemetryGateway.dll"]
