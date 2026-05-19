TANDJLibrary - онлайн-библиотека на микросервисах
Это production-ready платформа онлайн-библиотеки / книжного магазина. Проект построен с использованием трёх микросервисов (Catalog, Ordering, Identity), событийно-ориентированной архитектуры, YARP API Gateway, PostgreSQL и Redis.
Архитектура
Система имеет один вход через API Gateway (YARP). Все запросы от пользователя сначала попадают туда, а затем маршрутизируются к нужному сервису.
Как устроено взаимодействие:

API Gateway (порт 5000) - единая точка входа + проверка JWT
Catalog Service (5001) - управление книгами и остатками на складе
Ordering Service (5002) - обработка заказов и корзины
Identity Service (5003) - регистрация, авторизация и JWT-токены

Асинхронное общение между сервисами происходит через RabbitMQ:
Когда пользователь оформляет заказ, Ordering Service публикует событие OrderPlacedEvent. Catalog Service его получает, резервирует книги и отправляет обратно событие InventoryReservedEvent.
Каждый сервис построен по принципам DDD и состоит из четырёх слоёв:
Domain -> Application -> Infrastructure -> WebApi.

Что нужно для запуска
Docker и Docker Compose
.NET 8 SDK (если будете запускать локально без Docker)

Основные возможности API
GET /api/books - поиск и просмотр книг (доступно всем)
POST /api/books - добавление книги (только Admin)
POST /api/auth/login - вход и получение JWT-токена
POST /api/orders - оформление заказа (требуется авторизация)
GET /api/cart - просмотр корзины (требуется авторизация)

Тесты
Полезные команды Docker
Bashdocker-compose build - пересобрать образы
docker-compose up -d - запустить
docker ps - проверить статус контейнеров
docker-compose down - остановить и удалить