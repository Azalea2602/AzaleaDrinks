using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace AzaleaDrinks.Models
{
    public static class AccountRepository
    {
        public static string Hash(string value)
        {
            using (var sha = SHA256.Create())
            {
                return Convert.ToBase64String(
                    sha.ComputeHash(Encoding.UTF8.GetBytes(value ?? "")));
            }
        }

        public static bool Register(string name, string email, string password)
        {
            using (AzaleaDrinks.Entities1 db = new AzaleaDrinks.Entities1())
            {
                try
                {
                    User user = new User
                    {
                        FullName = name.Trim(),
                        Email = email.Trim().ToLower(),
                        PasswordHash = Hash(password),
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    };

                    db.Users.Add(user);
                    db.SaveChanges();
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }

        public static int Login(string email, string password)
        {
            using (AzaleaDrinks.Entities1 db = new AzaleaDrinks.Entities1())
            {
                string hashedPassword = Hash(password);

                var user = db.Users.FirstOrDefault(u =>
                    u.Email == email.Trim().ToLower() &&
                    u.PasswordHash == hashedPassword &&
                    u.IsActive);

                return user == null ? 0 : user.UserId;
            }
        }

        public static string Name(int userId)
        {
            using (AzaleaDrinks.Entities1 db = new AzaleaDrinks.Entities1())
            {
                var user = db.Users.FirstOrDefault(u => u.UserId == userId);

                return user == null ? "" : user.FullName;
            }
        }
    }
}