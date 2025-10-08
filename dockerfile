FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["WebLogin.csproj", "./"]
RUN dotnet restore "./WebLogin.csproj"
COPY . .
RUN dotnet publish "WebLogin.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
#sql config 
ENV ASPNETCORE_ENVIRONMENT=Docker
#expose app to port 
ENV ASPNETCORE_URLS="http://+:80"
#run the app
ENTRYPOINT ["dotnet", "WebLogin.dll"]
