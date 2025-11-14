# Инструкция по установке и настройке OnlineStore

## Предварительные требования

### Обязательные компоненты
- **.NET 9.0 SDK** - [Скачать](https://dotnet.microsoft.com/en-us/download/dotnet/9.0)
- **SQL Server LocalDB** - устанавливается с Visual Studio или отдельно
- **Git** - для клонирования репозитория (опционально)

### Рекомендуемые инструменты
- **Visual Studio 2022** - [Скачать](https://visualstudio.microsoft.com/vs/)
- **Visual Studio Code** - [Скачать](https://code.visualstudio.com/)
- **SQL Server Management Studio** - [Скачать](https://learn.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms)

## Пошаговая установка

### Шаг 1: Подготовка окружения

1. Установите .NET 9.0 SDK
2. Проверьте установку:
   ```bash
   dotnet --version
   ```

3. Убедитесь, что SQL Server LocalDB установлен:
   ```bash
   sqllocaldb info
   ```

### Шаг 2: Получение исходного кода

**Вариант A: Клонирование репозитория**
```bash
git clone <repository-url>
cd OnlineStore
```

**Вариант B: Распаковка архива**
1. Распакуйте архив проекта
2. Откройте папку проекта в терминале

### Шаг 3: Восстановление зависимостей

```bash
dotnet restore
```

Эта команда загрузит все необходимые NuGet пакеты.

### Шаг 4: Применение миграций БД

```bash
dotnet-ef database update
```

Если команда `dotnet-ef` не найдена, установите инструмент:
```bash
dotnet tool install --global dotnet-ef --version 9.0.0
```

Затем повторите команду обновления БД.

### Шаг 5: Запуск приложения

```bash
dotnet run
```

Приложение запустится на адресе: **https://localhost:5001**

## Первый запуск

### Автоматическая инициализация

При первом запуске приложение автоматически:
1. Создаст БД (если её нет)
2. Создаст таблицы
3. Заполнит начальные данные (категории и товары)
4. Создаст учётную запись администратора

### Учётные данные администратора

После первого запуска используйте эти данные для входа:

- **Email:** admin@onlinestore.com
- **Пароль:** Admin@123456

⚠️ **ВАЖНО:** Измените пароль администратора после первого входа!

## Конфигурация

### Строка подключения к БД

Файл: `appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=OnlineStoreDb;Trusted_Connection=true;"
  }
}
```

### Изменение порта

Файл: `Properties/launchSettings.json`

```json
{
  "profiles": {
    "https": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": true,
      "applicationUrl": "https://localhost:5001;http://localhost:5000"
    }
  }
}
```

## Решение проблем

### Проблема: "Connection string 'DefaultConnection' not found"

**Решение:**
1. Проверьте файл `appsettings.json`
2. Убедитесь, что строка подключения правильно указана
3. Перезагрузите приложение

### Проблема: "The model for context 'ApplicationDbContext' has pending changes"

**Решение:**
1. Создайте новую миграцию:
   ```bash
   dotnet-ef migrations add MigrationName
   ```

2. Примените миграцию:
   ```bash
   dotnet-ef database update
   ```

### Проблема: SQL Server LocalDB не запускается

**Решение:**
1. Запустите SQL Server LocalDB вручную:
   ```bash
   sqllocaldb start mssqllocaldb
   ```

2. Проверьте статус:
   ```bash
   sqllocaldb info mssqllocaldb
   ```

### Проблема: Порт 5001 уже занят

**Решение:**
1. Измените порт в `launchSettings.json`
2. Или остановите процесс, использующий порт:
   ```bash
   netstat -ano | findstr :5001
   taskkill /PID <PID> /F
   ```

## Разработка

### Структура проекта

```
OnlineStore/
├── Controllers/          # API контроллеры
├── Data/                # Контекст БД и миграции
├── Models/              # Модели данных
├── Pages/               # Razor Pages
├── Services/            # Бизнес-логика
├── wwwroot/             # Статические файлы
├── Program.cs           # Точка входа
├── appsettings.json     # Конфигурация
└── OnlineStore.csproj   # Файл проекта
```

### Создание новой миграции

```bash
dotnet-ef migrations add NameOfMigration
```

### Откат последней миграции

```bash
dotnet-ef migrations remove
```

### Просмотр всех миграций

```bash
dotnet-ef migrations list
```

## Развёртывание

### Подготовка к продакшену

1. Отредактируйте `appsettings.json` для продакшена
2. Измените строку подключения на реальный SQL Server
3. Отключите режим разработки в `Program.cs`

### Публикация приложения

```bash
dotnet publish -c Release -o ./publish
```

## Поддержка

Если у вас возникли проблемы:

1. Проверьте логи приложения
2. Убедитесь, что все требования установлены
3. Попробуйте очистить и пересобрать проект:
   ```bash
   dotnet clean
   dotnet build
   ```

## Дополнительные ресурсы

- [Документация ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- [Razor Pages](https://learn.microsoft.com/en-us/aspnet/core/razor-pages/)
- [ASP.NET Core Identity](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity/)
