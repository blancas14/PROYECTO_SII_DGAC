using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UtilFactoria
{
    [Obsolete("Esta clase está obsoleto. Usa la clase ConfigHelper en su lugar.")]
    public sealed class ConfigSettings
    {
        public static string ReadConfigValue(string key, string defaultValue)
        {
            string configValue;

            try
            {
                configValue = ConfigurationManager.AppSettings[key];
                if (configValue == null)
                    configValue = defaultValue;
            }
            catch
            {
                configValue = defaultValue;
            }

            return configValue;
        }

        public static string ReadConfigValue(string key)
        {
            return ReadConfigValue(key, string.Empty);
        }
    }
}
