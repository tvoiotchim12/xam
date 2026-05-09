using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using System.Drawing;

namespace ChatClient
{
    public static class CryptoHelper
    {
        private static Dictionary<string, RoomKeys> roomKeys = new Dictionary<string, RoomKeys>();

        public class RoomKeys
        {
            public byte[] Key { get; set; }
            public byte[] IV { get; set; }
        }

        public static bool HasKey(string roomId)
        {
            return roomKeys.ContainsKey(roomId);
        }

        public static RoomKeys GenerateRoomKey()
        {
            using (Aes aes = Aes.Create())
            {
                aes.KeySize = 256;
                aes.GenerateKey();
                aes.GenerateIV();
                return new RoomKeys { Key = aes.Key, IV = aes.IV };
            }
        }

        public static void StoreRoomKey(string roomId, RoomKeys keys)
        {
            roomKeys[roomId] = keys;
            SaveKeysToFile();
        }

        public static RoomKeys GetRoomKeys(string roomId)
        {
            return roomKeys.ContainsKey(roomId) ? roomKeys[roomId] : null;
        }

        // Генерация пары ключей RSA
        public static (string publicKey, string privateKey) GenerateRSAKeys()
        {
            using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(2048))
            {
                string publicKey = rsa.ToXmlString(false);
                string privateKey = rsa.ToXmlString(true);
                return (publicKey, privateKey);
            }
        }

        // Шифрование AES-ключа с помощью RSA
        public static byte[] EncryptAESKeyWithRSA(byte[] aesKey, byte[] aesIV, string publicKeyXml)
        {
            // Объединяем ключ и IV
            byte[] combined = new byte[aesKey.Length + aesIV.Length];
            Array.Copy(aesKey, 0, combined, 0, aesKey.Length);
            Array.Copy(aesIV, 0, combined, aesKey.Length, aesIV.Length);

            using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider())
            {
                rsa.FromXmlString(publicKeyXml);
                return rsa.Encrypt(combined, true);
            }
        }

        // Расшифровка AES-ключа с помощью RSA
        public static (byte[] key, byte[] iv) DecryptAESKeyWithRSA(byte[] encryptedKey, string privateKeyXml)
        {
            using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider())
            {
                rsa.FromXmlString(privateKeyXml);
                byte[] decrypted = rsa.Decrypt(encryptedKey, true);

                byte[] key = new byte[32];  // AES-256
                byte[] iv = new byte[16];   // IV
                Array.Copy(decrypted, 0, key, 0, 32);
                Array.Copy(decrypted, 32, iv, 0, 16);

                return (key, iv);
            }
        }

        // Шифрование/расшифровка аватарки (использует ключ avatars_global из JSON)
        public static byte[] EncryptAvatar(byte[] imageData, string userName)
        {
            string roomId = $"avatar_{userName}";
            if (!HasKey(roomId))
            {
                var keys = GenerateRoomKey();
                StoreRoomKey(roomId, keys);
            }
            return EncryptFile(imageData, roomId);
        }

        public static byte[] DecryptAvatar(byte[] encryptedData, string userName)
        {
            return DecryptFile(encryptedData, $"avatar_{userName}");
        }

        // byte[] в Image
        public static Image ByteArrayToImage(byte[] data)
        {
            if (data == null || data.Length == 0) return null;
            using (MemoryStream ms = new MemoryStream(data))
            {
                return Image.FromStream(ms);
            }
        }

        // Image в byte[]
        public static byte[] ImageToByteArray(Image image)
        {
            if (image == null) return null;
            using (MemoryStream ms = new MemoryStream())
            {
                image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }

        // Зашифровать файл
        public static byte[] EncryptFile(byte[] fileData, string roomId)
        {
            if (!roomKeys.ContainsKey(roomId))
                return fileData;

            var keys = roomKeys[roomId];

            using (Aes aes = Aes.Create())
            {
                aes.Key = keys.Key;
                aes.IV = keys.IV;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(fileData, 0, fileData.Length);
                    }
                    return ms.ToArray();
                }
            }
        }

        // Расшифровать файл
        public static byte[] DecryptFile(byte[] encryptedData, string roomId)
        {
            if (!roomKeys.ContainsKey(roomId))
                return encryptedData;

            var keys = roomKeys[roomId];

            using (Aes aes = Aes.Create())
            {
                aes.Key = keys.Key;
                aes.IV = keys.IV;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (MemoryStream ms = new MemoryStream(encryptedData))
                using (CryptoStream cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read))
                using (MemoryStream result = new MemoryStream())
                {
                    cs.CopyTo(result);
                    return result.ToArray();
                }
            }
        }

        public static string EncryptForRoom(string plainText, string roomId)
        {
            if (!roomKeys.ContainsKey(roomId)) return plainText;

            var keys = roomKeys[roomId];
            using (Aes aes = Aes.Create())
            {
                aes.Key = keys.Key;
                aes.IV = keys.IV;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                    using (StreamWriter sw = new StreamWriter(cs))
                    {
                        sw.Write(plainText);
                    }
                    return Convert.ToBase64String(ms.ToArray());
                }
            }
        }

        public static string DecryptFromRoom(string cipherText, string roomId)
        {
            if (!roomKeys.ContainsKey(roomId)) return cipherText;

            var keys = roomKeys[roomId];
            using (Aes aes = Aes.Create())
            {
                aes.Key = keys.Key;
                aes.IV = keys.IV;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (MemoryStream ms = new MemoryStream(Convert.FromBase64String(cipherText)))
                using (CryptoStream cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read))
                using (StreamReader sr = new StreamReader(cs))
                {
                    return sr.ReadToEnd();
                }
            }
        }

        private static void SaveKeysToFile()
        {
            var json = JsonConvert.SerializeObject(roomKeys);
            File.WriteAllText("chat_keys.json", json);
        }

        public static void LoadKeysFromFile()
        {
            if (File.Exists("chat_keys.json"))
            {
                var json = File.ReadAllText("chat_keys.json");
                roomKeys = JsonConvert.DeserializeObject<Dictionary<string, RoomKeys>>(json);
            }


            if (!roomKeys.ContainsKey("general"))
            {
                byte[] key = Convert.FromBase64String("dJKEhBhu1S3iYSYn4FBVbTU8YVn5AlqncXz7sLeH/iE=");
                byte[] iv = Convert.FromBase64String("KnLBgnRy74VL5lnjaRFCww==");
                roomKeys["general"] = new RoomKeys { Key = key, IV = iv };
                SaveKeysToFile();
            }
        }
    }
}