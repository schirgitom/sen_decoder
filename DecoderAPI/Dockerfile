FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["DecoderAPI/SeniorenheimDecoderAPI.csproj", "DecoderAPI/"]
RUN dotnet restore "DecoderAPI/SeniorenheimDecoderAPI.csproj"
COPY . .
WORKDIR "/src/DecoderAPI"
RUN dotnet build "SeniorenheimDecoderAPI.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "SeniorenheimDecoderAPI.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SeniorenheimDecoderAPI.dll"]
