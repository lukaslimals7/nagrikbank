FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build-env
WORKDIR /app

COPY NagarikBank.csproj ./
RUN dotnet restore

COPY . ./

ARG build=Release
RUN dotnet publish --output /app/out --configuration ${build} -p:EnvironmentName=Production;

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS runtime
WORKDIR /app
COPY --from=build-env /app/ ./

COPY entrypoint.sh ./entrypoint.sh

ENTRYPOINT ["bash","entrypoint.sh"]