using System;
using System.Collections.Generic;
using ModelsSpace;
using StorageSpace;

namespace ServicesSpace
{
    //тестовые данные для первого запуска (по 5-12 записей в каждой таблице)
    public static class DemoData
    {
        public static void Fill(Database db)
        {
            FillCategories(db);
            FillUsers(db);
            FillAds(db);
            FillMessages(db);
            FillComplaints(db);
            FillFavorites(db);
            FillNotifications(db);
        }

        private static void AddCategory(Database db, int id, string name, int parentId)
        {
            db.Categories.Add(new Category { Id = id, Name = name, ParentId = parentId });
        }

        private static void FillCategories(Database db)
        {
            AddCategory(db, 1, "Электроника", 0);
            AddCategory(db, 2, "Транспорт", 0);
            AddCategory(db, 3, "Недвижимость", 0);
            AddCategory(db, 4, "Мебель", 0);
            AddCategory(db, 5, "Телефоны", 1);
            AddCategory(db, 6, "Ноутбуки", 1);
            AddCategory(db, 7, "Велосипеды", 2);
            AddCategory(db, 8, "Автомобили", 2);
            AddCategory(db, 9, "Квартиры", 3);
            AddCategory(db, 10, "Диваны", 4);
            AddCategory(db, 11, "Столы", 4);
            AddCategory(db, 12, "Шкафы", 4);
        }

        private static void AddUser(Database db, int id, string name, string email, string password,
            UserRole role, int daysAgo)
        {
            string salt = PasswordHasher.CreateSalt();
            db.Users.Add(new User
            {
                Id = id,
                UserName = name,
                Email = email,
                Salt = salt,
                PasswordHash = PasswordHasher.Hash(password, salt),
                Role = role,
                IsBlocked = false,
                RegisteredAt = DateTime.Now.AddDays(-daysAgo)
            });
        }

        private static void FillUsers(Database db)
        {
            AddUser(db, 1, "Администратор", "admin@board.ru", "admin123", UserRole.Admin, 60);
            AddUser(db, 2, "Модератор", "moder@board.ru", "moder123", UserRole.Moderator, 50);
            AddUser(db, 3, "Иван Петров", "ivan@mail.ru", "user123", UserRole.User, 30);
            AddUser(db, 4, "Мария Сидорова", "maria@mail.ru", "user123", UserRole.User, 20);
            AddUser(db, 5, "Сергей Волков", "sergey@mail.ru", "user123", UserRole.User, 10);
        }

        private static void AddAd(Database db, int id, int authorId, string title, string description,
            int categoryId, decimal price, string city, string phone, int daysAgo, int views, AdStatus status)
        {
            DateTime created = DateTime.Now.AddDays(-daysAgo);
            var ad = new Ad
            {
                Id = id,
                AuthorId = authorId,
                Title = title,
                Description = description,
                CategoryId = categoryId,
                Price = price,
                City = city,
                Phone = phone,
                CreatedAt = created,
                Status = status,
                Views = views
            };
            ad.History.Add(new StatusRecord(AdStatus.Active, created));
            if (status != AdStatus.Active)
                ad.History.Add(new StatusRecord(status, created.AddHours(5)));
            db.Ads.Add(ad);
        }

        private static void FillAds(Database db)
        {
            AddAd(db, 1, 3, "Горный велосипед", "Горный велосипед, 21 скорость, дисковые тормоза. Рама алюминий, использовался один сезон.",
                7, 15000, "Воронеж", "+7 900 111-22-33", 1, 24, AdStatus.Active);
            AddAd(db, 2, 4, "Ноутбук Lenovo", "Ноутбук Lenovo IdeaPad, 8 ГБ ОЗУ, SSD 256 ГБ. Состояние хорошее, есть зарядное устройство.",
                6, 35000, "Москва", "", 2, 41, AdStatus.Active);
            AddAd(db, 3, 3, "Диван угловой", "Угловой диван серого цвета, механизм «еврокнижка», есть ящик для белья.",
                10, 12000, "Воронеж", "+7 900 111-22-33", 3, 12, AdStatus.Active);
            AddAd(db, 4, 5, "Samsung Galaxy", "Смартфон Samsung Galaxy A54, 128 ГБ, чёрный. Полный комплект, чехол в подарок.",
                5, 18000, "Санкт-Петербург", "", 4, 33, AdStatus.Active);
            AddAd(db, 5, 4, "Стол письменный", "Письменный стол с тумбой, светлое дерево, размер 120×60 см.",
                11, 4500, "Воронеж", "", 5, 7, AdStatus.Active);
            AddAd(db, 6, 5, "Шкаф-купе", "Шкаф-купе двухдверный с зеркалом, самовывоз.",
                12, 9000, "Москва", "+7 911 555-66-77", 6, 9, AdStatus.Active);
            AddAd(db, 7, 3, "Однокомнатная квартира", "Квартира 36 м², 5 этаж, рядом остановка и школа. Документы готовы.",
                9, 3500000, "Воронеж", "+7 900 111-22-33", 8, 58, AdStatus.Active);
            AddAd(db, 8, 4, "Lada Vesta 2019", "Lada Vesta, пробег 64 000 км, один владелец, обслуживание по регламенту.",
                8, 650000, "Липецк", "", 9, 76, AdStatus.Active);
            AddAd(db, 9, 5, "Городской велосипед", "Городской велосипед с корзиной, продан знакомым.",
                7, 8000, "Москва", "", 15, 18, AdStatus.Sold);
            AddAd(db, 10, 5, "iPhone 15 за 1000 рублей", "Срочно продам iPhone 15, предоплата на карту, отправлю почтой.",
                5, 1000, "Москва", "", 1, 5, AdStatus.Active);
        }

