# Stage 1: Build the app
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["DayFlow.csproj", "./"]
RUN dotnet restore "DayFlow.csproj"
COPY . .
RUN dotnet publish "DayFlow.csproj" -c Release -o /app/publish

# Stage 2: Run the app
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
# This tells Render to use the port it gives us
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "DayFlow.dll"]