using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UtilFactoria
{
    public static class StringHelper
    {
        public static bool IsValidDate(string dateString, string format)
        {
            DateTime parsedDate;
            var provider = CultureInfo.InvariantCulture;
            return DateTime.TryParseExact(dateString, format, provider, DateTimeStyles.None, out parsedDate);
        }

        public static bool IsValidEncryptedString(string encryptedString, string passPhrase)
        {
            try
            {
                return CShrapEncryption.DecryptString(encryptedString, passPhrase).Length > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
