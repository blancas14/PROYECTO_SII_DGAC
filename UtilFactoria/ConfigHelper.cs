using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UtilFactoria
{
    public static class ConfigHelper
    {
        public static string GetSetting(string key)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentNullException(nameof(key), "La clave no puede ser nula o vacía.");

            return ConfigurationManager.AppSettings[key];
        }

        public static T GetSetting<T>(string key, T defaultValue = default(T))
        {
            string value = GetSetting(key);

            if (string.IsNullOrEmpty(value))
                return defaultValue;

            try
            {
                return (T)Convert.ChangeType(value, typeof(T));
            }
            catch
            {
                return defaultValue;
            }
        }
    }
}
