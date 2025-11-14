# Примеры API запросов OnlineStore

## Аутентификация

### Регистрация
```bash
curl -X POST https://localhost:5001/api/account/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "user@example.com",
    "password": "Password123!",
    "firstName": "John",
    "lastName": "Doe"
  }'
```

### Вход
```bash
curl -X POST https://localhost:5001/api/account/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "user@example.com",
    "password": "Password123!",
    "rememberMe": true
  }'
```

### Выход
```bash
curl -X POST https://localhost:5001/api/account/logout \
  -H "Authorization: Bearer YOUR_TOKEN"
```

### Получить профиль
```bash
curl -X GET https://localhost:5001/api/account/profile \
  -H "Authorization: Bearer YOUR_TOKEN"
```

### Обновить профиль
```bash
curl -X PUT https://localhost:5001/api/account/profile \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -d '{
    "firstName": "Jane",
    "lastName": "Smith",
    "phoneNumber": "+1234567890",
    "address": "123 Main St",
    "city": "New York",
    "postalCode": "10001"
  }'
```

### Изменить пароль
```bash
curl -X POST https://localhost:5001/api/account/change-password \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -d '{
    "currentPassword": "OldPassword123!",
    "newPassword": "NewPassword123!"
  }'
```

## Товары

### Получить все товары
```bash
curl -X GET "https://localhost:5001/api/products"
```

### Получить товары с фильтрацией
```bash
# По категории
curl -X GET "https://localhost:5001/api/products?categoryId=1"

# По цене
curl -X GET "https://localhost:5001/api/products?minPrice=100&maxPrice=1000"

# По поиску
curl -X GET "https://localhost:5001/api/products?search=laptop"

# Комбинированно
curl -X GET "https://localhost:5001/api/products?categoryId=1&minPrice=500&maxPrice=2000&search=pro"
```

### Получить товар по ID
```bash
curl -X GET https://localhost:5001/api/products/1
```

### Создать товар (Admin)
```bash
curl -X POST https://localhost:5001/api/products \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer ADMIN_TOKEN" \
  -d '{
    "name": "New Product",
    "description": "Product description",
    "price": 99.99,
    "stock": 50,
    "categoryId": 1
  }'
```

### Обновить товар (Admin)
```bash
curl -X PUT https://localhost:5001/api/products/1 \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer ADMIN_TOKEN" \
  -d '{
    "id": 1,
    "name": "Updated Product",
    "description": "Updated description",
    "price": 129.99,
    "stock": 30,
    "categoryId": 1
  }'
```

### Удалить товар (Admin)
```bash
curl -X DELETE https://localhost:5001/api/products/1 \
  -H "Authorization: Bearer ADMIN_TOKEN"
```

## Категории

### Получить все категории
```bash
curl -X GET https://localhost:5001/api/categories
```

### Получить категорию по ID
```bash
curl -X GET https://localhost:5001/api/categories/1
```

### Создать категорию (Admin)
```bash
curl -X POST https://localhost:5001/api/categories \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer ADMIN_TOKEN" \
  -d '{
    "name": "New Category",
    "description": "Category description"
  }'
```

## Заказы

### Получить заказы пользователя
```bash
curl -X GET https://localhost:5001/api/orders \
  -H "Authorization: Bearer USER_TOKEN"
```

### Получить заказ по ID
```bash
curl -X GET https://localhost:5001/api/orders/1 \
  -H "Authorization: Bearer USER_TOKEN"
```

### Создать заказ
```bash
curl -X POST https://localhost:5001/api/orders \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer USER_TOKEN" \
  -d '{
    "items": [
      {
        "productId": 1,
        "quantity": 2
      },
      {
        "productId": 3,
        "quantity": 1
      }
    ],
    "shippingAddress": "123 Main St, New York, NY 10001",
    "notes": "Please deliver in the morning"
  }'
```

### Отменить заказ
```bash
curl -X DELETE https://localhost:5001/api/orders/1 \
  -H "Authorization: Bearer USER_TOKEN"
```

### Изменить статус заказа (Admin)
```bash
curl -X PUT https://localhost:5001/api/orders/1/status \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer ADMIN_TOKEN" \
  -d '{
    "status": 2
  }'
```

**Статусы:**
- 0 = Pending (Ожидание)
- 1 = Processing (Обработка)
- 2 = Shipped (Отправлено)
- 3 = Delivered (Доставлено)
- 4 = Cancelled (Отменено)

## Отзывы

### Получить отзывы товара
```bash
curl -X GET https://localhost:5001/api/reviews/product/1
```

### Создать отзыв
```bash
curl -X POST https://localhost:5001/api/reviews \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer USER_TOKEN" \
  -d '{
    "productId": 1,
    "rating": 5,
    "comment": "Great product! Highly recommended."
  }'
```

