FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY TicketingSystem.Api/TicketingSystem.Api.csproj TicketingSystem.Api/
RUN dotnet restore TicketingSystem.Api/TicketingSystem.Api.csproj
COPY . .
RUN dotnet publish TicketingSystem.Api/TicketingSystem.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:5000
EXPOSE 5000
ENTRYPOINT ["dotnet", "TicketingSystem.Api.dll"]
