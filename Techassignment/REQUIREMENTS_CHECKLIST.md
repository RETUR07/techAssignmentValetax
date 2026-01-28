# Techassignment - ASP.NET Core 8 REST API

## Проверка соответствия требованиям

### ✅ Структура проекта
```
Techassignment/
├── Authorization/
│   └── CustomAuthorizationFilter.cs  # Custom authorization with proper error response
├── Controllers/
│   ├── JournalController.cs      # API: /api.user.journal.getRange, getSingle [+Authorize]
│   ├── PartnerController.cs      # API: /api.user.partner.rememberMe (no auth required)
│   ├── TreeController.cs         # API: /api.user.tree.get [+Authorize]
│   └── TreeNodeController.cs     # API: /api.user.tree.node.create, delete, rename [+Authorize]
├── Data/
│   └── AppDbContext.cs           # Entity Framework Core контекст
├── Exceptions/
│   └── SecureException.cs        # Кастомные исключения
├── Middleware/
│   └── ExceptionHandlingMiddleware.cs  # Обработка исключений
├── Models/
│   ├── ExceptionJournal.cs       # Модель журнала исключений
│   ├── ExceptionJournalDetail.cs # Enhanced journal detail model
│   ├── JournalModels.cs          # MJournal, MJournalInfo, MRange, VJournalFilter
│   ├── MNode.cs                  # MNode для дерева
│   ├── TokenInfo.cs              # Модель токена
│   └── Tree.cs, TreeNode.cs      # Модели деревьев
├── Services/
│   ├── AuthService.cs            # JWT аутентификация
│   ├── JournalService.cs         # Логика журнала
│   └── TreeService.cs            # Логика деревьев
├── Program.cs
└── appsettings.json
```

---

## ✅ Соответствие требованиям

### 1. ASP.NET Core 8 с REST API
- **Выполнено:** Используется ASP.NET Core 8 с контроллерами

### 2. База данных (PostgreSQL)
- **Выполнено:** PostgreSQL через Npgsql.EntityFrameworkCore.PostgreSQL
- **Подход:** Code-first с миграциями EF Core

### 3. Дизайн базы данных - Независимые деревья

| Требование | Статус |
|------------|--------|
| Каждый узел принадлежит одному дереву | ✅ `TreeNode.TreeId` FK |
| Дочерние узлы того же дерева | ✅ FK гарантирует целостность |
| Обязательное поле name | ✅ `[Required] public string Name` |
| Дополнительные поля для независимости | ✅ `TreeId`, `ParentNodeId` |

### 4. Журнал исключений

| Требование | Статус |
|------------|--------|
| Отслеживание всех исключений | ✅ `ExceptionHandlingMiddleware` |
| Unique Event ID | ✅ `ExceptionJournal.EventId` |
| Timestamp | ✅ `ExceptionJournal.Timestamp` |
| Query/body параметры | ✅ `ExceptionJournal.RequestParameters` |
| Stack trace | ✅ `ExceptionJournal.StackTrace` |

### 5. API (соответствие Swagger)

| Эндпоинт | Метод | Параметры | Требует авторизацию |
|----------|-------|-----------|---------------------|
| `/api.user.journal.getRange` | POST | skip, take, filter (body) | ✅ Да |
| `/api.user.journal.getSingle` | POST | id (query) | ✅ Да |
| `/api.user.partner.rememberMe` | POST | code (query) | ❌ Нет (получение токена) |
| `/api.user.tree.get` | POST | treeName (query) | ✅ Да |
| `/api.user.tree.node.create` | POST | treeName, parentNodeId, nodeName | ✅ Да |
| `/api.user.tree.node.delete` | POST | nodeId (query) | ✅ Да |
| `/api.user.tree.node.rename` | POST | nodeId, newNodeName (query) | ✅ Да |

### 6. Обработка исключений

**SecureException (и подклассы):**
```json
{
  "type": "Secure",
  "id": "638136064526554554",
  "data": { "message": "You have to delete all children nodes first" }
}
```

**Все остальные исключения:**
```json
{
  "type": "Exception",
  "id": "638136064187111634",
  "data": { "message": "Internal server error ID = 638136064187111634" }
}
```

**Неавторизованный доступ:**
```json
{
  "type": "Unauthorized",
  "id": "638136064187111634",
  "data": { "message": "Authentication required. Please obtain a token using /api.user.partner.rememberMe" }
}
```

### 7. Кастомные исключения

```csharp
SecureException                    // Базовый класс
├── NodeHasChildrenException       // Узел имеет дочерние элементы
├── DuplicateNodeNameException     // Дубликат имени
├── TreeNotFoundException          // Дерево не найдено
└── NodeNotFoundException          // Узел не найден
```

### 8. Аутентификация и авторизация (JWT)

- **Эндпоинт получения токена:** `/api.user.partner.rememberMe?code=xxx`
- **Ответ:** `{"token": "jwt_token_here"}`
- **Требуемый заголовок:** `Authorization: Bearer <token>`

### 9. Расширенная модель журнала (Journal API)

**getRange** возвращает:
```json
{
  "skip": 0,
  "count": 10,
  "items": [
    { "id": 1, "eventId": 638136064526554554, "createdAt": "2025-01-28T10:00:00Z" }
  ]
}
```

**getSingle** возвращает полную информацию:
```json
{
  "id": 1,
  "eventId": 638136064526554554,
  "timestamp": "2025-01-28T10:00:00Z",
  "exceptionType": "NodeHasChildrenException",
  "message": "You have to delete all children nodes first",
  "stackTrace": "   at Techassignment.Services.TreeService.DeleteNodeAsync...",
  "requestPath": "/api.user.tree.node.delete",
  "httpMethod": "POST",
  "requestParameters": "{\"nodeId\": 5}"
}
```

---

## Запуск приложения

```bash
# Применить миграции
cd Techassignment
dotnet ef database update

# Запустить
dotnet run

# Swagger UI: https://localhost:5001/swagger
```

## Настройка подключения

В `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=TechAssignmentDb;Username=postgres;Password=postgres"
  }
}
```

## Использование API

1. **Получить токен:**
```bash
curl -X POST "https://localhost:5001/api.user.partner.rememberMe?code=user123"
# Ответ: {"token": "eyJhbGciOiJIUzI1NiIs..."}
```

2. **Использовать токен:**
```bash
curl -X POST "https://localhost:5001/api.user.tree.get?treeName=MyTree" \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIs..."
```

3. **Просмотр журнала:**
```bash
curl -X POST "https://localhost:5001/api.user.journal.getRange?skip=0&take=10" \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIs..." \
  -H "Content-Type: application/json" \
  -d '{}'

cd Techassignment
dotnet ef database update  # Создать миграции и БД
dotnet run                  # Запуск