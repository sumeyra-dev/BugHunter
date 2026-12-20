using System;
using System.Data.SQLite;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using BugHunter.Database;
using BugHunter.Models;

namespace BugHunter.Services
{
    public class AuthResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public User User { get; set; }

        public static AuthResult Ok(User user, string message = "")
        {
            return new AuthResult { Success = true, User = user, Message = message };
        }

        public static AuthResult Fail(string message)
        {
            return new AuthResult { Success = false, Message = message };
        }
    }

    /// <summary>
    /// Kullanici kayit ve giris islemlerini PBKDF2 + benzersiz salt ile guvenli sekilde yonetir.
    /// </summary>
    public class AuthenticationService
    {
        private const int SaltSizeBytes = 16;
        private const int HashSizeBytes = 32;
        private const int Pbkdf2Iterations = 100000;

        private readonly DatabaseManager _dbManager;

        public AuthenticationService(DatabaseManager dbManager)
        {
            _dbManager = dbManager;
        }

        /// <summary>
        /// Yeni kullanici kaydi olusturur ve parolayi PBKDF2 ile hashleyerek veritabanina kaydeder.
        /// </summary>
        public AuthResult Register(string username, string email, string password, string confirmPassword)
        {
            username = (username ?? string.Empty).Trim();
            email = (email ?? string.Empty).Trim();

            if (string.IsNullOrEmpty(username))
                return AuthResult.Fail("Kullanıcı adı boş bırakılamaz.");

            if (username.Length < 3 || username.Length > 30)
                return AuthResult.Fail("Kullanıcı adı 3 ile 30 karakter arasında olmalıdır.");

            if (!Regex.IsMatch(username, @"^[a-zA-Z0-9_.-]+$"))
                return AuthResult.Fail("Kullanıcı adı yalnızca harf, rakam, '.', '_' ve '-' karakterlerini içerebilir.");

            if (string.IsNullOrEmpty(email))
                return AuthResult.Fail("E-posta adresi boş bırakılamaz.");

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                return AuthResult.Fail("Lütfen geçerli bir e-posta adresi giriniz.");

            if (string.IsNullOrEmpty(password))
                return AuthResult.Fail("Şifre boş bırakılamaz.");

            if (password.Length < 6)
                return AuthResult.Fail("Şifre en az 6 karakter olmalıdır.");

            if (password != confirmPassword)
                return AuthResult.Fail("Şifre ve şifre tekrarı birbiriyle eşleşmiyor.");

            try
            {
                using (var connection = _dbManager.CreateConnection())
                {
                    if (ExistsByUsername(connection, username))
                        return AuthResult.Fail("Bu kullanıcı adı zaten kullanılıyor.");

                    if (ExistsByEmail(connection, email))
                        return AuthResult.Fail("Bu e-posta adresi zaten kayıtlı.");

                    string saltBase64;
                    string hashBase64;
                    CreatePasswordHash(password, out hashBase64, out saltBase64);

                    DateTime regDate = DateTime.Now;
                    const string insertSql = @"
INSERT INTO Users (Username, Email, PasswordHash, PasswordSalt, TotalXP, RegistrationDate)
VALUES (@Username, @Email, @PasswordHash, @PasswordSalt, 0, @RegistrationDate);
SELECT last_insert_rowid();";

                    int userId;
                    using (var cmd = new SQLiteCommand(insertSql, connection))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@PasswordHash", hashBase64);
                        cmd.Parameters.AddWithValue("@PasswordSalt", saltBase64);
                        cmd.Parameters.AddWithValue("@RegistrationDate", regDate.ToString("yyyy-MM-dd HH:mm:ss"));
                        userId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    var user = new User
                    {
                        UserId = userId,
                        Username = username,
                        Email = email,
                        PasswordHash = hashBase64,
                        PasswordSalt = saltBase64,
                        TotalXP = 0,
                        RegistrationDate = regDate
                    };

                    return AuthResult.Ok(user, "Kayıt işlemi başarıyla tamamlandı!");
                }
            }
            catch (SQLiteException ex)
            {
                if (ex.Message != null && ex.Message.IndexOf("UNIQUE", StringComparison.OrdinalIgnoreCase) >= 0)
                    return AuthResult.Fail("Bu kullanıcı adı veya e-posta adresi zaten kayıtlı.");
                return AuthResult.Fail("Veritabanı hatası oluştu: " + ex.Message);
            }
            catch (Exception ex)
            {
                return AuthResult.Fail("Kayıt sırasında beklenmeyen bir hata oluştu: " + ex.Message);
            }
        }

        /// <summary>
        /// Kullanici adi veya e-posta ve parola ile oturum acma islemini gerceklestirir.
        /// </summary>
        public AuthResult Login(string usernameOrEmail, string password)
        {
            usernameOrEmail = (usernameOrEmail ?? string.Empty).Trim();

            if (string.IsNullOrEmpty(usernameOrEmail))
                return AuthResult.Fail("Kullanıcı adı veya e-posta giriniz.");

            if (string.IsNullOrEmpty(password))
                return AuthResult.Fail("Şifrenizi giriniz.");

            try
            {
                using (var connection = _dbManager.CreateConnection())
                {
                    const string sql = @"
SELECT UserId, Username, Email, PasswordHash, PasswordSalt, TotalXP, RegistrationDate
FROM Users
WHERE Username = @Input OR Email = @Input
LIMIT 1;";

                    using (var cmd = new SQLiteCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@Input", usernameOrEmail);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                                return AuthResult.Fail("Kullanıcı adı/e-posta veya şifre hatalı.");

                            string storedHash = reader.GetString(3);
                            string storedSalt = reader.GetString(4);

                            if (!VerifyPassword(password, storedHash, storedSalt))
                                return AuthResult.Fail("Kullanıcı adı/e-posta veya şifre hatalı.");

                            DateTime regDate;
                            DateTime.TryParse(reader.GetString(6), out regDate);

                            var user = new User
                            {
                                UserId = reader.GetInt32(0),
                                Username = reader.GetString(1),
                                Email = reader.GetString(2),
                                PasswordHash = storedHash,
                                PasswordSalt = storedSalt,
                                TotalXP = reader.GetInt32(5),
                                RegistrationDate = regDate
                            };

                            return AuthResult.Ok(user, "Giriş başarılı!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return AuthResult.Fail("Giriş sırasında bir hata oluştu: " + ex.Message);
            }
        }

        public User GetUserById(int userId)
        {
            using (var connection = _dbManager.CreateConnection())
            {
                const string sql = @"
SELECT UserId, Username, Email, PasswordHash, PasswordSalt, TotalXP, RegistrationDate
FROM Users
WHERE UserId = @UserId
LIMIT 1;";

                using (var cmd = new SQLiteCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return null;

                        DateTime regDate;
                        DateTime.TryParse(reader.GetString(6), out regDate);

                        return new User
                        {
                            UserId = reader.GetInt32(0),
                            Username = reader.GetString(1),
                            Email = reader.GetString(2),
                            PasswordHash = reader.GetString(3),
                            PasswordSalt = reader.GetString(4),
                            TotalXP = reader.GetInt32(5),
                            RegistrationDate = regDate
                        };
                    }
                }
            }
        }

        private bool ExistsByUsername(SQLiteConnection connection, string username)
        {
            using (var cmd = new SQLiteCommand("SELECT COUNT(*) FROM Users WHERE Username = @Username;", connection))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
            }
        }

        private bool ExistsByEmail(SQLiteConnection connection, string email)
        {
            using (var cmd = new SQLiteCommand("SELECT COUNT(*) FROM Users WHERE Email = @Email;", connection))
            {
                cmd.Parameters.AddWithValue("@Email", email);
                return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
            }
        }

        public static void CreatePasswordHash(string password, out string hashBase64, out string saltBase64)
        {
            byte[] salt = new byte[SaltSizeBytes];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Pbkdf2Iterations))
            {
                byte[] hash = pbkdf2.GetBytes(HashSizeBytes);
                saltBase64 = Convert.ToBase64String(salt);
                hashBase64 = Convert.ToBase64String(hash);
            }
        }

        public static bool VerifyPassword(string password, string storedHashBase64, string storedSaltBase64)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHashBase64) || string.IsNullOrEmpty(storedSaltBase64))
                return false;

            byte[] salt;
            byte[] expectedHash;
            try
            {
                salt = Convert.FromBase64String(storedSaltBase64);
                expectedHash = Convert.FromBase64String(storedHashBase64);
            }
            catch
            {
                return false;
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Pbkdf2Iterations))
            {
                byte[] actualHash = pbkdf2.GetBytes(expectedHash.Length);
                return FixedTimeEquals(actualHash, expectedHash);
            }
        }

        private static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length)
                return false;

            int diff = 0;
            for (int i = 0; i < a.Length; i++)
            {
                diff |= a[i] ^ b[i];
            }
            return diff == 0;
        }
    }
}
