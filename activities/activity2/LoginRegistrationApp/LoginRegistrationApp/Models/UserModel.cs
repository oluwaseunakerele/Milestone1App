using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using System.Security.Cryptography;

namespace LoginRegistrationApp.Models
{
    public class UserModel
    {

        public int Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public byte[] Salt { get; set; }
        public string Groups { get; set; }

        public UserModel()
        {
            Username = "";
            PasswordHash = "";
            Salt = [];
            Groups = "";
        }

        public UserModel(string username, string password)
        {
            Username = username;
            SetPassword(password);
        }

        public void SetPassword(string password)
        {
            // Generate random salt
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            // Derive a 32-byte key
            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256);
            byte[] hash = pbkdf2.GetBytes(32);

            Salt = salt;
            PasswordHash = Convert.ToBase64String(hash);
        }

        public bool VerifyPassword(string password)
        {
            using var pbkdf2 = new Rfc2898DeriveBytes(password, Salt, 100000, HashAlgorithmName.SHA256);
            byte[] newHash = pbkdf2.GetBytes(32);

            return CryptographicOperations.FixedTimeEquals(Convert.FromBase64String(PasswordHash), newHash);
        }
    }
}
