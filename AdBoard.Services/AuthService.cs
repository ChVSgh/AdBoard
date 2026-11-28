using System;
using System.Linq;
using ModelsSpace;
using StorageSpace;

namespace ServicesSpace
{
    //FR-01: регистрация и вход
    public class AuthService
    {
        public const int MinPasswordLength = 6;

        private readonly Database _db;

        public AuthService(Database db)
        {
            _db = db;
        }

        public bool TryRegister(string userName, string email, string password, string password2,
            out User user, out string errMsg)
        {
            user = null;
            errMsg = "";
            userName = (userName ?? "").Trim();
            email = (email ?? "").Trim().ToLowerInvariant();
            if (userName.Length == 0 || email.Length == 0 || string.IsNullOrEmpty(password))
            {
                errMsg = "Заполните все поля";
                return false;
            }
            if (!IsEmailValid(email))
            {
                errMsg = "Некорректный email";
                return false;
            }
            if (password.Length < MinPasswordLength)
            {
                errMsg = $"Пароль слишком короткий (минимум {MinPasswordLength} символов)";
                return false;
            }
            if (password != password2)
            {
                errMsg = "Пароли не совпадают";
                return false;
            }
            if (_db.Users.Any(u => u.Email == email))
            {
                errMsg = "Пользователь уже существует";
                return false;
            }
            string salt = PasswordHasher.CreateSalt();
            var newUser = new User
            {
                Id = Database.NextId(_db.Users.Select(u => u.Id)),
                UserName = userName,
                Email = email,
                Salt = salt,
                PasswordHash = PasswordHasher.Hash(password, salt),
                Role = UserRole.User,
                IsBlocked = false,
                RegisteredAt = DateTime.Now
            };
            _db.Users.Add(newUser);
            if (!_db.TrySave(out errMsg))
            {
                _db.Users.Remove(newUser);
                return false;
            }
            user = newUser;
            return true;
        }

        public bool TryLogin(string email, string password, out User user, out string errMsg)
        {
            user = null;
            errMsg = "";
            email = (email ?? "").Trim().ToLowerInvariant();
            if (email.Length == 0 || string.IsNullOrEmpty(password))
            {
                errMsg = "Заполните все поля";
                return false;
            }
            User found = _db.Users.FirstOrDefault(u => u.Email == email);
            if (found == null || found.PasswordHash != PasswordHasher.Hash(password, found.Salt))
            {
                errMsg = "Неверные данные, попробуйте ещё раз";
                return false;
            }
            if (found.IsBlocked)
            {
                errMsg = "Аккаунт заблокирован администратором";
                return false;
            }
            user = found;
            return true;
        }

        private bool IsEmailValid(string email)
        {
            int at = email.IndexOf('@');
            if (at < 1 || at != email.LastIndexOf('@')) return false;
            int dot = email.LastIndexOf('.');
            return dot > at + 1 && dot < email.Length - 1 && email.IndexOf(' ') < 0;
        }
    }
}
