using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UtilFactoria
{
    public static class ErrorHelper
    {
        public static string GetErrorMessage(Exception exception = null)
        {
            string environment = ConfigurationManager.AppSettings["env"];

            if (!string.IsNullOrEmpty(environment) && environment.Equals("dev", StringComparison.OrdinalIgnoreCase))
            {
                return exception != null ? exception.Message : "Ocurrió un error.";
            }

            return "¡Lo sentimos! Hubo un problema";
        }
    }
}
