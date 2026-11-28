using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ModelsSpace;
using StorageSpace;

namespace ServicesSpace
{
    public class AdService
    {
        public const int MaxPhotos = 5;
        public const long MaxPhotoBytes = 5 * 1024 * 1024;

        private readonly Database _db;

        public AdService(Database db)
        {
            _db = db;
        }

        public Ad FindAd(int id)
        {
            return _db.Ads.FirstOrDefault(a => a.Id == id);
        }

        public User FindUser(int id)
        {
            return _db.Users.FirstOrDefault(u => u.Id == id);
        }

        public string GetUserName(int id)
        {
            User user = FindUser(id);
            return user == null ? "—" : user.UserName;
        }


        public string GetCategoryPath(int categoryId)
        {
            Category cat = _db.Categories.FirstOrDefault(c => c.Id == categoryId);
            if (cat == null) return "—";
            Category parent = _db.Categories.FirstOrDefault(c => c.Id == cat.ParentId);
            return parent == null ? cat.Name : parent.Name + " / " + cat.Name;
        }

        public List<Category> GetCategoriesOrdered()
        {
            var result = new List<Category>();
            foreach (Category root in _db.Categories.Where(c => c.ParentId == 0).OrderBy(c => c.Name))
            {
                result.Add(root);
                result.AddRange(_db.Categories.Where(c => c.ParentId == root.Id).OrderBy(c => c.Name));
            }
            return result;
        }

        private bool IsInCategory(int adCategoryId, int filterCategoryId)
        {
            if (adCategoryId == filterCategoryId) return true;
            Category cat = _db.Categories.FirstOrDefault(c => c.Id == adCategoryId);
            return cat != null && cat.ParentId == filterCategoryId;
        }


        public bool TryCheckFilter(AdFilter filter, out string errMsg)
        {
            errMsg = "";
            if (filter.PriceFrom.HasValue && filter.PriceTo.HasValue && filter.PriceFrom.Value > filter.PriceTo.Value)
            {
                errMsg = "Некорректный диапазон цены";
                return false;
            }
            return true;
        }

        public List<Ad> Search(AdFilter filter)
        {
            string query = (filter.Query ?? "").Trim().ToLowerInvariant();
            string city = (filter.City ?? "").Trim().ToLowerInvariant();
            DateTime minDate = filter.DaysBack > 0 ? DateTime.Now.AddDays(-filter.DaysBack) : DateTime.MinValue;

            IEnumerable<Ad> result = _db.Ads.Where(a => a.Status == AdStatus.Active && a.CreatedAt >= minDate);
            if (query.Length > 0)
                result = result.Where(a => a.Title.ToLowerInvariant().Contains(query) ||
                                           a.Description.ToLowerInvariant().Contains(query));
            if (filter.CategoryId != 0)
                result = result.Where(a => IsInCategory(a.CategoryId, filter.CategoryId));
            if (filter.PriceFrom.HasValue)
                result = result.Where(a => a.Price >= filter.PriceFrom.Value);
            if (filter.PriceTo.HasValue)
                result = result.Where(a => a.Price <= filter.PriceTo.Value);
            if (city.Length > 0)
                result = result.Where(a => a.City.ToLowerInvariant().Contains(city));

            switch (filter.Sort)
            {
                case AdSortMode.PriceAsc: return result.OrderBy(a => a.Price).ToList();
                case AdSortMode.PriceDesc: return result.OrderByDescending(a => a.Price).ToList();
                default: return result.OrderByDescending(a => a.CreatedAt).ToList();
            }
        }


        public bool TryCopyPhoto(string sourcePath, int currentCount, out string storedName, out string errMsg)
        {
            storedName = "";
            errMsg = "";
            if (currentCount >= MaxPhotos)
            {
                errMsg = $"Можно добавить не более {MaxPhotos} фото";
                return false;
            }
            string ext = Path.GetExtension(sourcePath ?? "").ToLowerInvariant();
            if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
            {
                errMsg = "Допустимы только файлы JPG и PNG";
                return false;
            }
            try
            {
                if (new FileInfo(sourcePath).Length > MaxPhotoBytes)
                {
                    errMsg = "Размер фото не должен превышать 5 МБ";
                    return false;
                }
                Directory.CreateDirectory(_db.PhotosFolder);
                string name = Guid.NewGuid().ToString("N") + ext;
                File.Copy(sourcePath, Path.Combine(_db.PhotosFolder, name));
                storedName = name;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                errMsg = "Не удалось добавить фото: " + ex.Message;
                return false;
            }
            return true;
        }

        private bool ValidateAd(Ad ad, bool noPhoto, out string errMsg)
        {
            errMsg = "";
            if (string.IsNullOrWhiteSpace(ad.Title) || string.IsNullOrWhiteSpace(ad.Description) ||
                string.IsNullOrWhiteSpace(ad.City))
            {
                errMsg = "Заполните обязательные поля";
                return false;
            }
            if (ad.Title.Trim().Length > 100)
            {
                errMsg = "Название не должно быть длиннее 100 символов";
                return false;
            }
            if (!_db.Categories.Any(c => c.Id == ad.CategoryId))
            {
                errMsg = "Выберите категорию";
                return false;
            }
            if (ad.Price < 0)
            {
                errMsg = "Цена не может быть отрицательной";
                return false;
            }
            if (ad.Photos.Count > MaxPhotos)
            {
                errMsg = $"Можно добавить не более {MaxPhotos} фото";
                return false;
            }
            if (ad.Photos.Count == 0 && !noPhoto)
            {
                errMsg = "Добавьте фото или отметьте «Без фото»";
                return false;
            }
            return true;
        }

