FROM mcr.microsoft.com/dotnet/runtime:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080/tcp
STOPSIGNAL SIGINT

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["TaskList.Web/TaskList.Web.csproj", "TaskList.Web/"]
COPY ["TaskList.Presentation/TaskList.Presentation.csproj", "TaskList.Presentation/"]
COPY ["TaskList.Application/TaskList.Application.csproj", "TaskList.Application/"]
COPY ["TaskList.Domain/TaskList.Domain.csproj", "TaskList.Domain/"]
COPY ["TaskList.Infrastructure/TaskList.Infrastructure.csproj", "TaskList.Infrastructure/"]
RUN dotnet restore "TaskList.Web/TaskList.Web.csproj"
COPY . .
WORKDIR "/src/TaskList.Web"
RUN dotnet build "./TaskList.Web.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./TaskList.Web.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TaskList.Web.dll"]
