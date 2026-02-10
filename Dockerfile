# Stage 1: Build the app
# CHANGED: We now use the .NET 10 SDK
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["DayFlow.csproj", "./"]
RUN dotnet restore "DayFlow.csproj"
COPY . .
RUN dotnet publish "DayFlow.csproj" -c Release -o /app/publish

# Stage 2: Run the app
# CHANGED: We now use the .NET 10 Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
# This tells the cloud to use the port it gives us
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "DayFlow.dll"]