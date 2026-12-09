FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /App

COPY . ./
RUN dotnet restore
RUN dotnet publish -c Release -o out

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /App

COPY --from=build /App/out .

ENV ASPNETCORE_HTTP_PORTS=8081
EXPOSE 8081

ENTRYPOINT ["dotnet", "CommandService.dll"]
