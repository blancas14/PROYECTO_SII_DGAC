using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UtilFactoria.MyExtensions
{
    public static class StringExtensions
    {
        public static bool Contains(this string source, string toCheck, StringComparison comp)
        {
            return source?.IndexOf(toCheck, comp) >= 0;
        }

        [Obsolete("Este método está obsoleto. Usa el método OrDefault en su lugar.")]
        public static string IsNullOrEmpty(this string str, string defaultValue)
        {
            return String.IsNullOrEmpty(str) ? defaultValue : str;
        }

        public static string OrDefault(this string value, string defaultValue)
        {
            return string.IsNullOrEmpty(value) ? defaultValue : value;
        }
    }
}
