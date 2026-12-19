-- Запросы к учебной базе (ЛР9). Запускать после schema.sql и seed.sql:
-- psql -U postgres -d fitness_bookings -f db/queries.sql

-- Время показываем по Москве, как в клубе
SET timezone = 'Europe/Moscow';

-- 1. Фильтр и сортировка: новые записи, свежие сверху.
--    Так администратор видит, кому ещё не назначен или не подтвердил тренер.
SELECT b.number, b.title, s.code AS status, b.created_at
FROM bookings AS b
JOIN statuses AS s ON s.id = b.status_id
WHERE s.code = 'New'
ORDER BY b.created_at DESC;

-- 2. JOIN: записи с названием зала, именем тренера и статусом из справочников.
--    LEFT JOIN к users - потому что тренера может не быть (assignee_user_id IS NULL).
SELECT b.id, b.number, b.title, h.name AS hall_name, u.full_name AS trainer, s.code AS status
FROM bookings AS b
JOIN halls AS h ON h.id = b.hall_id
JOIN statuses AS s ON s.id = b.status_id
LEFT JOIN users AS u ON u.id = b.assignee_user_id
ORDER BY b.created_at DESC;

-- 3. GROUP BY: сколько записей в каждом статусе. Сводка для управляющего клуба.
SELECT s.code AS status, s.name AS status_name, COUNT(*) AS count
FROM bookings AS b
JOIN statuses AS s ON s.id = b.status_id
GROUP BY s.code, s.name
ORDER BY s.code;

-- 4. GROUP BY с JOIN: сколько записей у каждого тренера и сколько из них отменено.
SELECT u.full_name AS trainer,
       r.name AS role_name,
       COUNT(*) AS total,
       COUNT(*) FILTER (WHERE s.code = 'Cancelled') AS cancelled
FROM bookings AS b
JOIN users AS u ON u.id = b.assignee_user_id
JOIN roles AS r ON r.id = u.role_id
JOIN statuses AS s ON s.id = b.status_id
GROUP BY u.full_name, r.name
ORDER BY total DESC, trainer;

-- 5. Записи одного тренера (то, что увидит тренер «Илья Соколов» в ЛР11).
SELECT b.number, b.title, s.code AS status
FROM bookings AS b
JOIN statuses AS s ON s.id = b.status_id
WHERE b.assignee_user_id = 2
ORDER BY b.created_at DESC;

-- 6. Проверка ограничений. Каждая вставка ниже ДОЛЖНА завершиться ошибкой.
--    Они в транзакции с ROLLBACK, поэтому в базе ничего не остаётся.

-- 6.1. Статуса 99 нет в справочнике statuses - нарушение внешнего ключа bookings_status_id_fkey.
BEGIN;
INSERT INTO bookings (number, title, description, hall_id, status_id, created_by_user_id)
VALUES ('БР-9001', 'Проверка статуса', 'Статус не из справочника statuses', 1, 99, 1);
ROLLBACK;

-- 6.2. Зала 99 нет - нарушение внешнего ключа bookings_hall_id_fkey.
BEGIN;
INSERT INTO bookings (number, title, description, hall_id, created_by_user_id)
VALUES ('БР-9002', 'Проверка зала', 'Ссылка на несуществующий зал', 99, 1);
ROLLBACK;

-- 6.3. Вид тренировки из трёх символов - нарушение CHECK bookings_title_check.
BEGIN;
INSERT INTO bookings (number, title, description, hall_id, created_by_user_id)
VALUES ('БР-9003', 'Сил', 'Слишком короткий вид тренировки', 1, 1);
ROLLBACK;

-- 6.4. Роли 99 нет в справочнике roles - нарушение внешнего ключа users_role_id_fkey.
BEGIN;
INSERT INTO users (login, full_name, role_id)
VALUES ('ghost', 'Несуществующая роль', 99);
ROLLBACK;
