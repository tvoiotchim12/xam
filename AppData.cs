using System;
using System.Collections.Generic;

namespace ChatClient
{
    // Текущий пользователь приложения
    public static class CurrentUser
    {
        public static int Id { get; set; }
        public static string Username { get; set; }
        public static string Nickname { get; set; }
        public static string AvatarBase64 { get; set; }
        public static byte[] AvatarData { get; set; }
        public static bool IsLoggedIn { get; set; } = false;
        public static string RSAPublicKey { get; set; }
        public static string RSAPrivateKey { get; set; }

        public static void Logout()
        {
            Id = 0;
            Username = null;
            Nickname = null;
            AvatarBase64 = null;
            AvatarData = null;
            RSAPublicKey = null;
            RSAPrivateKey = null;
            IsLoggedIn = false;
        }

        public static string DisplayName => string.IsNullOrEmpty(Nickname) ? Username : Nickname;
    }

    public class RSAKeys
    {
        public string PublicKey { get; set; }
        public string PrivateKey { get; set; }
    }

    // Контакт (другой пользователь)
    public class Contact
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Nickname { get; set; }
        public string AvatarBase64 { get; set; }
        public bool IsOnline { get; set; }
        public DateTime LastSeen { get; set; }

        public string DisplayName => string.IsNullOrEmpty(Nickname) ? Username : Nickname;
        public override string ToString() => DisplayName;
    }

    // Данные для входа
    public class LoginRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    // Данные для регистрации
    public class RegisterRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Nickname { get; set; }
    }

    // Ответ от сервера
    public class ServerResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Nickname { get; set; }
    }

    // Список контактов
    public static class ContactsManager
    {
        public static List<Contact> Contacts = new List<Contact>();

        public static Contact GetContact(int id)
        {
            return Contacts.Find(c => c.Id == id);
        }

        public static Contact GetContact(string username)
        {
            return Contacts.Find(c => c.Username == username);
        }
    }
}