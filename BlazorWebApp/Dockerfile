FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 5000
EXPOSE 5001

ARG APP_UID=1000
RUN adduser --disabled-password --gecos "" appuser && \
    usermod -u $APP_UID appuser

RUN mkdir -p /config/arduino && \
    chown -R appuser:appuser /config/arduino

USER root
RUN chmod 1777 /tmp
USER appuser

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["BlazorWebApp/BlazorWebApp.csproj", "BlazorWebApp/"]
RUN dotnet restore "BlazorWebApp/BlazorWebApp.csproj"
COPY . .
WORKDIR "/src/BlazorWebApp"
RUN dotnet build "./BlazorWebApp.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./BlazorWebApp.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BlazorWebApp.dll"]
