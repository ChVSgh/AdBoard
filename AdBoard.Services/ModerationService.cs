using System;
using System.Collections.Generic;
using System.Linq;
using ModelsSpace;
using StorageSpace;

namespace ServicesSpace
{
    public enum ComplaintAction
    {
        Reject = 0,
        HideAd = 1,
        DeleteAd = 2,
        BlockAuthor = 3
    }

    //FR-10, FR-11: жалобы, модерация, блокировки, категории
    public class ModerationService
    {
        private readonly Database _db;
        private readonly AdService _ads;

        public ModerationService(Database db, AdService ads)
        {
            _db = db;
            _ads = ads;
        }

        public bool TryCreateComplaint(Ad ad, User from, string reason, string comment, out string errMsg)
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
            if (string.IsNullOrWhiteSpace(reason))
            {
                errMsg = "Выберите причину жалобы";
                return false;
            }
            if (ad.AuthorId == from.Id)
            {
                errMsg = "Нельзя пожаловаться на своё объявление";
                return false;
            }
            if (_db.Complaints.Any(c => c.AdId == ad.Id && c.FromUserId == from.Id && c.Status == ComplaintStatus.New))
            {
                errMsg = "Вы уже отправили жалобу на это объявление";
                return false;
            }
            var complaint = new Complaint
            {
                Id = Database.NextId(_db.Complaints.Select(c => c.Id)),
                AdId = ad.Id,
                FromUserId = from.Id,
                Reason = reason,
                Comment = (comment ?? "").Trim(),
                CreatedAt = DateTime.Now,
                Status = ComplaintStatus.New,
                Resolution = ""
            };
            _db.Complaints.Add(complaint);
            if (_db.TrySave(out errMsg)) return true;
            _db.Complaints.Remove(complaint);
            return false;
        }

        public List<Complaint> GetComplaints()
        {
            return _db.Complaints
                .OrderBy(c => c.Status)
                .ThenByDescending(c => c.CreatedAt)
                .ToList();
        }

        public bool TryResolveComplaint(Complaint complaint, ComplaintAction action, User actor, out string errMsg)
        {
            errMsg = "";
            if (actor == null || !actor.IsStaff())
            {
                errMsg = "Недостаточно прав";
                return false;
            }
            if (complaint == null)
            {
                errMsg = "Выберите жалобу";
                return false;
            }
            if (complaint.Status != ComplaintStatus.New)
            {
                errMsg = "Жалоба уже обработана";
                return false;
            }
            Ad ad = _ads.FindAd(complaint.AdId);
            string resolution;
            if (action == ComplaintAction.Reject)
            {
                resolution = "жалоба отклонена, нарушений не найдено";
            }
            else
            {
                if (ad == null)
                {
                    errMsg = "Объявление не найдено";
                    return false;
                }
                if (action == ComplaintAction.DeleteAd)
                {
                    if (!_ads.TryChangeStatus(ad, AdStatus.Deleted, actor, out errMsg)) return false;
                    resolution = "объявление удалено";
                }
                else
                {
                    if (!_ads.TryChangeStatus(ad, AdStatus.Blocked, actor, out errMsg)) return false;
                    resolution = "объявление скрыто";
                    if (action == ComplaintAction.BlockAuthor)
                    {
                        User author = _ads.FindUser(ad.AuthorId);
                        if (!TrySetUserBlocked(author, true, actor, out errMsg)) return false;
                        resolution = "объявление скрыто, автор заблокирован";
                    }
                }
            }
            complaint.Status = action == ComplaintAction.Reject ? ComplaintStatus.Rejected : ComplaintStatus.Accepted;
            complaint.Resolution = resolution;
            string adTitle = ad == null ? "" : ad.Title;
            _db.AddNotification(complaint.FromUserId, "Жалоба на объявление «" + adTitle + "» рассмотрена: " + resolution);
            return _db.TrySave(out errMsg);
        }

        public bool TrySetUserBlocked(User target, bool blocked, User actor, out string errMsg)
        {
            errMsg = "";
            if (actor == null || !actor.IsStaff())
            {
                errMsg = "Недостаточно прав";
                return false;
            }
            if (target == null)
            {
                errMsg = "Выберите пользователя";
                return false;
            }
            if (target.Id == actor.Id || target.Role == UserRole.Admin)
            {
                errMsg = "Этого пользователя заблокировать нельзя";
                return false;
            }
            bool old = target.IsBlocked;
            target.IsBlocked = blocked;
            if (_db.TrySave(out errMsg)) return true;
            target.IsBlocked = old;
            return false;
        }

        public bool TryAddCategory(string name, int parentId, User actor, out string errMsg)
        {
            errMsg = "";
            if (actor == null || actor.Role != UserRole.Admin)
            {
                errMsg = "Управлять категориями может только администратор";
                return false;
            }
            name = (name ?? "").Trim();
            if (name.Length == 0)
            {
                errMsg = "Введите название категории";
                return false;
            }
            if (parentId != 0 && !_db.Categories.Any(c => c.Id == parentId && c.ParentId == 0))
            {
                errMsg = "Родителем может быть только категория верхнего уровня";
                return false;
            }
            if (_db.Categories.Any(c => c.ParentId == parentId && c.Name.ToLowerInvariant() == name.ToLowerInvariant()))
            {
                errMsg = "Такая категория уже существует";
                return false;
            }
            var category = new Category
            {
                Id = Database.NextId(_db.Categories.Select(c => c.Id)),
                Name = name,
                ParentId = parentId
            };
            _db.Categories.Add(category);
            if (_db.TrySave(out errMsg)) return true;
            _db.Categories.Remove(category);
            return false;
        }
    }
}