### Удалить отзыв
```bash
curl -X DELETE https://localhost:5001/api/reviews/1 \
  -H "Authorization: Bearer USER_TOKEN"
```

## Обратная связь

### Получить всю обратную связь (Admin)
```bash
curl -X GET https://localhost:5001/api/feedback \
  -H "Authorization: Bearer ADMIN_TOKEN"
```

### Получить обратную связь пользователя
```bash
curl -X GET https://localhost:5001/api/feedback/user \
  -H "Authorization: Bearer USER_TOKEN"
```

### Создать сообщение
```bash
curl -X POST https://localhost:5001/api/feedback \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer USER_TOKEN" \
  -d '{
    "subject": "Product Issue",
    "message": "I received a damaged product. Please help.",
    "email": "user@example.com"
  }'
```

### Ответить на сообщение (Admin)
```bash
curl -X POST https://localhost:5001/api/feedback/1/respond \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer ADMIN_TOKEN" \
  -d '{
    "response": "We apologize for the inconvenience. We will send a replacement immediately."
  }'
```

### Изменить статус обратной связи (Admin)
```bash
curl -X PUT https://localhost:5001/api/feedback/1/status \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer ADMIN_TOKEN" \
  -d '{
    "status": 2
  }'
```

**Статусы:**
- 0 = New (Новое)
- 1 = InProgress (В обработке)
- 2 = Resolved (Решено)
- 3 = Closed (Закрыто)

### Удалить сообщение
```bash
curl -X DELETE https://localhost:5001/api/feedback/1 \
  -H "Authorization: Bearer USER_TOKEN"
```

## Примеры с JavaScript

### Получить товары
```javascript
fetch('https://localhost:5001/api/products?categoryId=1&minPrice=100&maxPrice=1000')
  .then(response => response.json())
  .then(data => console.log(data))
  .catch(error => console.error('Error:', error));
```

### Создать заказ
```javascript
const orderData = {
  items: [
    { productId: 1, quantity: 2 },
    { productId: 3, quantity: 1 }
  ],
  shippingAddress: "123 Main St",
  notes: "Please deliver in the morning"
};

fetch('https://localhost:5001/api/orders', {
  method: 'POST',
  headers: {
    'Content-Type': 'application/json',
    'Authorization': `Bearer ${token}`
  },
  body: JSON.stringify(orderData)
})
.then(response => response.json())
.then(data => console.log('Order created:', data))
.catch(error => console.error('Error:', error));
```

### Оставить отзыв
```javascript
const reviewData = {
  productId: 1,
  rating: 5,
  comment: "Excellent product!"
};

fetch('https://localhost:5001/api/reviews', {
  method: 'POST',
  headers: {
    'Content-Type': 'application/json',
    'Authorization': `Bearer ${token}`
  },
  body: JSON.stringify(reviewData)
})
.then(response => response.json())
.then(data => console.log('Review created:', data))
.catch(error => console.error('Error:', error));
```

### Отправить обратную связь
```javascript
const feedbackData = {
  subject: "Product Issue",
  message: "I have a question about the product",
  email: "user@example.com"
};

fetch('https://localhost:5001/api/feedback', {
  method: 'POST',
  headers: {
    'Content-Type': 'application/json',
    'Authorization': `Bearer ${token}`
  },
  body: JSON.stringify(feedbackData)
})
.then(response => response.json())
.then(data => console.log('Feedback sent:', data))
.catch(error => console.error('Error:', error));
```

## Обработка ошибок

Все API endpoints возвращают стандартные HTTP статусы:

- **200 OK** - Успешный запрос
- **201 Created** - Ресурс успешно создан
- **204 No Content** - Успешно, но нет содержимого
- **400 Bad Request** - Неверные данные
- **401 Unauthorized** - Требуется аутентификация
- **403 Forbidden** - Доступ запрещён
- **404 Not Found** - Ресурс не найден
- **500 Internal Server Error** - Ошибка сервера

### Пример обработки ошибок
```javascript
fetch('https://localhost:5001/api/products/999')
  .then(response => {
    if (!response.ok) {
      throw new Error(`HTTP error! status: ${response.status}`);
    }
    return response.json();
  })
  .then(data => console.log(data))
  .catch(error => console.error('Error:', error));
```

## Аутентификация

Большинство endpoints требуют аутентификации. Используйте cookie сессии или токены.

### Использование cookies (по умолчанию)
```bash
curl -X GET https://localhost:5001/api/account/profile \
  -H "Cookie: .AspNetCore.Identity.Application=YOUR_COOKIE"
```

### Использование Authorization header
```bash
curl -X GET https://localhost:5001/api/account/profile \
  -H "Authorization: Bearer YOUR_TOKEN"
```

## Тестирование

Для тестирования API рекомендуется использовать:
- **Postman** - GUI для тестирования API
- **curl** - Командная строка
- **Thunder Client** - VS Code расширение
- **REST Client** - VS Code расширение
