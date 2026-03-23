FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY . .
RUN dotnet publish BSL.v59/BSL.v59.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/runtime:8.0 AS runtime
WORKDIR /app

# Many PaaS (incl. Railway) provide PORT at runtime; default to 9339 for local use.
ENV PORT=9339
EXPOSE 9339

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "BSL.v59.dll"]