        public bool TrySaveAd(Ad ad, User actor, bool noPhoto, out string errMsg)
        {
            errMsg = "";
            if (actor == null)
            {
                errMsg = "Войдите в систему";
                return false;
            }
            if (!ValidateAd(ad, noPhoto, out errMsg)) return false;

            if (ad.Id == 0)
            {
                ad.Id = Database.NextId(_db.Ads.Select(a => a.Id));
                ad.AuthorId = actor.Id;
                ad.CreatedAt = DateTime.Now;
                ad.Status = AdStatus.Active;
                ad.Views = 0;
                ad.History = new List<StatusRecord> { new StatusRecord(AdStatus.Active, ad.CreatedAt) };
                ad.Title = ad.Title.Trim();
                ad.Description = ad.Description.Trim();
                ad.City = ad.City.Trim();
                ad.Phone = (ad.Phone ?? "").Trim();
                _db.Ads.Add(ad);
                if (_db.TrySave(out errMsg)) return true;
                _db.Ads.Remove(ad);
                return false;
            }

            Ad stored = FindAd(ad.Id);
            if (stored == null)
            {
                errMsg = "Объявление не найдено";
                return false;
            }
            if (stored.AuthorId != actor.Id)
            {
                errMsg = "Ошибка: нельзя изменить чужое объявление";
                return false;
            }
            stored.Title = ad.Title.Trim();
            stored.Description = ad.Description.Trim();
            stored.CategoryId = ad.CategoryId;
            stored.Price = ad.Price;
            stored.City = ad.City.Trim();
            stored.Phone = (ad.Phone ?? "").Trim();
            stored.Photos = new List<string>(ad.Photos);
            return _db.TrySave(out errMsg);
        }


        public bool TryChangeStatus(Ad ad, AdStatus newStatus, User actor, out string errMsg)
        {
            errMsg = "";
            if (actor == null || ad == null)
            {
                errMsg = "Ошибка";
                return false;
            }
            bool isAuthor = ad.AuthorId == actor.Id;
            bool isStaff = actor.IsStaff();
            if (!isAuthor && !isStaff)
            {
                errMsg = "Ошибка: нельзя изменить чужое объявление";
                return false;
            }
            if (ad.Status == AdStatus.Deleted)
            {
                errMsg = "Объявление уже удалено";
                return false;
            }
            if (!isStaff)
            {
                if (ad.Status == AdStatus.Blocked)
                {
                    errMsg = "Объявление заблокировано модератором";
                    return false;
                }
                if (newStatus == AdStatus.Blocked)
                {
                    errMsg = "Блокировать объявления может только модератор";
                    return false;
                }
            }
            if (ad.Status == newStatus) return true;

            AdStatus oldStatus = ad.Status;
            ad.Status = newStatus;
            ad.History.Add(new StatusRecord(newStatus, DateTime.Now));
            if (!isAuthor)
                _db.AddNotification(ad.AuthorId,
                    "Статус вашего объявления «" + ad.Title + "» изменён: " + Texts.StatusText(newStatus));
            if (_db.TrySave(out errMsg)) return true;
            //откат при ошибке записи
            ad.Status = oldStatus;
            ad.History.RemoveAt(ad.History.Count - 1);
            return false;
        }


        public void RegisterView(Ad ad, User viewer)
        {
            if (ad == null) return;
            if (viewer != null && viewer.Id == ad.AuthorId) return;
            ad.Views++;
            string err;
            _db.TrySave(out err);
        }

        public List<Ad> GetUserAds(int userId)
        {
            return _db.Ads
                .Where(a => a.AuthorId == userId && a.Status != AdStatus.Deleted)
                .OrderByDescending(a => a.CreatedAt)
                .ToList();
        }

        public string GetUserStats(int userId)
        {
            List<Ad> ads = GetUserAds(userId);
            int views = ads.Sum(a => a.Views);
            var parts = ads
                .GroupBy(a => a.Status)
                .OrderBy(g => g.Key)
                .Select(g => Texts.StatusText(g.Key) + ": " + g.Count());
            string byStatus = ads.Count == 0 ? "нет объявлений" : string.Join(", ", parts);
            return "Объявлений: " + ads.Count + " (" + byStatus + "). Всего просмотров: " + views;
        }


        public bool IsFavorite(int userId, int adId)
        {
            return _db.Favorites.Any(f => f.UserId == userId && f.AdId == adId);
        }

        public bool TryToggleFavorite(int userId, int adId, out bool isFavorite, out string errMsg)
        {
            errMsg = "";
            Favorite found = _db.Favorites.FirstOrDefault(f => f.UserId == userId && f.AdId == adId);
            if (found != null)
            {
                _db.Favorites.Remove(found);
                isFavorite = false;
            }
            else
            {
                found = new Favorite { UserId = userId, AdId = adId };
                _db.Favorites.Add(found);
                isFavorite = true;
            }
            if (_db.TrySave(out errMsg)) return true;
            //откат при ошибке записи
            if (isFavorite) _db.Favorites.Remove(found);
            else _db.Favorites.Add(found);
            isFavorite = !isFavorite;
            return false;
        }

        public List<Ad> GetFavoriteAds(int userId)
        {
            return (from f in _db.Favorites
                    join a in _db.Ads on f.AdId equals a.Id
                    where f.UserId == userId && a.Status != AdStatus.Deleted
                    orderby a.CreatedAt descending
                    select a).ToList();
        }


        public List<Notification> GetUnreadNotifications(int userId)
        {
            return _db.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .OrderByDescending(n => n.CreatedAt)
                .ToList();
        }

        public bool TryMarkNotificationsRead(int userId, out string errMsg)
        {
            foreach (Notification n in _db.Notifications.Where(n => n.UserId == userId))
                n.IsRead = true;
            return _db.TrySave(out errMsg);
        }
    }
}
