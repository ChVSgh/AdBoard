using System;
using System.Collections.Generic;
using System.IO;
using ModelsSpace;

namespace StorageSpace
{
    //"база данных": набор таблиц, каждая таблица хранится в своём JSON-файле
    public class Database
    {
        public const string UsersFile = "users.json";
        public const string CategoriesFile = "categories.json";
        public const string AdsFile = "ads.json";
        public const string MessagesFile = "messages.json";
        public const string ComplaintsFile = "complaints.json";
        public const string FavoritesFile = "favorites.json";
        public const string NotificationsFile = "notifications.json";

        private readonly JsonStorage _storage;

        public List<User> Users { get; private set; }
        public List<Category> Categories { get; private set; }
        public List<Ad> Ads { get; private set; }
        public List<ChatMessage> Messages { get; private set; }
        public List<Complaint> Complaints { get; private set; }
        public List<Favorite> Favorites { get; private set; }
        public List<Notification> Notifications { get; private set; }

        public string PhotosFolder
        {
            get { return Path.Combine(_storage.Folder, "Photos"); }
        }

        public Database(string folder)
        {
            _storage = new JsonStorage(folder);
            Users = new List<User>();
            Categories = new List<Category>();
            Ads = new List<Ad>();
            Messages = new List<ChatMessage>();
            Complaints = new List<Complaint>();
            Favorites = new List<Favorite>();
            Notifications = new List<Notification>();
        }

        public bool TryLoad(out string errMsg)
        {
            errMsg = "";
            List<User> users;
            List<Category> categories;
            List<Ad> ads;
            List<ChatMessage> messages;
            List<Complaint> complaints;
            List<Favorite> favorites;
            List<Notification> notifications;
            if (!_storage.TryLoad(UsersFile, out users, out errMsg)) return false;
            if (!_storage.TryLoad(CategoriesFile, out categories, out errMsg)) return false;
            if (!_storage.TryLoad(AdsFile, out ads, out errMsg)) return false;
            if (!_storage.TryLoad(MessagesFile, out messages, out errMsg)) return false;
            if (!_storage.TryLoad(ComplaintsFile, out complaints, out errMsg)) return false;
            if (!_storage.TryLoad(FavoritesFile, out favorites, out errMsg)) return false;
            if (!_storage.TryLoad(NotificationsFile, out notifications, out errMsg)) return false;
            Users = users;
            Categories = categories;
            Ads = ads;
            Messages = messages;
            Complaints = complaints;
            Favorites = favorites;
            Notifications = notifications;
            return true;
        }

        public bool TrySave(out string errMsg)
        {
            errMsg = "";
            if (!_storage.TrySave(UsersFile, Users, out errMsg)) return false;
            if (!_storage.TrySave(CategoriesFile, Categories, out errMsg)) return false;
            if (!_storage.TrySave(AdsFile, Ads, out errMsg)) return false;
            if (!_storage.TrySave(MessagesFile, Messages, out errMsg)) return false;
            if (!_storage.TrySave(ComplaintsFile, Complaints, out errMsg)) return false;
            if (!_storage.TrySave(FavoritesFile, Favorites, out errMsg)) return false;
            if (!_storage.TrySave(NotificationsFile, Notifications, out errMsg)) return false;
            return true;
        }

        public static int NextId(IEnumerable<int> ids)
        {
            int max = 0;
            foreach (int id in ids)
            {
                if (id > max) max = id;
            }
            return max + 1;
        }

        public void AddNotification(int userId, string text)
        {
            Notifications.Add(new Notification
            {
                Id = NextId(Notifications.ConvertAll(n => n.Id)),
                UserId = userId,
                Text = text,
                CreatedAt = DateTime.Now,
                IsRead = false
            });
        }
    }
}
