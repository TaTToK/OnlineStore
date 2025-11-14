# Структура проекта OnlineStore

## Обзор директорий

```
OnlineStore/
├── Controllers/              # API контроллеры
├── Data/                    # Контекст БД и миграции
├── Models/                  # Модели данных
├── Pages/                   # Razor Pages (UI)
├── Services/                # Бизнес-логика и сервисы
├── Properties/              # Конфигурация проекта
├── wwwroot/                 # Статические файлы
├── Migrations/              # Миграции БД
├── Program.cs               # Точка входа приложения
├── appsettings.json         # Конфигурация приложения
├── OnlineStore.csproj       # Файл проекта
└── README.md                # Документация
```

## Подробное описание

### Controllers/ - API контроллеры

Содержит RESTful API контроллеры для работы с данными.

```
Controllers/
├── AccountController.cs      # Аутентификация и управление аккаунтом
├── ProductsController.cs     # Управление товарами
├── CategoriesController.cs   # Управление категориями
├── OrdersController.cs       # Управление заказами
├── ReviewsController.cs      # Управление отзывами
└── FeedbackController.cs     # Управление обратной связью
```

**AccountController.cs**
- `Register` - Регистрация пользователя
- `Login` - Вход в систему
- `Logout` - Выход из системы
- `GetProfile` - Получить профиль
- `UpdateProfile` - Обновить профиль
- `ChangePassword` - Изменить пароль

**ProductsController.cs**
- `GetProducts` - Получить товары (с фильтрацией)
- `GetProduct` - Получить товар по ID
- `CreateProduct` - Создать товар
- `UpdateProduct` - Обновить товар
- `DeleteProduct` - Удалить товар

**CategoriesController.cs**
- `GetCategories` - Получить категории
- `GetCategory` - Получить категорию по ID
- `CreateCategory` - Создать категорию
- `UpdateCategory` - Обновить категорию
- `DeleteCategory` - Удалить категорию

**OrdersController.cs**
- `GetUserOrders` - Получить заказы пользователя
- `GetOrder` - Получить заказ по ID
- `CreateOrder` - Создать заказ
- `UpdateOrderStatus` - Изменить статус заказа
- `CancelOrder` - Отменить заказ

**ReviewsController.cs**
- `GetProductReviews` - Получить отзывы товара
- `CreateReview` - Создать отзыв
- `DeleteReview` - Удалить отзыв

**FeedbackController.cs**
- `GetAllFeedback` - Получить всю обратную связь
- `GetUserFeedback` - Получить обратную связь пользователя
- `CreateFeedback` - Создать сообщение
- `RespondToFeedback` - Ответить на сообщение
- `UpdateFeedbackStatus` - Изменить статус
- `DeleteFeedback` - Удалить сообщение

### Data/ - Контекст БД

```
Data/
└── ApplicationDbContext.cs   # Entity Framework контекст
```

**ApplicationDbContext.cs**
- Наследует `IdentityDbContext<ApplicationUser>`
- Содержит DbSet для всех моделей
- Конфигурация связей между сущностями
- Начальные данные (seed data)

### Models/ - Модели данных

```
Models/
├── ApplicationUser.cs        # Пользователь (наследует IdentityUser)
├── Product.cs                # Товар
├── Category.cs               # Категория
├── Order.cs                  # Заказ
├── OrderItem.cs              # Позиция заказа
├── Review.cs                 # Отзыв
└── Feedback.cs               # Обратная связь
```

**ApplicationUser.cs**
```csharp
public class ApplicationUser : IdentityUser
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? PostalCode { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    // Navigation properties
    public ICollection<Order> Orders { get; set; }
    public ICollection<Review> Reviews { get; set; }
    public ICollection<Feedback> Feedbacks { get; set; }
}
```

**Product.cs**
```csharp
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string? ImageUrl { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    // Navigation properties
    public ICollection<OrderItem> OrderItems { get; set; }
    public ICollection<Review> Reviews { get; set; }
}
```

**Category.cs**
```csharp
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    
    // Navigation properties
    public ICollection<Product> Products { get; set; }
}
```

**Order.cs**
```csharp
public class Order
{
    public int Id { get; set; }
    public string UserId { get; set; }
    public ApplicationUser User { get; set; }
    public DateTime OrderDate { get; set; }
    public OrderStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
    public string? ShippingAddress { get; set; }
    public string? Notes { get; set; }
    public DateTime? DeliveryDate { get; set; }
    
    // Navigation properties
    public ICollection<OrderItem> OrderItems { get; set; }
}

public enum OrderStatus
{
    Pending = 0,
    Processing = 1,
    Shipped = 2,
    Delivered = 3,
    Cancelled = 4
}
```

**OrderItem.cs**
```csharp
public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}
```

**Review.cs**
```csharp
public class Review
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; }
    public string UserId { get; set; }
    public ApplicationUser User { get; set; }
    public int Rating { get; set; } // 1-5
    public string Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}
```

