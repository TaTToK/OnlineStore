# Развёртывание OnlineStore

## Подготовка к продакшену

### 1. Обновление конфигурации

#### appsettings.Production.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=OnlineStoreDb;User Id=sa;Password=YOUR_PASSWORD;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "yourdomain.com"
}
```

### 2. Изменение переменных окружения

```bash
set ASPNETCORE_ENVIRONMENT=Production
set ASPNETCORE_URLS=https://localhost:5001
```

### 3. Отключение режима разработки

В `Program.cs` убедитесь, что режим разработки отключен в продакшене:

```csharp
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}
```

## Локальное развёртывание

### Шаг 1: Подготовка

```bash
cd OnlineStore
dotnet clean
dotnet restore
```

### Шаг 2: Сборка

```bash
dotnet build -c Release
```

### Шаг 3: Публикация

```bash
dotnet publish -c Release -o ./publish
```

### Шаг 4: Запуск

```bash
cd publish
dotnet OnlineStore.dll
```

## Развёртывание на Azure

### Предварительные требования

- Учётная запись Azure
- Azure CLI установлен
- Visual Studio или VS Code с расширением Azure

### Шаги развёртывания

#### 1. Создание ресурсов Azure

```bash
# Вход в Azure
az login

# Создание группы ресурсов
az group create --name OnlineStoreRG --location eastus

# Создание App Service плана
az appservice plan create --name OnlineStorePlan --resource-group OnlineStoreRG --sku B1 --is-linux

# Создание Web App
az webapp create --resource-group OnlineStoreRG --plan OnlineStorePlan --name onlinestore-app --runtime "DOTNET|9.0"
```

#### 2. Создание SQL Database

```bash
# Создание SQL Server
az sql server create --name onlinestore-server --resource-group OnlineStoreRG --admin-user sqladmin --admin-password YourPassword123!

# Создание БД
az sql db create --resource-group OnlineStoreRG --server onlinestore-server --name OnlineStoreDb --service-objective S0
```

#### 3. Конфигурация подключения

```bash
# Получение строки подключения
az sql db show-connection-string --client ado.net --server onlinestore-server --name OnlineStoreDb
```

#### 4. Развёртывание приложения

```bash
# Публикация
dotnet publish -c Release -o ./publish

