using System;
using System.Collections.Generic;
using System.Linq;
using ModelsSpace;
using StorageSpace;

namespace ServicesSpace
{
    public class DialogInfo
    {
        public int AdId;
        public int OtherUserId;
        public string AdTitle = "";
        public string OtherUserName = "";
        public DateTime LastDate;
        public int UnreadCount;

        public override string ToString()
        {
            string text = AdTitle + " — " + OtherUserName;
            if (UnreadCount > 0)
                text += " (новых: " + UnreadCount + ")";
            return text;
        }
    }

    //FR-07: личные сообщения между пользователями
    public class MessageService
    {
        private readonly Database _db;
        private readonly AdService _ads;

        public MessageService(Database db, AdService ads)
        {
            _db = db;
            _ads = ads;
        }

        public List<DialogInfo> GetDialogs(int userId)
        {
            var groups = _db.Messages
                .Where(m => m.FromUserId == userId || m.ToUserId == userId)
                .GroupBy(m => new { m.AdId, Other = m.FromUserId == userId ? m.ToUserId : m.FromUserId });
            var result = new List<DialogInfo>();
            foreach (var g in groups)
            {
                Ad ad = _ads.FindAd(g.Key.AdId);
                result.Add(new DialogInfo
                {
                    AdId = g.Key.AdId,
                    OtherUserId = g.Key.Other,
                    AdTitle = ad == null ? "(объявление удалено)" : ad.Title,
                    OtherUserName = _ads.GetUserName(g.Key.Other),
                    LastDate = g.Max(m => m.SentAt),
                    UnreadCount = g.Count(m => m.ToUserId == userId && !m.IsRead)
                });
            }
            return result.OrderByDescending(d => d.LastDate).ToList();
        }

        public List<ChatMessage> GetMessages(int adId, int userId, int otherUserId)
        {
            return _db.Messages
                .Where(m => m.AdId == adId &&
                            ((m.FromUserId == userId && m.ToUserId == otherUserId) ||
                             (m.FromUserId == otherUserId && m.ToUserId == userId)))
                .OrderBy(m => m.SentAt)
                .ToList();
        }

        public void MarkRead(int adId, int userId, int otherUserId)
        {
            bool changed = false;
            foreach (ChatMessage m in _db.Messages.Where(m => m.AdId == adId && m.FromUserId == otherUserId &&
                                                          m.ToUserId == userId && !m.IsRead))
            {
                m.IsRead = true;
                changed = true;
            }
            if (!changed) return;
            string err;
            _db.TrySave(out err);
        }

        public bool TrySend(Ad ad, User from, int toUserId, string text, out string errMsg)
        {
            errMsg = "";
            if (from == null)
            {
                errMsg = "Войдите в систему";
                return false;
            }
            if (ad == null)
            {
                errMsg = "Объявление не найдено";
                return false;
            }
            text = (text ?? "").Trim();
            if (text.Length == 0)
            {
                errMsg = "Введите текст сообщения";
                return false;
            }
            if (toUserId == from.Id)
            {
                errMsg = "Нельзя отправить сообщение самому себе";
                return false;
            }
            if (_ads.FindUser(toUserId) == null)
            {
                errMsg = "Получатель не найден";
                return false;
            }
            var message = new ChatMessage
            {
                Id = Database.NextId(_db.Messages.Select(m => m.Id)),
                AdId = ad.Id,
                FromUserId = from.Id,
                ToUserId = toUserId,
                Text = text,
                SentAt = DateTime.Now,
                IsRead = false
            };
            _db.Messages.Add(message);
            _db.AddNotification(toUserId, "Новое сообщение от " + from.UserName + " по объявлению «" + ad.Title + "»");
            if (_db.TrySave(out errMsg)) return true;
            _db.Messages.Remove(message);
            _db.Notifications.RemoveAt(_db.Notifications.Count - 1);
            return false;
        }
    }
}
