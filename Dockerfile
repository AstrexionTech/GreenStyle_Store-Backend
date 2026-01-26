# Paso 1: Construcción (build) usando la imagen oficial de .NET 8
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiamos el archivo del proyecto y restauramos las dependencias
COPY ["GreenStyle_Store-Backend.csproj", "./"]
RUN dotnet restore "GreenStyle_Store-Backend.csproj"

# Copiamos todo el código y ejecutamos
COPY . .
RUN dotnet publish "GreenStyle_Store-Backend.csproj" -c Release -o /app/publish /p:UserAppHost=false

# Paso 2: Ejecución (runtime), usaremos la imagen ligera de ASP.NET Core (es sólo para correr y no compilar)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Copiamos los archivos compilados desde la etapa anterior
COPY --from=build /app/publish .

# Definimos el punto de entrada
ENTRYPOINT ["dotnet", "GreenStyle_Store-Backend.dll"]