FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/DotnetQuiz.Api/DotnetQuiz.Api.csproj src/DotnetQuiz.Api/
RUN dotnet restore src/DotnetQuiz.Api/DotnetQuiz.Api.csproj
COPY src/DotnetQuiz.Api/ src/DotnetQuiz.Api/
RUN dotnet publish src/DotnetQuiz.Api/DotnetQuiz.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "DotnetQuiz.Api.dll"]
