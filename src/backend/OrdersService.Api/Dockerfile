FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["OrdersService.Api/OrdersService.Api.csproj", "OrdersService.Api/"]
COPY ["OrdersService.Application/OrdersService.Application.csproj", "OrdersService.Application/"]
COPY ["OrdersService.Domain/OrdersService.Domain.csproj", "OrdersService.Domain/"]
COPY ["OrdersService.Infrastructure/OrdersService.Infrastructure.csproj", "OrdersService.Infrastructure/"]
RUN dotnet restore "OrdersService.Api/OrdersService.Api.csproj"

COPY . .
WORKDIR "/src/OrdersService.Api"
RUN dotnet build "OrdersService.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "OrdersService.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
EXPOSE 80
ENTRYPOINT ["dotnet", "OrdersService.Api.dll"]
