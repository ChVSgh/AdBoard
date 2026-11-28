using System;
using System.IO;
using System.Windows.Forms;
using ModelsSpace;
using ServicesSpace;
using StorageSpace;

namespace WindowsFormsApp
{
    //общее состояние приложения: база данных, сервисы и текущий пользователь
    internal static class Session
    {
        public static Database Db;
        public static AuthService Auth;
        public static AdService Ads;
        public static MessageService Messages;
        public static ModerationService Moderation;
        //null - гость (не вошёл в систему)
        public static User CurrentUser;

        public static bool Init(out string errMsg)
        {
            string folder = Path.Combine(Application.StartupPath, "Data");
            Db = new Database(folder);
            if (!Db.TryLoad(out errMsg)) return false;
            //первый запуск: базы ещё нет, заполняем тестовыми данными
            if (Db.Users.Count == 0)
            {
                DemoData.Fill(Db);
                if (!Db.TrySave(out errMsg)) return false;
            }
            Auth = new AuthService(Db);
            Ads = new AdService(Db);
            Messages = new MessageService(Db, Ads);
            Moderation = new ModerationService(Db, Ads);
            return true;
        }

        public static bool ShowAuth(IWin32Window owner)
        {
            using (var form = new AuthForm())
            {
                if (form.ShowDialog(owner) != DialogResult.OK) return false;
                CurrentUser = form.LoggedUser;
                return true;
            }
        }

        //гость может только смотреть и искать; для остальных действий предлагаем войти
        public static bool RequireLogin(IWin32Window owner)
        {
            if (CurrentUser != null) return true;
            DialogResult answer = MessageBox.Show(
                "Для этого действия нужно войти в систему. Войти или зарегистрироваться сейчас?",
                "Требуется вход", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return false;
            return ShowAuth(owner);
        }
    }
}
