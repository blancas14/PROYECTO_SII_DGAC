using Entidades;
using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace UtilFactoria
{
    public class CShrapEncryption
    {
        // This constant string is used as a "salt" value for the PasswordDeriveBytes function calls.
        // This size of the IV (in bytes) must = (keysize / 8).  Default keysize is 256, so the IV must be
        // 32 bytes long.  Using a 16 character string here gives us 32 bytes when converted to a byte array.
        private static readonly byte[] initVectorBytes = Encoding.ASCII.GetBytes("tu89geji340t89u2");

        // This constant is used to determine the keysize of the encryption algorithm.
        private const int keysize = 256;

        public static string EncryptString(string plainText, string passPhrase)
        {
            try
            {
                byte[] plainTextBytes = Encoding.UTF8.GetBytes(plainText);
                using (PasswordDeriveBytes password = new PasswordDeriveBytes(passPhrase, null))
                {
                    byte[] keyBytes = password.GetBytes(keysize / 8);
                    using (RijndaelManaged symmetricKey = new RijndaelManaged())
                    {
                        symmetricKey.Mode = CipherMode.CBC;
                        using (ICryptoTransform encryptor = symmetricKey.CreateEncryptor(keyBytes, initVectorBytes))
                        {
                            using (MemoryStream memoryStream = new MemoryStream())
                            {
                                using (CryptoStream cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write))
                                {
                                    cryptoStream.Write(plainTextBytes, 0, plainTextBytes.Length);
                                    cryptoStream.FlushFinalBlock();
                                    byte[] cipherTextBytes = memoryStream.ToArray();
                                    //+ => -, / => _ and = => .
                                    return Convert.ToBase64String(cipherTextBytes).Replace('+', '-').Replace('/', '_').Replace('=', '.');
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                return e.Message;
            }
        }
        public static string DecryptString(string cipherText, string passPhrase)
        {
            try
            {
                byte[] cipherTextBytes = Convert.FromBase64String(cipherText.Replace('-', '+').Replace('_', '/').Replace('.', '='));
                using (PasswordDeriveBytes password = new PasswordDeriveBytes(passPhrase, null))
                {
                    byte[] keyBytes = password.GetBytes(keysize / 8);
                    using (RijndaelManaged symmetricKey = new RijndaelManaged())
                    {
                        symmetricKey.Mode = CipherMode.CBC;
                        using (ICryptoTransform decryptor = symmetricKey.CreateDecryptor(keyBytes, initVectorBytes))
                        {
                            using (MemoryStream memoryStream = new MemoryStream(cipherTextBytes))
                            {
                                using (CryptoStream cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read))
                                {
                                    byte[] plainTextBytes = new byte[cipherTextBytes.Length];
                                    int decryptedByteCount = cryptoStream.Read(plainTextBytes, 0, plainTextBytes.Length);
                                    string dato = Encoding.UTF8.GetString(plainTextBytes, 0, decryptedByteCount);
                                    return dato;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                return e.Message;
            }
        }
        /*
        public static string EncryptString(string pstrToEncrypt, string pstrEncryptionKey)
        {
         * 
            byte[] key = null;
            byte[] IV = { 10, 20, 30, 40, 50, 60, 70, 80 };
            byte[] inputByteArray = null;
            try
            {
                key = Encoding.UTF8.GetBytes(pstrEncryptionKey.Substring(0, 8));
                DESCryptoServiceProvider des = new DESCryptoServiceProvider();
                inputByteArray = Encoding.UTF8.GetBytes(pstrToEncrypt);
                MemoryStream ms = new MemoryStream();
                CryptoStream cs = new CryptoStream(ms, des.CreateEncryptor(key, IV), CryptoStreamMode.Write);
                cs.Write(inputByteArray, 0, inputByteArray.Length);
                cs.FlushFinalBlock();
                return Convert.ToBase64String(ms.ToArray());
            }
            catch (Exception e)
            {
                return e.Message;
            }
        }

        public static string DecryptString(string pstrToDecrypt, string pstrEncryptionKey)
        {
            string cipherText = pstrToDecrypt.Replace(" ", "+");
            byte[] key = null;
            byte[] IV = { 10, 20, 30, 40, 50, 60, 70, 80 };
            byte[] inputByteArray = new byte[cipherText.Replace(" ", "+").Length];
            try
            {
                key = System.Text.Encoding.UTF8.GetBytes(pstrEncryptionKey.Substring(0, 8));
                DESCryptoServiceProvider des = new DESCryptoServiceProvider();
                inputByteArray = Convert.FromBase64String(cipherText);
                MemoryStream ms = new MemoryStream();
                CryptoStream cs = new CryptoStream(ms, des.CreateDecryptor(key, IV), CryptoStreamMode.Write);
                cs.Write(inputByteArray, 0, inputByteArray.Length);
                cs.FlushFinalBlock();
                Encoding Encoding = Encoding.UTF8;
                return Encoding.GetString(ms.ToArray());
            }
            catch (Exception e)
            {
                return e.Message;
            }
        }
        public string DecryptStringReport(string pstrToDecrypt, string pstrEncryptionKey)
        {
            string cipherText = pstrToDecrypt.Replace(" ", "+");
            byte[] key = null;
            byte[] IV = { 10, 20, 30, 40, 50, 60, 70, 80 };
            byte[] inputByteArray = new byte[cipherText.Replace(" ", "+").Length];
            try
            {
                key = System.Text.Encoding.UTF8.GetBytes(pstrEncryptionKey.Substring(0, 8));
                DESCryptoServiceProvider des = new DESCryptoServiceProvider();
                inputByteArray = Convert.FromBase64String(cipherText);
                MemoryStream ms = new MemoryStream();
                CryptoStream cs = new CryptoStream(ms, des.CreateDecryptor(key, IV), CryptoStreamMode.Write);
                cs.Write(inputByteArray, 0, inputByteArray.Length);
                cs.FlushFinalBlock();
                Encoding Encoding = Encoding.UTF8;
                return Encoding.GetString(ms.ToArray());
            }
            catch
            {
                return pstrToDecrypt;
            }
        }*/

        public static string SplitConcatStrEncrypt(string Str, string Delimit, string pstrEncryptionKey)
        {
            string ReturnStr = "";
            foreach (var objValue in Str.Split(new[] { Delimit }, StringSplitOptions.RemoveEmptyEntries))
            {
                ReturnStr = ReturnStr + EncryptString(objValue, pstrEncryptionKey) + ",";
            }
            return ReturnStr.TrimEnd(',');
        }
        /*
        public string conactTextDescrypt(string strObject, string strSimboloText,string strSimboloSeparador)
        {
            string strCadena = "";
            foreach (var sText in strObject.ToString().Trim().Split(new[] { strSimboloText }, StringSplitOptions.RemoveEmptyEntries))
            {
                strCadena = strCadena + new CShrapEncryption().DecryptString(sText.ToString().Trim()) + strSimboloSeparador;
            }

            return strCadena.Remove(strCadena.Length - 1); 
        }
        public string conactText(string strObject, string strSimboloText, string strSimboloSeparador)
        {
            string strCadena = "";
            foreach (var sText in strObject.ToString().Trim().Split(new[] { strSimboloText }, StringSplitOptions.RemoveEmptyEntries))
            {
                strCadena = strCadena + sText.ToString().Trim() + strSimboloSeparador;
            }

            return strCadena.Remove(strCadena.Length - 1); 
        }*/
        public static string GenerateKey()
        {
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789|$/.*!";
            var random = new Random();
            var result = new string(
                Enumerable.Repeat(chars, 25)
                          .Select(s => s[random.Next(s.Length)])
                          .ToArray());
            return result;
        }

        #region Encriptacion de Cadenas de Conexion
        public static string EncryptStrCnn(string ClearText)
        {
            byte[] clearTextBytes = Encoding.UTF8.GetBytes(ClearText);

            System.Security.Cryptography.SymmetricAlgorithm rijn = SymmetricAlgorithm.Create();

            MemoryStream ms = new MemoryStream();
            byte[] rgbIV = Encoding.ASCII.GetBytes("ryojvlzmdalyglrj");
            byte[] key = Encoding.ASCII.GetBytes("hcxilkqbbhczfeultgbskdmaunivmfuo");
            CryptoStream cs = new CryptoStream(ms, rijn.CreateEncryptor(key, rgbIV), CryptoStreamMode.Write);

            cs.Write(clearTextBytes, 0, clearTextBytes.Length);

            cs.Close();

            return Convert.ToBase64String(ms.ToArray());
        }

        public static string DecryptStrCnn(string EncryptedText)
        {
            byte[] encryptedTextBytes = Convert.FromBase64String(EncryptedText);

            MemoryStream ms = new MemoryStream();

            System.Security.Cryptography.SymmetricAlgorithm rijn = SymmetricAlgorithm.Create();


            byte[] rgbIV = Encoding.ASCII.GetBytes("ryojvlzmdalyglrj");
            byte[] key = Encoding.ASCII.GetBytes("hcxilkqbbhczfeultgbskdmaunivmfuo");

            CryptoStream cs = new CryptoStream(ms, rijn.CreateDecryptor(key, rgbIV), CryptoStreamMode.Write);

            cs.Write(encryptedTextBytes, 0, encryptedTextBytes.Length);

            cs.Close();

            return Encoding.UTF8.GetString(ms.ToArray());
        }
        #endregion


        #region Encriptacion de ID - PERMISO DE VUELO (NACIONAL E INTERNACIONAL)
        /// <summary>
        /// Encripta cualquier texto usando el algoridmo Rijndael.
        /// </summary>
        /// <param name="rawText">texto a encryptar</param>
        /// <returns>Texto encriptado en Base64.</returns>
        /// 
        public static string EncryptText(string rawText)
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
                        return Convert.ToBase64String(memoryStream.ToArray());
                    }
                }
            }
        }

        // <summary>
        /// Desencripta un texto previamente encriptado con el algoritmo Rijndael.
        /// </summary>
        /// <param name="encryptText">Texto encriptado a desencriptar.</param>
        /// <returns>Texto desencriptado.</returns>
        public static string DecryptText(string encryptText)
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

        private static Rfc2898DeriveBytes GetSecretKey()
        {
            const string encryptionKey = "s3ñ0R-d3-10$-@n¡110$";
            byte[] salt = Encoding.UTF8.GetBytes(encryptionKey);

            var secretKey = new Rfc2898DeriveBytes(encryptionKey, salt);
            return secretKey;
        }

        #endregion


        public static string EncryptStringReturnNull(string plainText, string passPhrase)
        {
            if (!string.IsNullOrWhiteSpace(plainText) && plainText != "0")
            {
                return EncryptString(plainText, passPhrase);
            }
            return null;
        }

        public static string DecryptStringReturnNull(string cipherText, string passPhrase)
        {
            if (!string.IsNullOrWhiteSpace(cipherText))
            {
                return DecryptString(cipherText, passPhrase);
            }
            return null;
        }

        public static IEnumerable<Int32> DecryptEnumerable(IEnumerable<String> cipherEnumerable, string passPhrase)
        {
            var plainEnumerable = new List<Int32>();

            foreach (var cipherText in cipherEnumerable)
            {
                plainEnumerable.Add(DataUtil.ObjectToInt32(DecryptString(cipherText, passPhrase)));
            }

            return plainEnumerable;
        }

        public static IEnumerable<T> DecryptEnumerable<T>(IEnumerable<T> cipherEnumerable, string passPhrase)
        {
            var plainEnumerable = new List<T>();

            foreach (var cipherItem in cipherEnumerable)
            {
                var type = typeof(T);
                var properties = type.GetProperties().Where(pi => pi.GetCustomAttributes(typeof(EncryptionAttribute), false).Any()).ToList();
                foreach (var propInfo in properties)
                {
                    var cipherText = DataUtil.ObjectToString(propInfo.GetValue(cipherItem));
                    var attribute = propInfo.GetCustomAttributes(typeof(EncryptionAttribute), false).First() as EncryptionAttribute;
                    if (!string.IsNullOrEmpty(cipherText))
                    {
                        var propTarget = cipherItem.GetType().GetProperties().FirstOrDefault(p => p.Name == attribute.Destination);
                        if (propTarget != null)
                        {
                            propTarget.SetValue(cipherItem, DataUtil.ObjectToInt32(DecryptString(cipherText, passPhrase)));
                        }
                    }
                }
                plainEnumerable.Add(cipherItem);
            }
            return plainEnumerable;
        }
    }
}
