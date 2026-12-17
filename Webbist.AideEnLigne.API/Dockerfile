FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Webbist.AideEnLigne.API/Webbist.AideEnLigne.API.csproj", "Webbist.AideEnLigne.API/"]
COPY ["Webbist.AideEnLigne.Data/Webbist.AideEnLigne.Data.csproj", "Webbist.AideEnLigne.Data/"]
COPY ["Webbist.AideEnLigne.Model/Webbist.AideEnLigne.Model.csproj", "Webbist.AideEnLigne.Model/"]
COPY ["Webbist.AideEnLigne.Services/Webbist.AideEnLigne.Services.csproj", "Webbist.AideEnLigne.Services/"]
RUN dotnet restore "Webbist.AideEnLigne.API/Webbist.AideEnLigne.API.csproj"
COPY . .
WORKDIR "/src/Webbist.AideEnLigne.API"
RUN dotnet build "Webbist.AideEnLigne.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Webbist.AideEnLigne.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Webbist.AideEnLigne.API.dll"]
