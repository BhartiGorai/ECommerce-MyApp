//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Security.Cryptography;
//using System.Text;
//using System.Threading.Tasks;

//namespace ECommerce_MyApp.Application.Helpers
//{
//    public class EncryptionHelper
//    {
//        private readonly byte[] _keyBytes;

//        public EncryptionHelper(IConfiguration configuration)
//        {
//            string keyHex = configuration["AppSettings:EncryptionKey"];

//            if (string.IsNullOrEmpty(keyHex))
//                throw new Exception("Encryption key not found in appsettings.json.");

//            _keyBytes = Convert.FromHexString(keyHex);
//        }

//        public string Encrypt(string plainText)
//        {
//            using (Aes aes = Aes.Create())
//            {
//                aes.Key = _keyBytes;
//                aes.GenerateIV();

//                using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
//                using var ms = new MemoryStream();

//                ms.Write(aes.IV, 0, aes.IV.Length);

//                using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
//                using (var sw = new StreamWriter(cs))
//                {
//                    sw.Write(plainText);
//                }

//                return Convert.ToBase64String(ms.ToArray());
//            }
//        }

//        public string Decrypt(string cipherText)
//        {
//            var fullCipher = Convert.FromBase64String(cipherText);

//            using (Aes aes = Aes.Create())
//            {
//                aes.Key = _keyBytes;

//                byte[] iv = new byte[16];
//                Array.Copy(fullCipher, 0, iv, 0, iv.Length);
//                aes.IV = iv;

//                byte[] cipherBytes = new byte[fullCipher.Length - iv.Length];
//                Array.Copy(fullCipher, iv.Length, cipherBytes, 0, cipherBytes.Length);

//                using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
//                using var ms = new MemoryStream(cipherBytes);
//                using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
//                using var sr = new StreamReader(cs);
//                return sr.ReadToEnd();
//            }
//        }
//    }
//}
