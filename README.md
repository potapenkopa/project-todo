# project-todo

Учебное todo-приложение: .NET backend + React frontend.

## Стек

**Backend** (`backend/`)
- .NET 10, ASP.NET Core Web API
- Clean Architecture (без DDD): слои Domain → Application → Infrastructure → Api
- Логика в `TodoService`, anemic-модель `TodoItem`
- PostgreSQL + EF Core
- Swagger

**Frontend** (`frontend/`)
- React 19 + TypeScript + Vite
- Tailwind v4, shadcn/ui
- ESLint + Prettier
- Feature-Sliced Design (`app / entities / features / pages / shared`)

## Запуск

### Backend
```sh
cd backend
docker compose up -d           # PostgreSQL
dotnet run --project src/TodoList.Api
# API: http://localhost:5239  |  Swagger: /swagger
```

### Frontend
```sh
cd frontend
npm install
npm run dev                    # http://localhost:5173
```

## API

Базовый путь `/api/todos`. `priority`: 0=Low, 1=Medium, 2=High.

| Метод | Путь | Описание |
|---|---|---|
| GET | `/api/todos` | список |
| GET | `/api/todos/{id}` | один |
| POST | `/api/todos` | создать |
| PUT | `/api/todos/{id}` | обновить |
| PATCH | `/api/todos/{id}/completion` | завершить/переоткрыть |
| DELETE | `/api/todos/{id}` | удалить |
