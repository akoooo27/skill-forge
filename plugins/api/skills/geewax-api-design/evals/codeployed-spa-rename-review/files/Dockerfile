FROM node:22 AS web
WORKDIR /web
COPY web/ .
RUN npm ci && npm run build -- --outDir /out

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS api
WORKDIR /src
COPY src/Api/ .
COPY --from=web /out ./wwwroot
RUN dotnet publish -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=api /app .
ENTRYPOINT ["dotnet", "Profiles.Api.dll"]
