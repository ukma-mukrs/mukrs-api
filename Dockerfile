
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

COPY . .
RUN dotnet restore "MahjongUKRankingSystem.API/MahjongUKRankingSystem.API.csproj"
WORKDIR "/source/MahjongUKRankingSystem.API"
RUN dotnet publish "MahjongUKRankingSystem.API.csproj" -c Release -o /app --no-restore

# final stage/image
FROM mcr.microsoft.com/dotnet/aspnet:10.0
ARG MUKRS_CONNECTION_STRING
WORKDIR /app
COPY --from=build /app ./
ENV ConnectionStrings__MukrsConnection=${MUKRS_CONNECTION_STRING}
ENTRYPOINT ["dotnet", "MahjongUKRankingSystem.API.dll"]
