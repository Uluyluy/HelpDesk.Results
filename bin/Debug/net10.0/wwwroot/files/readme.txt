Инструкция по работе с сервисом HelpDesk.Results

Этот сервис демонстрирует:
- Обработку исключений
- Обработку HTTP-ошибок
- Использование Results API
- Создание собственного IResult
- Перенаправления
- Отдачу файлов

Запросы:
GET / → главная страница
GET /api/tickets → список заявок
GET /api/tickets/1 → заявка #1
GET /api/tickets/create?title=Test&priority=1 → создать заявку
GET /throw → вызвать исключение
GET /unknown → получить 404
GET /files/readme → скачать этот файл
...

Разработано в рамках практики 7–8 ASP.NET Core (.NET 10)