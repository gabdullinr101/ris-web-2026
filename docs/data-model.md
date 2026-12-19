# Модель данных

## Словарь проекта
| Термин курса | Термин моей темы                                        |
| ------------ | ------------------------------------------------------- |
| Ticket       | Booking (запись на тренировку)                          |
| Site         | Hall (зал клуба)                                        |
| User         | User (администратор ресепшн, тренер, управляющий клуба) |
| Role         | Role (справочник ролей: `roles`)                        |
| Status       | Status (справочник статусов: `statuses`)                |

## ER-диаграмма

```mermaid
erDiagram
    ROLE ||--o{ USER : "роль сотрудника (roleId)"
    HALL ||--o{ BOOKING : "в одном зале много записей"
    STATUS ||--o{ BOOKING : "статус записи (statusId)"
    USER ||--o{ BOOKING : "создал (createdByUserId)"
    USER |o--o{ BOOKING : "назначен тренером (assigneeUserId)"

    ROLE {
        int id PK
        string code
        string name
    }
    STATUS {
        int id PK
        string code
        string name
    }
    HALL {
        int id PK
        string name
    }
    USER {
        int id PK
        string login
        string fullName
        int roleId FK
        string passwordHash
    }
    BOOKING {
        int id PK
        string number
        string title
        string description
        int hallId FK
        int statusId FK
        int createdByUserId FK
        int assigneeUserId FK
        datetime createdAt
    }
```

## Связи словами
- Одна роль (`Role`) — много сотрудников (`User`).
- Один зал (`Hall`) — много записей на тренировку (`Booking`).
- Один статус (`Status`) — много записей на тренировку (`Booking`).
- Один пользователь (администратор) создаёт много записей.
- Один пользователь (тренер) может быть назначен на много записей.
- У новой записи тренера может не быть: `assigneeUserId` пустой (`NULL`).

## Ключи
- `id` — машинный первичный ключ (PK), число.
- `number` — человеческий номер записи (например, `БР-0017`), не замена `id`.
- `roleId` — внешний ключ (FK) из `User` на `Role`.
- `hallId` — внешний ключ (FK) из `Booking` на `Hall`.
- `statusId` — внешний ключ (FK) из `Booking` на `Status`.
- `createdByUserId`, `assigneeUserId` — внешние ключи (FK) из `Booking` на `User`.

## Статусы
Хранятся в таблице-справочнике `statuses` (в API по-прежнему используются английские коды): `New` («Новая»), `InProgress` («Подтверждена тренером»), `Closed` («Проведена»), `Cancelled` («Отменена»). Допустимые переходы: `New → InProgress`, `New → Cancelled`, `InProgress → Closed`, `InProgress → Cancelled`. Отмена — статус `Cancelled`, строка не удаляется.

## Проверка 3НФ
Названия залов, ролей и статусов хранятся один раз в отдельных таблицах-справочниках (`halls`, `roles`, `statuses`). В `users` лежит только внешний ключ `role_id`, а в `bookings` — только внешние ключи `hall_id`, `status_id`, `created_by_user_id` и `assignee_user_id`. Текст справочников не дублируется в записях; при переименовании меняется одна строка в соответствующем справочнике.
