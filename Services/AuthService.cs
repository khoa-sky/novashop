using System;
using System.Data.Entity;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using NovaShop.Models;

namespace NovaShop.Services
{
    public static class AuthService
    {
        private const string SessionUserKey = "User";
        private const string Pbkdf2Prefix = "PBKDF2";
        private const int Pbkdf2Iterations = 100000;
        private const int Pbkdf2SaltSize = 16;
        private const int Pbkdf2HashSize = 32;
        private static readonly Regex EmailPattern = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
        private static readonly Regex PhoneAllowedCharsPattern = new Regex(@"^[0-9\s\+\-\.\(\)]+$", RegexOptions.Compiled);

        public static string HashPassword(string plainText)
        {
            if (string.IsNullOrEmpty(plainText)) return string.Empty;

            byte[] salt = new byte[Pbkdf2SaltSize];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(plainText, salt, Pbkdf2Iterations, HashAlgorithmName.SHA256))
            {
                byte[] derived = pbkdf2.GetBytes(Pbkdf2HashSize);
                return string.Format(
                    "{0}${1}${2}${3}",
                    Pbkdf2Prefix,
                    Pbkdf2Iterations,
                    Convert.ToBase64String(salt),
                    Convert.ToBase64String(derived));
            }
        }

        public static bool VerifyPassword(string plainText, string storedHash, out bool needsRehash)
        {
            needsRehash = false;
            if (string.IsNullOrEmpty(plainText) || string.IsNullOrWhiteSpace(storedHash))
            {
                return false;
            }

            string trimmedHash = storedHash.Trim();

            // 1. Định dạng PBKDF2 mới: PBKDF2$<iterations>$<saltBase64>$<hashBase64>
            if (trimmedHash.StartsWith(Pbkdf2Prefix + "$", StringComparison.Ordinal))
            {
                string[] parts = trimmedHash.Split('$');
                int iterations;
                if (parts.Length != 4 || !int.TryParse(parts[1], out iterations) || iterations < 10000)
                {
                    return false;
                }

                byte[] salt;
                byte[] expectedHash;
                try
                {
                    salt = Convert.FromBase64String(parts[2]);
                    expectedHash = Convert.FromBase64String(parts[3]);
                }
                catch (FormatException)
                {
                    return false;
                }

                if (salt.Length < 8 || expectedHash.Length < 16)
                {
                    return false;
                }

                using (var pbkdf2 = new Rfc2898DeriveBytes(plainText, salt, iterations, HashAlgorithmName.SHA256))
                {
                    byte[] actualHash = pbkdf2.GetBytes(expectedHash.Length);
                    bool matched = FixedTimeEquals(actualHash, expectedHash);
                    if (matched && iterations < Pbkdf2Iterations)
                    {
                        needsRehash = true;
                    }
                    return matched;
                }
            }

            // 2. Tương thích ngược SHA-256 cũ (64 ký tự hex): xác thực & đánh dấu nâng cấp lên PBKDF2
            string legacySha256 = ComputeLegacySha256Hex(plainText);
            bool legacyMatched = FixedTimeEquals(
                Encoding.ASCII.GetBytes(legacySha256),
                Encoding.ASCII.GetBytes(trimmedHash.ToLowerInvariant()));
            if (legacyMatched)
            {
                needsRehash = true;
            }
            return legacyMatched;
        }

