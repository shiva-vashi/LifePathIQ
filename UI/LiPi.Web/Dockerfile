FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
RUN apt-get update && apt-get install -y --no-install-recommends ca-certificates && rm -rf /var/lib/apt/lists/*
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Directory.Build.props", "."]
COPY ["Directory.Packages.props", "."]
COPY ["UI/LiPi.Web/LiPi.Web.csproj", "UI/LiPi.Web/"]
COPY ["Common/LiPi.Config/LiPi.Config.csproj", "Common/LiPi.Config/"]
COPY ["Common/LiPi.BL/LiPi.BL.csproj", "Common/LiPi.BL/"]
COPY ["Common/LiPi.FuncHelper/LiPi.FuncHelper.csproj", "Common/LiPi.FuncHelper/"]
COPY ["Common/LiPi.Logging/LiPi.Logging.csproj", "Common/LiPi.Logging/"]
COPY ["Common/LiPi.Global/LiPi.Global.csproj", "Common/LiPi.Global/"]
COPY ["Common/LiPi.Sa/LiPi.Sa.csproj", "Common/LiPi.Sa/"]
COPY ["Common/LiPi.Dto/LiPi.Dto.csproj", "Common/LiPi.Dto/"]
RUN dotnet restore "UI/LiPi.Web/LiPi.Web.csproj"
COPY . .
WORKDIR "/src/UI/LiPi.Web"
RUN dotnet build "LiPi.Web.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "LiPi.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
RUN mkdir -p /app/keys
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "LiPi.Web.dll"]
