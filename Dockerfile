# Build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY SchoolManagement.sln ./
COPY src/SchoolManagement.Domain/SchoolManagement.Domain.csproj src/SchoolManagement.Domain/
COPY src/SchoolManagement.Data/SchoolManagement.Data.csproj src/SchoolManagement.Data/
COPY src/SchoolManagement.Repository/SchoolManagement.Repository.csproj src/SchoolManagement.Repository/
COPY src/SchoolManagement.Business/SchoolManagement.Business.csproj src/SchoolManagement.Business/
COPY src/SchoolManagement.API/SchoolManagement.API.csproj src/SchoolManagement.API/

RUN dotnet restore src/SchoolManagement.API/SchoolManagement.API.csproj

COPY src/ ./src/
RUN dotnet publish src/SchoolManagement.API/SchoolManagement.API.csproj -c Release -o /app/publish /p:UseAppHost=false

# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://0.0.0.0:8080
ENV PORT=8080
ENV DOTNET_HOSTBUILDER__RELOADCONFIGONCHANGE=false
ENV DOTNET_USE_POLLING_FILE_WATCHER=1
EXPOSE 8080

ENTRYPOINT ["dotnet", "SchoolManagement.API.dll"]