# Архивирование
Compress-Archive -Path ./publish/* -DestinationPath app.zip

# Развёртывание
az webapp deployment source config-zip --resource-group OnlineStoreRG --name onlinestore-app --src app.zip
```

## Развёртывание на IIS (Windows Server)

### Предварительные требования

- Windows Server 2016 или выше
- IIS установлен
- .NET Hosting Bundle установлен

### Шаги

#### 1. Установка .NET Hosting Bundle

Скачайте и установите [.NET Hosting Bundle](https://dotnet.microsoft.com/en-us/download/dotnet/9.0)

#### 2. Подготовка приложения

```bash
dotnet publish -c Release -o C:\inetpub\wwwroot\OnlineStore
```

#### 3. Создание Application Pool в IIS

1. Откройте IIS Manager
2. Создайте новый Application Pool
3. Установите .NET CLR Version на "No Managed Code"
4. Установите Managed Pipeline Mode на "Integrated"

#### 4. Создание Website

1. В IIS Manager создайте новый Website
2. Установите Physical Path на `C:\inetpub\wwwroot\OnlineStore`
3. Установите Application Pool
4. Установите привязку (binding) на порт 443 (HTTPS)

#### 5. Конфигурация web.config

```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <location path="." inheritInChildApplications="false">
    <system.webServer>
      <handlers>
        <add name="aspNetCore" path="*" verb="*" modules="AspNetCoreModuleV2" resourceType="Unspecified" />
      </handlers>
      <aspNetCore processPath="dotnet" arguments=".\OnlineStore.dll" stdoutLogEnabled="false" stdoutLogFile=".\logs\stdout" hostingModel="inprocess" />
    </system.webServer>
  </location>
</configuration>
```

## Развёртывание на Docker

### Dockerfile

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["OnlineStore.csproj", "."]
RUN dotnet restore "OnlineStore.csproj"
COPY . .
RUN dotnet build "OnlineStore.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "OnlineStore.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=publish /app/publish .
EXPOSE 80
EXPOSE 443
ENTRYPOINT ["dotnet", "OnlineStore.dll"]
```

### docker-compose.yml

```yaml
version: '3.8'

services:
  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest
    environment:
      SA_PASSWORD: "YourPassword123!"
      ACCEPT_EULA: "Y"
    ports:
      - "1433:1433"
    volumes:
      - sqlserver_data:/var/opt/mssql

  onlinestore:
    build: .
    environment:
      ASPNETCORE_ENVIRONMENT: Production
      ConnectionStrings__DefaultConnection: "Server=sqlserver;Database=OnlineStoreDb;User Id=sa;Password=YourPassword123!;"
    ports:
      - "5001:80"
    depends_on:
      - sqlserver

volumes:
  sqlserver_data:
```

### Запуск Docker контейнера

```bash
# Сборка образа
docker build -t onlinestore:latest .

# Запуск контейнера
docker run -d -p 5001:80 --name onlinestore onlinestore:latest

# Запуск с docker-compose
docker-compose up -d
```

## Развёртывание на Linux (Ubuntu)

### Предварительные требования

```bash
# Обновление пакетов
sudo apt update && sudo apt upgrade -y

# Установка .NET SDK
wget https://dot.net/v1/dotnet-install.sh -O dotnet-install.sh
chmod +x dotnet-install.sh
./dotnet-install.sh --version 9.0

# Установка nginx
sudo apt install nginx -y

# Установка supervisor (для управления приложением)
sudo apt install supervisor -y
```

### Конфигурация nginx

```nginx
server {
    listen 80;
    server_name yourdomain.com;

    location / {
        proxy_pass http://localhost:5000;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_cache_bypass $http_upgrade;
    }
}
```

### Конфигурация supervisor

```ini
[program:onlinestore]
command=/home/user/dotnet run --urls http://localhost:5000
directory=/home/user/OnlineStore
autostart=true
autorestart=true
stderr_logfile=/var/log/onlinestore.err.log
stdout_logfile=/var/log/onlinestore.out.log
```

### Запуск приложения

```bash
# Публикация
dotnet publish -c Release -o /home/user/OnlineStore/publish

# Запуск
cd /home/user/OnlineStore/publish
dotnet OnlineStore.dll
```

## Мониторинг и логирование

### Логирование в файл

Обновите `appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    },
    "File": {
      "IncludeScopes": false,
      "LogLevel": {
        "Default": "Information"
      }
    }
  }
}
```

### Application Insights (Azure)

```bash
# Установка пакета
dotnet add package Microsoft.ApplicationInsights.AspNetCore

# Конфигурация в Program.cs
builder.Services.AddApplicationInsightsTelemetry();
```

## Резервное копирование

### Резервная копия БД

```bash
# SQL Server
BACKUP DATABASE OnlineStoreDb TO DISK = 'C:\Backups\OnlineStoreDb.bak'

# Автоматическое резервное копирование (Azure)
az sql db backup create --resource-group OnlineStoreRG --server onlinestore-server --database OnlineStoreDb
```

## Обновление приложения

### Процесс обновления

1. Создайте новую миграцию БД (если нужна)
2. Протестируйте локально
3. Опубликуйте новую версию
4. Примените миграции БД
5. Перезагрузите приложение

```bash
# Создание миграции
dotnet-ef migrations add UpdateName

# Применение миграции
dotnet-ef database update

# Публикация
dotnet publish -c Release -o ./publish
```

## Безопасность

### SSL/TLS сертификат

```bash
# Let's Encrypt (бесплатно)
sudo apt install certbot python3-certbot-nginx -y
sudo certbot certonly --nginx -d yourdomain.com

# Конфигурация nginx
server {
    listen 443 ssl http2;
    ssl_certificate /etc/letsencrypt/live/yourdomain.com/fullchain.pem;
    ssl_certificate_key /etc/letsencrypt/live/yourdomain.com/privkey.pem;
}
```

### Переменные окружения

Используйте переменные окружения для конфиденциальных данных:

```bash
export ConnectionStrings__DefaultConnection="Server=...;Password=..."
export ASPNETCORE_ENVIRONMENT=Production
```

## Проверка здоровья приложения

Добавьте health check endpoint:

```csharp
app.MapHealthChecks("/health");
```

Проверка:
```bash
curl https://yourdomain.com/health
```

## Масштабирование

### Горизонтальное масштабирование

1. Используйте load balancer (nginx, HAProxy)
2. Запустите несколько экземпляров приложения
3. Используйте распределённое кэширование (Redis)

### Вертикальное масштабирование

1. Увеличьте ресурсы сервера (CPU, RAM)
2. Оптимизируйте БД запросы
3. Добавьте кэширование

## Чек-лист развёртывания

- [ ] Обновлена конфигурация для продакшена
- [ ] Отключен режим разработки
- [ ] Установлены SSL сертификаты
- [ ] Настроено логирование
- [ ] Настроено резервное копирование
- [ ] Настроен мониторинг
- [ ] Протестировано локально
- [ ] Протестировано на staging
- [ ] Подготовлен план отката
- [ ] Уведомлены пользователи

## Поддержка

Для помощи с развёртыванием:
- Документация ASP.NET Core: https://learn.microsoft.com/en-us/aspnet/core/
- Azure документация: https://learn.microsoft.com/en-us/azure/
- Docker документация: https://docs.docker.com/
