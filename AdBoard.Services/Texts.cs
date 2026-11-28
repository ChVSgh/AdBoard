using ModelsSpace;

namespace ServicesSpace
{
    //текстовые представления перечислений и справочники для интерфейса
    public static class Texts
    {
        public static readonly string[] ComplaintReasons =
        {
            "Спам",
            "Дубль объявления",
            "Запрещённый товар или услуга",
            "Мошенничество",
            "Оскорбления",
            "Ложная информация",
            "Публикация чужих персональных данных"
        };

        public static string StatusText(AdStatus status)
        {
            switch (status)
            {
                case AdStatus.Active: return "Активно";
                case AdStatus.Sold: return "Продано";
                case AdStatus.Deleted: return "Удалено";
                case AdStatus.Blocked: return "Заблокировано";
            }
            return "";
        }

        public static string RoleText(UserRole role)
        {
            switch (role)
            {
                case UserRole.User: return "Пользователь";
                case UserRole.Moderator: return "Модератор";
                case UserRole.Admin: return "Администратор";
            }
            return "";
        }

        public static string ComplaintStatusText(ComplaintStatus status)
        {
            switch (status)
            {
                case ComplaintStatus.New: return "Новая";
                case ComplaintStatus.Accepted: return "Принята";
                case ComplaintStatus.Rejected: return "Отклонена";
            }
            return "";
        }
    }
}
