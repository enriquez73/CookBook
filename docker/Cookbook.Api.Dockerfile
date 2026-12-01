FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG TARGETARCH
WORKDIR /src

COPY ["Directory.Build.props", "./"]
COPY ["Directory.Packages.props", "./"]
COPY ["Cookbook.sln", "./"]
COPY ["src/Cookbook.Api/Cookbook.Api.csproj", "src/Cookbook.Api/"]
COPY ["src/Cookbook.Application/Cookbook.Application.csproj", "src/Cookbook.Application/"]
COPY ["src/Cookbook.Domain/Cookbook.Domain.csproj", "src/Cookbook.Domain/"]
COPY ["src/Cookbook.Infrastructure/Cookbook.Infrastructure.csproj", "src/Cookbook.Infrastructure/"]
RUN dotnet restore "src/Cookbook.Api/Cookbook.Api.csproj" -a $TARGETARCH

COPY . .
RUN dotnet publish "src/Cookbook.Api/Cookbook.Api.csproj" -c Release -a $TARGETARCH --no-self-contained -o /app/publish /p:UseAppHost=false \
    && rm -f /app/publish/appsettings.Development.json

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Cookbook.Api.dll"]
