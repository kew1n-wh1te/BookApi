# Этап сборки приложения
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

# Рабочая папка внутри контейнера
WORKDIR /src

# Копируем csproj для restore
COPY ["BookApi.csproj", "./"]

# Устанавливаем зависимости
RUN dotnet restore "BookApi.csproj"

# Копируем остальные файлы проекта
COPY . .

# Конфигурация сборки
ARG Configuration=Release

# Публикуем приложение
RUN dotnet publish "BookApi.csproj" \
    -c $Configuration \
    -o /app/publish \
    /p:UseAppHost=false


# Этап запуска приложения
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

# Рабочая директория
WORKDIR /app

# Копируем опубликованные файлы
COPY --from=build /app/publish .

# Открываем порт приложения
EXPOSE 8080

# URL для ASP.NET Core
ENV ASPNETCORE_URLS=http://+:8080

# Команда запуска приложения
ENTRYPOINT ["dotnet", "BookApi.dll"]