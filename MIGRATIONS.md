В нашем проекте каждый микросервис использует свою собственную базу данных PostgreSQL. Мы применили подход Code First с Entity Framework Core.
Базы данных

Catalog Service - база tandj_catalog
Ordering Service - база tandj_ordering
Identity Service - база tandj_identity

Применение миграций
Чтобы создать или обновить таблицы в базах данных, выполните следующие команды:
Bashdotnet ef database update --project src/Catalog/TANDJLibrary.Catalog.Infrastructure --startup-project src/Catalog/TANDJLibrary.Catalog.WebApi

dotnet ef database update --project src/Ordering/TANDJLibrary.Ordering.Infrastructure --startup-project src/Ordering/TANDJLibrary.Ordering.WebApi

dotnet ef database update --project src/Identity/TANDJLibrary.Identity.Infrastructure --startup-project src/Identity/TANDJLibrary.Identity.WebApi
Создание новой миграции
Если вы добавили или изменили сущности и хотите создать новую миграцию, используйте команду:
Bashdotnet ef migrations add НазваниеМиграции --project src/Catalog/TANDJLibrary.Catalog.Infrastructure --startup-project src/Catalog/TANDJLibrary.Catalog.WebApi
(Аналогично для других сервисов)
Начальные данные (Seed Data)
При запуске приложения автоматически добавляются тестовые данные:
Catalog - 15 книг с разными категориями 
Identity - два пользователя:
Администратор: admin@tandjlibrary.com / Admin123!
Обычный пользователь: user@tandjlibrary.com / User1234!

В Docker Compose миграции и начальные данные применяются автоматически при старте сервисов.