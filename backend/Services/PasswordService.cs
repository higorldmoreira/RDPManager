using System.Security.Cryptography;
using System.Text;

namespace RdpManagerAPI.Services
{
    public interface IPasswordService
    {
        string EncryptPassword(string password);
        string DecryptPassword(string encryptedPassword);
    }

    public class PasswordService : IPasswordService
    {
        private readonly string _encryptionKey;

        public PasswordService(IConfiguration configuration)
        {
            _encryptionKey = configuration["EncryptionKey"] ?? "RdpManager2024SecretKey!@#$%";
        }

        public string EncryptPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                return string.Empty;

            try
            {
                using (var aes = Aes.Create())
                {
                    aes.Key = GetKey();
                    aes.GenerateIV();

                    using (var encryptor = aes.CreateEncryptor())
                    using (var ms = new MemoryStream())
                    {
                        ms.Write(aes.IV, 0, aes.IV.Length);
                        
                        using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                        using (var sw = new StreamWriter(cs))
                        {
                            sw.Write(password);
                        }
                        
                        return Convert.ToBase64String(ms.ToArray());
                    }
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Erro ao criptografar senha", ex);
            }
        }

        public string DecryptPassword(string encryptedPassword)
        {
            if (string.IsNullOrEmpty(encryptedPassword))
                return string.Empty;

            try
            {
                var fullCipher = Convert.FromBase64String(encryptedPassword);

                using (var aes = Aes.Create())
                {
                    aes.Key = GetKey();
                    
                    var iv = new byte[16];
                    var cipher = new byte[fullCipher.Length - 16];
                    
                    Array.Copy(fullCipher, iv, 16);
                    Array.Copy(fullCipher, 16, cipher, 0, cipher.Length);
                    
                    aes.IV = iv;

                    using (var decryptor = aes.CreateDecryptor())
                    using (var ms = new MemoryStream(cipher))
                    using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                    using (var sr = new StreamReader(cs))
                    {
                        return sr.ReadToEnd();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Erro ao descriptografar senha", ex);
            }
        }

        private byte[] GetKey()
        {
            using (var sha256 = SHA256.Create())
            {
                return sha256.ComputeHash(Encoding.UTF8.GetBytes(_encryptionKey));
            }
        }
    }
}
