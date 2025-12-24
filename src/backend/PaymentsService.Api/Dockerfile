FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["PaymentsService.Api/PaymentsService.Api.csproj", "PaymentsService.Api/"]
COPY ["PaymentsService.Application/PaymentsService.Application.csproj", "PaymentsService.Application/"]
COPY ["PaymentsService.Domain/PaymentsService.Domain.csproj", "PaymentsService.Domain/"]
COPY ["PaymentsService.Infrastructure/PaymentsService.Infrastructure.csproj", "PaymentsService.Infrastructure/"]
RUN dotnet restore "PaymentsService.Api/PaymentsService.Api.csproj"

COPY . .
WORKDIR "/src/PaymentsService.Api"
RUN dotnet build "PaymentsService.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "PaymentsService.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
EXPOSE 80
ENTRYPOINT ["dotnet", "PaymentsService.Api.dll"]
