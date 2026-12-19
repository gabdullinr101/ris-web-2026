-- Учебные данные (ЛР9). Запускать после schema.sql:
-- psql -U postgres -d fitness_bookings -f db/seed.sql
-- Паролей здесь нет: hash появится в ЛР11.

INSERT INTO roles (id, code, name) VALUES
    (1, 'Admin',   'Администратор ресепшн'),
    (2, 'Trainer', 'Тренер'),
    (3, 'Manager', 'Управляющий клуба');

INSERT INTO statuses (id, code, name) VALUES
    (1, 'New',        'Новая'),
    (2, 'InProgress', 'Подтверждена тренером'),
    (3, 'Closed',     'Проведена'),
    (4, 'Cancelled',  'Отменена');

INSERT INTO halls (id, name) VALUES
    (1, 'Тренажёрный зал'),
    (2, 'Зал единоборств'),
    (3, 'Зал групповых программ');

INSERT INTO users (id, login, full_name, role_id) VALUES
    (1, 'admin',    'Анна Ковалёва',   1),
    (2, 'trainer',  'Илья Соколов',    2),
    (3, 'trainer2', 'Марат Хайруллин', 2),
    (4, 'manager',  'Ольга Петрова',   3);

-- Записи во всех четырёх статусах (1=New, 2=InProgress, 3=Closed, 4=Cancelled).
-- Создаёт всегда администратор (created_by_user_id = 1).
INSERT INTO bookings
    (id, number, title, description, hall_id, status_id, created_at, created_by_user_id, assignee_user_id)
VALUES
    (1, 'БР-0001', 'Персональная тренировка, силовая', 'Клиент новичок, нужна программа на 4 недели',
        1, 1, '2026-10-22 10:15+03', 1, NULL),
    (2, 'БР-0002', 'Персональная тренировка, бокс',    'Клиент занимался раньше, хочет вернуться в форму',
        2, 1, '2026-10-23 12:40+03', 1, 3),
    (3, 'БР-0003', 'Групповое занятие, йога',          'Группа до 10 человек, коврики свои',
        3, 2, '2026-10-21 09:05+03', 1, 2),
    (4, 'БР-0004', 'Функциональный тренинг',           'Круговая тренировка на 45 минут',
        3, 2, '2026-10-22 18:20+03', 1, 3),
    (5, 'БР-0005', 'Персональная тренировка, кардио',  'Клиенту нужен контроль пульса',
        1, 3, '2026-10-15 08:30+03', 1, 2),
    (6, 'БР-0006', 'Растяжка после травмы колена',     'Есть справка от врача, без прыжков',
        3, 3, '2026-10-16 16:00+03', 1, 3),
    (7, 'БР-0007', 'Персональная тренировка, бокс',    'Клиент отменил запись по телефону',
        2, 4, '2026-10-17 11:10+03', 1, 3),
    (8, 'БР-0008', 'Групповое занятие, пилатес',       'Не набралась группа, перенос на следующую неделю',
        3, 4, '2026-10-18 19:45+03', 1, NULL);

-- Явные id выше не двигают счётчики: сдвигаем их для корректной следующей вставки
SELECT setval(pg_get_serial_sequence('roles', 'id'),    (SELECT max(id) FROM roles));
SELECT setval(pg_get_serial_sequence('statuses', 'id'), (SELECT max(id) FROM statuses));
SELECT setval(pg_get_serial_sequence('halls', 'id'),    (SELECT max(id) FROM halls));
SELECT setval(pg_get_serial_sequence('users', 'id'),    (SELECT max(id) FROM users));
SELECT setval(pg_get_serial_sequence('bookings', 'id'), (SELECT max(id) FROM bookings));
