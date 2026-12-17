 Đổi phiên bản cho khớp TargetFramework (net8.0 -> 8.0, net10.0 -> 10.0)
ARG DOTNET_VERSION=8.0

FROM mcr.microsoft.com/dotnet/sdk:${DOTNET_VERSION} AS build
# Đường dẫn tới file .csproj của API
ARG PROJECT=src/VCC.Api/VCC.Api.csproj
WORKDIR /source
COPY . .
RUN dotnet publish "$PROJECT" -c Release -o /app /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:${DOTNET_VERSION} AS final
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "VCC.Api.dll"]
