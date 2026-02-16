FROM /framework/container/image/dotnet/sdk:v8.0.303-alpine3.20-amd64 AS build
COPY . .

RUN dotnet restore "Cross.Set.Web.Api.MQConnectionManager/Cross.Set.Web.Api.MQConnectionManager.csproj"
RUN dotnet build "Cross.Set.Web.Api.MQConnectionManager/Cross.Set.Web.Api.MQConnectionManager.csproj" -c Release -o /app/build --no-restore
RUN dotnet publish "Cross.Set.Web.Api.MQConnectionManager/Cross.Set.Web.Api.MQConnectionManager.csproj" -c Release -o /app/publish /p:UseAppHost=false --no-restore

FROM /dotnet/aspnet:8.0.7-alpine3.20-amd64 AS final

WORKDIR /app

ENV DOTNET_RUNNING_IN_CONTAINER=true
ENV ASPNETCORE_HTTP_PORTS=80

EXPOSE 80
EXPOSE 443

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Cross.Set.Web.Api.MQConnectionManager.dll"]

