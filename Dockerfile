# Stage 1 :- build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy everything to the container 
COPY ./src ./src

# installing all the dependency in container to make it run
RUN dotnet restore src/src.slnx

# Publish it to make a executable .dll
RUN dotnet publish src/Qec.WebApi/Qec.WebApi.csproj -c Release -o /app


# Stage 2 :- Runtime
# Run time
FROM mcr.microsoft.com/dotnet/aspnet:10.0

# Copying the Publish output
COPY --from=build  /app .

ENTRYPOINT ["dotnet", "Qec.WebApi.dll"]



