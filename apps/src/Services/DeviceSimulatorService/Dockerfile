FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Services/DeviceSimulatorService ./Services/DeviceSimulatorService
COPY Shared ./Shared
WORKDIR /src/Services/DeviceSimulatorService
RUN rm -rf obj bin
RUN dotnet restore "DeviceSimulatorService.csproj"
RUN dotnet publish "DeviceSimulatorService.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "DeviceSimulatorService.dll"]
