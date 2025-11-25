using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UtilFactoria
{
    public class Globales
    {
        public static DateTime FechaAhora { get { return DateTime.Now; } }

        public static string CnnString = ConfigurationManager.ConnectionStrings["connMTC"].ConnectionString;

    }
}
