FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy solution and project files first to leverage Docker layer caching for NuGet restore
COPY ["CapCanvo.sln", "./"]
COPY ["Canvo.Core/CapCanvo.Core.csproj", "Canvo.Core/"]
COPY ["CapCanvo.Infrastructure/CapCanvo.Infrastructure.csproj", "CapCanvo.Infrastructure/"]
COPY ["CapCanvo.Apis/CapCanvo.Apis.csproj", "CapCanvo.Apis/"]
RUN dotnet restore "CapCanvo.Apis/CapCanvo.Apis.csproj"

# Copy remaining source code and publish
COPY . .
WORKDIR "/src/CapCanvo.Apis"
RUN dotnet publish "CapCanvo.Apis.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

USER $APP_UID
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CapCanvo.Apis.dll"]

