using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Componentes
{
    /// <summary>
    /// Clase estatica que trabaja con las encriptaciones con algoritmos simetricos y asimetricos
    /// Asi como con los Hash
    /// </summary>
    public static class EncriptacionHelper
    {
        /// <summary>
        /// Variable privada que almacena un valor aleatorio
        /// </summary>
        private static Random _ramdomObj;

        /// <summary>
        /// Constructor donde generados un valor aleatorios
        /// </summary>
        static EncriptacionHelper()
        {
            _ramdomObj = new Random();
        }

        /// <summary>
        /// Metodo que returna una cadena con una Hash basado en una clave
        /// </summary>
        /// <param name="key">Clave que servira para generar el codigo Hash</param>
        /// <returns>Retorna el codigo hash en cadena</returns>
        public static string GetMd5Hash(string key)
        {
            MD5 md5Hasher = MD5.Create();
            Byte[] data = md5Hasher.ComputeHash(Encoding.Default.GetBytes(key));
            StringBuilder sBuilder = new StringBuilder();
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }
            return sBuilder.ToString();
        }
        /// <summary>
        /// Verifica si lo ingresado versus el codigo hash son congruentes
        /// </summary>
        /// <param name="input"></param>
        /// <param name="hash"></param>
        /// <returns></returns>
        public static bool VerifyMd5Hash(string input, string hash)
        {
            String hashOfInput = GetMd5Hash(input);
            StringComparer comparer = StringComparer.OrdinalIgnoreCase;
            return (0 == comparer.Compare(hashOfInput, hash)) ? true : false;
        }

        private static string GenerateClave()
        {
            string _allowedChars = "abcdefghijkmnpqrstuvwxyzABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            byte[] randomByte = new byte[8];
            char[] chars = new char[8];
            int allowedCharCount = _allowedChars.Length;

            for (int i = 0; i < 8; i++)
            {
                _ramdomObj.NextBytes(randomByte);
                chars[i] = _allowedChars[randomByte[i] % allowedCharCount];
            }

            return new string(chars);
        }

        #region "SHA1"

        /// <summary>
        /// Devuelve un arreglo de bytes en base a una cadena. Previa asignacion de un Hash
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static byte[] GetSHA1Hash(string key)
        {
            return GetSHA1Hash(Encoding.Default.GetBytes(key));
        }
        /// <summary>
        /// Retorna un arreglo de bytes los cuales se han encriptado desde otro arreglo de bytes
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static byte[] GetSHA1Hash(byte[] key)
        {
            var sha1Hasher = SHA1.Create();
            return sha1Hasher.ComputeHash(key);
        }

        /// <summary>
        /// Comprueba que dos hash sean iguales
        /// </summary>
        /// <param name="hashInput"></param>
        /// <param name="hash"></param>
        /// <returns></returns>
        public static bool VerifySHA1Hash(byte[] hashInput, byte[] hash)
        {
            return hash.SequenceEqual(hashInput);
        }

        /// <summary>
        /// Comprueba que el hash de la cadena input sea igual al hash pasado por parámetro
        /// </summary>
        /// <param name="input"></param>
        /// <param name="hash"></param>
        /// <returns></returns>
        public static bool VerifySHA1Hash(string input, byte[] hash)
        {
            var hashInput = GetSHA1Hash(input);
            return hash.SequenceEqual(hashInput);
        }

        #endregion

        /// <summary>
        /// Encripta cualquier texto usando el algoridmo Rijndael.
        /// </summary>
        /// <param name="rawText">texto a encryptar</param>
        /// <returns>Texto encriptado en Base64.</returns>
        public static string Encrypt(string rawText)
        {
            var rijndaelCipher = new RijndaelManaged();
            byte[] rawTextData = Encoding.UTF8.GetBytes(rawText);

            Rfc2898DeriveBytes secretKey = GetSecretKey();


            using (var encryptor = rijndaelCipher.CreateEncryptor(secretKey.GetBytes(32), secretKey.GetBytes(16)))
            {
                using (var memoryStream = new MemoryStream())
                {
                    using (var cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write))
                    {
                        cryptoStream.Write(rawTextData, 0, rawTextData.Length);
                        cryptoStream.FlushFinalBlock();

                        return Convert.ToBase64String(memoryStream.ToArray(), Base64FormattingOptions.None);
                    }
                }
            }
        }

        /// <summary>
        /// Encripta cualquier texto usando el algoridmo Rijndael.
        /// </summary>
        /// <param name="rawText">texto a encryptar</param>
        /// <returns>Array de bytes con el texto encriptado</returns>
        public static byte[] EncryptToByte(string rawText)
        {
            var rijndaelCipher = new RijndaelManaged();
            byte[] rawTextData = Encoding.UTF8.GetBytes(rawText);

            Rfc2898DeriveBytes secretKey = GetSecretKey();


            using (var encryptor = rijndaelCipher.CreateEncryptor(secretKey.GetBytes(32), secretKey.GetBytes(16)))
            {
                using (var memoryStream = new MemoryStream())
                {
                    using (var cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write))
                    {
                        cryptoStream.Write(rawTextData, 0, rawTextData.Length);
                        cryptoStream.FlushFinalBlock();
                        return memoryStream.ToArray();
                    }
                }
            }
        }

        /// <summary>
        /// Encripta cualquier texto usando el algoridmo Rijndael.
        /// </summary>
        /// <param name="rawByte">array de bytes a encryptar</param>
        /// <returns>Array de bytes con el texto encriptado</returns>
        public static byte[] EncryptToByte(byte[] rawByte)
        {
            var rijndaelCipher = new RijndaelManaged();

            Rfc2898DeriveBytes secretKey = GetSecretKey();


            using (var encryptor = rijndaelCipher.CreateEncryptor(secretKey.GetBytes(32), secretKey.GetBytes(16)))
            {
                using (var memoryStream = new MemoryStream())
                {
                    using (var cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write))
                    {
                        cryptoStream.Write(rawByte, 0, rawByte.Length);
                        cryptoStream.FlushFinalBlock();
                        return memoryStream.ToArray();
                    }
                }
            }
        }

        /// <summary>
        /// Desencripta un texto previamente encriptado con el algoritmo Rijndael.
        /// </summary>
        /// <param name="encryptText">Texto encriptado a desencriptar.</param>
        /// <returns>Texto desencriptado.</returns>
        public static string Decrypt(string encryptText)
        {
            try
            {
                var rijndaelCipher = new RijndaelManaged();
                byte[] encryptTextData = Convert.FromBase64String(encryptText);

                Rfc2898DeriveBytes secretKey = GetSecretKey();

                using (ICryptoTransform decryptor = rijndaelCipher.CreateDecryptor(secretKey.GetBytes(32), secretKey.GetBytes(16)))
                {
                    using (var memoryStream = new MemoryStream(encryptTextData))
                    {
                        using (var cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read))
                        {
                            var plainText = new byte[encryptTextData.Length];
                            int decryptedCount = cryptoStream.Read(plainText, 0, plainText.Length);
                            return Encoding.UTF8.GetString(plainText, 0, decryptedCount);
                        }
                    }
                }
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Convierte un arreglo de Bytes en Hexadecimal
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        public static string ToHex(byte[] bytes)
        {
            char[] c = new char[bytes.Length * 2];

            byte b;

            for (int bx = 0, cx = 0; bx < bytes.Length; ++bx, ++cx)
            {
                b = ((byte)(bytes[bx] >> 4));
                c[cx] = (char)(b > 9 ? b + 0x37 + 0x20 : b + 0x30);

                b = ((byte)(bytes[bx] & 0x0F));
                c[++cx] = (char)(b > 9 ? b + 0x37 + 0x20 : b + 0x30);
            }

            return new string(c);
        }

        /// <summary>
        /// Convirte una cadena en hexadecimal
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static byte[] HexToBytes(string str)
        {
            if (str.Length == 0 || str.Length % 2 != 0)
                return new byte[0];

            byte[] buffer = new byte[str.Length / 2];
            char c;
            for (int bx = 0, sx = 0; bx < buffer.Length; ++bx, ++sx)
            {
                // Convert first half of byte
                c = str[sx];
                buffer[bx] = (byte)((c > '9' ? (c > 'Z' ? (c - 'a' + 10) : (c - 'A' + 10)) : (c - '0')) << 4);

                // Convert second half of byte
                c = str[++sx];
                buffer[bx] |= (byte)(c > '9' ? (c > 'Z' ? (c - 'a' + 10) : (c - 'A' + 10)) : (c - '0'));
            }

            return buffer;
        }

        /// <summary>
        /// Desencripta un texto previamente encriptado con el algoritmo Rijndael.
        /// </summary>
        /// <param name="encryptByte">Array de bytes del texto encriptado a desencriptar.</param>
        /// <returns>Texto desencriptado.</returns>
        public static string Decrypt(byte[] encryptByte)
        {
            try
            {
                var rijndaelCipher = new RijndaelManaged();

                Rfc2898DeriveBytes secretKey = GetSecretKey();

                using (ICryptoTransform decryptor = rijndaelCipher.CreateDecryptor(secretKey.GetBytes(32), secretKey.GetBytes(16)))
                {
                    using (var memoryStream = new MemoryStream(encryptByte))
                    {
                        using (var cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read))
                        {
                            var plainText = new byte[encryptByte.Length];
                            int decryptedCount = cryptoStream.Read(plainText, 0, plainText.Length);
                            return Encoding.UTF8.GetString(plainText, 0, decryptedCount);
                        }
                    }
                }
            }
            catch (Exception)
            {
                return null;
            }
        }


        private static Rfc2898DeriveBytes GetSecretKey()
        {
            const string encryptionKey = "s3ñ0R-d3-10$-@n¡110$";
            byte[] salt = Encoding.UTF8.GetBytes(encryptionKey);

            var secretKey = new Rfc2898DeriveBytes(encryptionKey, salt);
            return secretKey;
        }

    }
}
