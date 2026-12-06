FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["nuget.config", "nuget.config"]
COPY ["src/domain/CodeDesignPlus.Net.Microservice.Locations.Application/CodeDesignPlus.Net.Microservice.Locations.Application.csproj", "domain/CodeDesignPlus.Net.Microservice.Locations.Application/"]
COPY ["src/domain/CodeDesignPlus.Net.Microservice.Locations.Domain/CodeDesignPlus.Net.Microservice.Locations.Domain.csproj", "domain/CodeDesignPlus.Net.Microservice.Locations.Domain/"]
COPY ["src/domain/CodeDesignPlus.Net.Microservice.Locations.Infrastructure/CodeDesignPlus.Net.Microservice.Locations.Infrastructure.csproj", "domain/CodeDesignPlus.Net.Microservice.Locations.Infrastructure/"]
COPY ["src/entrypoints/CodeDesignPlus.Net.Microservice.Locations.Rest/CodeDesignPlus.Net.Microservice.Locations.Rest.csproj", "entrypoints/CodeDesignPlus.Net.Microservice.Locations.Rest/"]
RUN dotnet restore "./entrypoints/CodeDesignPlus.Net.Microservice.Locations.Rest/CodeDesignPlus.Net.Microservice.Locations.Rest.csproj" /p:PublishReadyToRun=true
COPY ["src/domain/", "domain/"]
COPY ["src/entrypoints/CodeDesignPlus.Net.Microservice.Locations.Rest/", "entrypoints/CodeDesignPlus.Net.Microservice.Locations.Rest/"]

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
RUN dotnet publish "./entrypoints/CodeDesignPlus.Net.Microservice.Locations.Rest/CodeDesignPlus.Net.Microservice.Locations.Rest.csproj" \
    -c "$BUILD_CONFIGURATION" \
    -o /app/publish \
    /p:UseAppHost=false \
    /p:PublishReadyToRun=true

FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS final
WORKDIR /app
EXPOSE 5000
ENV DOTNET_RUNNING_IN_CONTAINER=true \
    DOTNET_GCDynamicAdaptationMode=1 \
    DOTNET_GCConserveMemory=5 \
    DOTNET_GCHeapHardLimitPercent=70
USER app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CodeDesignPlus.Net.Microservice.Locations.Rest.dll"]