        private static string ComputeLegacySha256Hex(string plainText)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(plainText));
                var sb = new StringBuilder(bytes.Length * 2);
                foreach (byte b in bytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }

        private static bool FixedTimeEquals(byte[] left, byte[] right)
        {
            if (left == null || right == null || left.Length != right.Length)
            {
                return false;
            }

            int diff = 0;
            for (int i = 0; i < left.Length; i++)
            {
                diff |= left[i] ^ right[i];
            }
            return diff == 0;
        }

        public static User GetCurrentUser()
        {
            if (HttpContext.Current == null || HttpContext.Current.Session == null)
                return null;

            return HttpContext.Current.Session[SessionUserKey] as User;
        }

        public static bool IsAdmin()
        {
            var user = GetCurrentUser();
            return user != null && string.Equals(user.Role, "Admin", StringComparison.OrdinalIgnoreCase);
        }

        public static User Login(string email, string password, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                errorMessage = "Vui lòng nhập đầy đủ Email và Mật khẩu.";
                return null;
            }

            string cleanEmail = email.Trim().ToLowerInvariant();

            using (var db = new ShopDbContext())
            {
                var user = db.Users.FirstOrDefault(u => u.Email.ToLower() == cleanEmail);
                bool needsRehash;
                if (user == null || !VerifyPassword(password, user.PasswordHash, out needsRehash))
                {
                    errorMessage = "Email hoặc mật khẩu không chính xác.";
                    return null;
                }

                if (!user.IsActive)
                {
                    errorMessage = "Tài khoản của bạn đang bị tạm khóa. Vui lòng liên hệ quản trị viên.";
                    return null;
                }

                // Tự động nâng cấp mật khẩu SHA-256 cũ lên PBKDF2 ngay khi đăng nhập thành công
                if (needsRehash)
                {
                    user.PasswordHash = HashPassword(password);
                    db.SaveChanges();
                }

                if (HttpContext.Current != null && HttpContext.Current.Session != null)
                {
                    HttpContext.Current.Session.Remove(AIChatService.ConversationKey);
                    SyncSessionUser(user);
                }

                return user;
            }
        }

        public static User Register(string fullName, string email, string phone, string address, string password, out string errorMessage)
        {
            errorMessage = string.Empty;

            string cleanName = (fullName ?? string.Empty).Trim();
            if (cleanName.Length == 0)
            {
                errorMessage = "Vui lòng nhập họ và tên.";
                return null;
            }

            if (cleanName.Length > 100)
            {
                errorMessage = "Họ và tên tối đa 100 ký tự.";
                return null;
            }

            string cleanEmail = (email ?? string.Empty).Trim().ToLowerInvariant();
            if (cleanEmail.Length == 0 || !EmailPattern.IsMatch(cleanEmail))
            {
                errorMessage = "Vui lòng nhập địa chỉ email hợp lệ.";
                return null;
            }

            if (cleanEmail.Length > 150)
            {
                errorMessage = "Email tối đa 150 ký tự.";
                return null;
            }

            string cleanPhone = (phone ?? string.Empty).Trim();
            if (cleanPhone.Length > 20)
            {
                errorMessage = "Số điện thoại tối đa 20 ký tự.";
                return null;
            }

            string cleanAddress = (address ?? string.Empty).Trim();
            if (cleanAddress.Length > 300)
            {
                errorMessage = "Địa chỉ tối đa 300 ký tự.";
                return null;
            }

            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            {
                errorMessage = "Mật khẩu phải có ít nhất 6 ký tự.";
                return null;
            }

            using (var db = new ShopDbContext())
            {
                if (db.Users.Any(u => u.Email.ToLower() == cleanEmail))
                {
                    errorMessage = "Email này đã được đăng ký. Vui lòng sử dụng email khác hoặc đăng nhập.";
                    return null;
                }

                var newUser = new User
                {
                    FullName = cleanName,
                    Email = cleanEmail,
                    Phone = cleanPhone,
                    Address = cleanAddress,
                    PasswordHash = HashPassword(password),
                    Role = "Customer",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };

                db.Users.Add(newUser);
                db.SaveChanges();

                if (HttpContext.Current != null && HttpContext.Current.Session != null)
                {
                    HttpContext.Current.Session.Remove(AIChatService.ConversationKey);
                    HttpContext.Current.Session[SessionUserKey] = newUser;
                }

                return newUser;
            }
        }

        public static void Logout()
        {
            if (HttpContext.Current != null && HttpContext.Current.Session != null)
            {
                HttpContext.Current.Session.Remove(AIChatService.ConversationKey);
                HttpContext.Current.Session.Remove(SessionUserKey);
            }
        }

        public static User GetUserById(int userId)
        {
            if (userId <= 0) return null;

            using (var db = new ShopDbContext())
            {
                var user = db.Users.AsNoTracking().FirstOrDefault(u => u.UserID == userId);
                if (user != null && HttpContext.Current != null && HttpContext.Current.Session != null)
                {
                    var current = HttpContext.Current.Session[SessionUserKey] as User;
                    if (current != null && current.UserID == user.UserID)
                    {
                        HttpContext.Current.Session[SessionUserKey] = user;
                    }
                }
                return user;
            }
        }

        public static bool UpdateProfile(int userId, string fullName, string phone, string address, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (userId <= 0)
            {
                errorMessage = "Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại.";
                return false;
            }

            string cleanName = (fullName ?? string.Empty).Trim();
            if (cleanName.Length == 0)
            {
                errorMessage = "Vui lòng nhập họ và tên.";
                return false;
            }
            if (cleanName.Length > 100)
            {
                errorMessage = "Họ và tên tối đa 100 ký tự.";
                return false;
            }

            string cleanPhone = (phone ?? string.Empty).Trim();
            if (cleanPhone.Length > 0)
            {
                if (cleanPhone.Length > 20 || !PhoneAllowedCharsPattern.IsMatch(cleanPhone))
                {
                    errorMessage = "Số điện thoại chỉ được chứa chữ số, khoảng trắng, dấu '+' hoặc '-' và tối đa 20 ký tự.";
                    return false;
                }

                int digitCount = cleanPhone.Count(char.IsDigit);
                if (digitCount < 9 || digitCount > 15)
                {
                    errorMessage = "Số điện thoại cần có từ 9 đến 15 chữ số.";
                    return false;
                }
            }

            string cleanAddress = (address ?? string.Empty).Trim();
            if (cleanAddress.Length > 300)
            {
                errorMessage = "Địa chỉ giao hàng tối đa 300 ký tự.";
                return false;
            }

            using (var db = new ShopDbContext())
            {
                var user = db.Users.FirstOrDefault(u => u.UserID == userId);
                if (user == null)
                {
                    errorMessage = "Không tìm thấy thông tin tài khoản.";
                    return false;
                }

                if (!user.IsActive)
                {
                    errorMessage = "Tài khoản của bạn đang bị tạm khóa.";
                    return false;
                }

                user.FullName = cleanName;
                user.Phone = cleanPhone;
                user.Address = cleanAddress;
                db.SaveChanges();

                SyncSessionUser(user);
                return true;
            }
        }

        public static bool ChangePassword(int userId, string currentPassword, string newPassword, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (userId <= 0)
            {
                errorMessage = "Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại.";
                return false;
            }

            if (string.IsNullOrEmpty(currentPassword))
            {
                errorMessage = "Vui lòng nhập mật khẩu hiện tại.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
            {
                errorMessage = "Mật khẩu mới phải có ít nhất 6 ký tự.";
                return false;
            }

            if (newPassword.Length > 100)
            {
                errorMessage = "Mật khẩu mới tối đa 100 ký tự.";
                return false;
            }

            if (string.Equals(currentPassword, newPassword, StringComparison.Ordinal))
            {
                errorMessage = "Mật khẩu mới không được trùng với mật khẩu hiện tại.";
                return false;
            }

            using (var db = new ShopDbContext())
            {
                var user = db.Users.FirstOrDefault(u => u.UserID == userId);
                if (user == null)
                {
                    errorMessage = "Không tìm thấy thông tin tài khoản.";
                    return false;
                }

                if (!user.IsActive)
                {
                    errorMessage = "Tài khoản của bạn đang bị tạm khóa.";
                    return false;
                }

                bool unusedRehash;
                if (!VerifyPassword(currentPassword, user.PasswordHash, out unusedRehash))
                {
                    errorMessage = "Mật khẩu hiện tại không chính xác.";
                    return false;
                }

                user.PasswordHash = HashPassword(newPassword);
                db.SaveChanges();

                SyncSessionUser(user);
                return true;
            }
        }

        private static void SyncSessionUser(User source)
        {
            if (source == null || HttpContext.Current == null || HttpContext.Current.Session == null)
            {
                return;
            }

            HttpContext.Current.Session[SessionUserKey] = new User
            {
                UserID = source.UserID,
                FullName = source.FullName,
                Email = source.Email,
                PasswordHash = source.PasswordHash,
                Phone = source.Phone,
                Address = source.Address,
                Role = source.Role,
                IsActive = source.IsActive,
                CreatedAt = source.CreatedAt
            };
        }
    }
}
