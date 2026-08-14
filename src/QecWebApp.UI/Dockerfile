FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

ENV ASPNETCORE_URLS=http://+:8080

USER app
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG configuration=Release
WORKDIR /src
COPY ["src/QecWebApp.UI/QecWebApp.UI.csproj", "src/QecWebApp.UI/"]
RUN dotnet restore "src/QecWebApp.UI/QecWebApp.UI.csproj"
COPY . .
WORKDIR "/src/src/QecWebApp.UI"
RUN dotnet build "QecWebApp.UI.csproj" -c $configuration -o /app/build

FROM build AS publish
ARG configuration=Release
RUN dotnet publish "QecWebApp.UI.csproj" -c $configuration -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "QecWebApp.UI.dll"]