**Feedback.cs**
```csharp
public class Feedback
{
    public int Id { get; set; }
    public string UserId { get; set; }
    public ApplicationUser User { get; set; }
    public string Subject { get; set; }
    public string Message { get; set; }
    public string? Email { get; set; }
    public FeedbackStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? RespondedAt { get; set; }
    public string? Response { get; set; }
}

public enum FeedbackStatus
{
    New = 0,
    InProgress = 1,
    Resolved = 2,
    Closed = 3
}
```

### Pages/ - Razor Pages

```
Pages/
├── Index.cshtml              # Главная страница
├── Index.cshtml.cs
├── Shared/
│   ├── _Layout.cshtml        # Главный макет
│   └── _Layout.cshtml.css
├── Account/
│   ├── Profile.cshtml        # Профиль пользователя
│   ├── Profile.cshtml.cs
│   ├── Orders.cshtml         # История заказов
│   ├── Orders.cshtml.cs
│   ├── ChangePassword.cshtml # Изменение пароля
│   └── ChangePassword.cshtml.cs
├── Admin/
│   ├── Index.cshtml          # Админ-панель
│   └── Index.cshtml.cs
├── Shop/
│   ├── Index.cshtml          # Каталог товаров
│   ├── Index.cshtml.cs
│   ├── Product.cshtml        # Страница товара
│   └── Product.cshtml.cs
├── Cart/
│   ├── Index.cshtml          # Корзина
│   └── Index.cshtml.cs
└── Feedback/
    ├── Index.cshtml          # Обратная связь
    └── Index.cshtml.cs
```

**Главная страница (Index.cshtml)**
- Приветственный баннер
- Преимущества магазина
- Ссылки на основные разделы

**Профиль (Account/Profile.cshtml)**
- Редактирование личной информации
- Изменение адреса доставки
- Боковое меню навигации

**История заказов (Account/Orders.cshtml)**
- Список заказов пользователя
- Статусы заказов
- Возможность отмены

**Каталог (Shop/Index.cshtml)**
- Список товаров
- Фильтры (категория, цена, поиск)
- Добавление в корзину

**Страница товара (Shop/Product.cshtml)**
- Информация о товаре
- Отзывы
- Форма для оставления отзыва

**Корзина (Cart/Index.cshtml)**
- Список товаров в корзине
- Изменение количества
- Оформление заказа

**Админ-панель (Admin/Index.cshtml)**
- Управление товарами
- Управление заказами
- Просмотр обратной связи

**Обратная связь (Feedback/Index.cshtml)**
- Форма для отправки сообщений
- История переписки

### Services/ - Бизнес-логика

```
Services/
└── RoleInitializerService.cs # Инициализация ролей и администратора
```

**RoleInitializerService.cs**
- Создание ролей (Admin, User)
- Создание учётной записи администратора
- Выполняется при запуске приложения

### Properties/ - Конфигурация

```
Properties/
└── launchSettings.json       # Настройки запуска
```

### wwwroot/ - Статические файлы

```
wwwroot/
├── css/
│   └── site.css              # Стили приложения
├── js/
│   └── site.js               # JavaScript приложения
├── lib/
│   ├── bootstrap/            # Bootstrap 5
│   └── jquery/               # jQuery
└── images/                   # Изображения
```

### Миграции БД

```
Migrations/
├── 20251114101635_InitialCreate.cs
├── 20251114101635_InitialCreate.Designer.cs
├── 20251114101635_AddRoles.cs
├── 20251114101635_AddRoles.Designer.cs
└── ApplicationDbContextModelSnapshot.cs
```

## Файлы конфигурации

### Program.cs
Точка входа приложения. Содержит:
- Регистрацию сервисов
- Конфигурацию Entity Framework
- Конфигурацию Identity
- Инициализацию ролей
- Конфигурацию middleware

### appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=OnlineStoreDb;Trusted_Connection=true;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

### OnlineStore.csproj
Файл проекта с зависимостями:
- Microsoft.EntityFrameworkCore.SqlServer
- Microsoft.AspNetCore.Identity.EntityFrameworkCore
- Microsoft.AspNetCore.Identity.UI
- Microsoft.EntityFrameworkCore.Tools

## Поток данных

```
User Request
    ↓
Razor Page / API Controller
    ↓
Service Layer (if needed)
    ↓
Entity Framework DbContext
    ↓
SQL Server Database
    ↓
Response to User
```

## Зависимости между слоями

```
Controllers
    ↓
Models
    ↓
Data (DbContext)
    ↓
Database

Pages
    ↓
Controllers (API calls)
    ↓
Models
    ↓
Database
```

## Безопасность

- **Authentication**: ASP.NET Core Identity
- **Authorization**: Role-based access control
- **CSRF Protection**: Built-in middleware
- **Password Hashing**: Identity password hasher
- **HTTPS**: Enforced in production

## Масштабируемость

Проект разработан с учётом масштабируемости:
- Разделение на слои
- Dependency Injection
- Асинхронные операции
- Оптимизация БД запросов
- Кэширование (можно добавить)

## Тестирование

Для добавления тестов рекомендуется:
1. Создать проект `OnlineStore.Tests`
2. Использовать xUnit или NUnit
3. Использовать Moq для мокирования
4. Писать unit тесты для контроллеров и сервисов
