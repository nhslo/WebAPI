# Лабораторная работа 12 — каталог курсов

## Краткий отчёт

Каталог курсов с поиском, фильтрацией, добавлением и удалением.

## Выполнение по заданию

### 1. Данные

Структура `Course` содержит ID, название, категорию, преподавателя и количество часов. При запуске создано пять курсов.

### 2. Маршруты

`GET /courses`, `GET /courses/{id}`, `GET /courses/category/{category}`, `GET /courses?minDuration=40`, `POST /courses`, `DELETE /courses/{id}`, `GET /about`.

### 3. Проверка

Проверены пять начальных записей, фильтр, создание 201, удаление 204, неверный ID 400, отсутствующий курс 404 и неправильный метод 405.

## Запуск

```powershell
go run .
```

Открыть `http://localhost:8080` и нужные адреса. Остановка — Ctrl+C. POST и DELETE можно выполнить через Postman или `curl.exe`. Данные хранятся до завершения программы.

## Пример добавления

Пока сервер работает, откройте второе окно PowerShell:

```powershell
$body = @{ Title="Новый курс"; Category="Backend"; Instructor="Иванов"; Duration=40 } | ConvertTo-Json
Invoke-RestMethod -Method Post -Uri http://localhost:8080/courses -ContentType "application/json; charset=utf-8" -Body ([System.Text.Encoding]::UTF8.GetBytes($body))
```

## Скриншот выполнения

![Результат работы приложения](docs/result.png)

## Вывод

Для маршрутов использован ServeMux. ID берётся из пути, фильтр — из параметра URL, ответы возвращаются в JSON.
