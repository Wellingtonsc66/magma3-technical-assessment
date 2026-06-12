FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY magma3-technical-assessment.sln ./
COPY src/Magma3.Api/Magma3.Api.csproj src/Magma3.Api/
COPY src/Magma3.Application/Magma3.Application.csproj src/Magma3.Application/
COPY src/Magma3.Domain/Magma3.Domain.csproj src/Magma3.Domain/
COPY src/Magma3.Infrastructure/Magma3.Infrastructure.csproj src/Magma3.Infrastructure/
COPY tests/Magma3.Tests/Magma3.Tests.csproj tests/Magma3.Tests/
RUN dotnet restore

COPY . .
RUN dotnet publish src/Magma3.Api/Magma3.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "Magma3.Api.dll"]