        private static void AddMessage(Database db, int id, int adId, int from, int to, string text, int hoursAgo, bool isRead)
        {
            db.Messages.Add(new ChatMessage
            {
                Id = id,
                AdId = adId,
                FromUserId = from,
                ToUserId = to,
                Text = text,
                SentAt = DateTime.Now.AddHours(-hoursAgo),
                IsRead = isRead
            });
        }

        private static void FillMessages(Database db)
        {
            AddMessage(db, 1, 1, 4, 3, "Здравствуйте! Велосипед ещё продаётся?", 30, true);
            AddMessage(db, 2, 1, 3, 4, "Добрый день, да, продаётся.", 29, true);
            AddMessage(db, 3, 1, 4, 3, "Можно посмотреть его завтра вечером?", 28, false);
            AddMessage(db, 4, 2, 3, 4, "Подскажите, ноутбук с гарантией?", 20, true);
            AddMessage(db, 5, 2, 4, 3, "Гарантии нет, но состояние отличное.", 18, false);
            AddMessage(db, 6, 4, 3, 5, "Телефон без царапин? Торг уместен?", 6, false);
        }

        private static void FillComplaints(Database db)
        {
            db.Complaints.Add(new Complaint
            {
                Id = 1,
                AdId = 10,
                FromUserId = 4,
                Reason = "Мошенничество",
                Comment = "Цена нереально низкая, просят предоплату.",
                CreatedAt = DateTime.Now.AddHours(-3),
                Status = ComplaintStatus.New,
                Resolution = ""
            });
            db.Complaints.Add(new Complaint
            {
                Id = 2,
                AdId = 5,
                FromUserId = 3,
                Reason = "Дубль объявления",
                Comment = "",
                CreatedAt = DateTime.Now.AddDays(-2),
                Status = ComplaintStatus.Rejected,
                Resolution = "жалоба отклонена, нарушений не найдено"
            });
        }

        private static void FillFavorites(Database db)
        {
            db.Favorites.Add(new Favorite { UserId = 3, AdId = 2 });
            db.Favorites.Add(new Favorite { UserId = 3, AdId = 4 });
            db.Favorites.Add(new Favorite { UserId = 4, AdId = 1 });
            db.Favorites.Add(new Favorite { UserId = 4, AdId = 3 });
            db.Favorites.Add(new Favorite { UserId = 5, AdId = 8 });
        }

        private static void AddNotification(Database db, int id, int userId, string text, int hoursAgo, bool isRead)
        {
            db.Notifications.Add(new Notification
            {
                Id = id,
                UserId = userId,
                Text = text,
                CreatedAt = DateTime.Now.AddHours(-hoursAgo),
                IsRead = isRead
            });
        }

        private static void FillNotifications(Database db)
        {
            AddNotification(db, 1, 3, "Новое сообщение от Мария Сидорова по объявлению «Горный велосипед»", 28, false);
            AddNotification(db, 2, 4, "Новое сообщение от Иван Петров по объявлению «Ноутбук Lenovo»", 20, true);
            AddNotification(db, 3, 3, "Новое сообщение от Мария Сидорова по объявлению «Ноутбук Lenovo»", 18, false);
            AddNotification(db, 4, 5, "Новое сообщение от Иван Петров по объявлению «Samsung Galaxy»", 6, false);
            AddNotification(db, 5, 3, "Жалоба на объявление «Стол письменный» рассмотрена: жалоба отклонена, нарушений не найдено", 48, true);
        }
    }
}
