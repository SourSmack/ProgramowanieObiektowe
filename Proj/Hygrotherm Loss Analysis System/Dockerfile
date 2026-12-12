FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY . .
RUN dotnet publish "src/Hygrotherm.UI.ConsoleApp/Hygrotherm.UI.ConsoleApp.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
# baza SQLite trafia do katalogu roboczego; zamontuj wolumen na /app/data, żeby ją zachować
WORKDIR /app/data
ENTRYPOINT ["dotnet", "/app/Hygrotherm.UI.ConsoleApp.dll"]
