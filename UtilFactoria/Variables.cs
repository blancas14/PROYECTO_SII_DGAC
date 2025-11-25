using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace UtilFactoria
{
    public static class Variables
    {
        public const string ValorVerdadero = "1";
        public const string ValorFalso = "0";
        public const string MensajeObligatorio = "Dato obligatorio";
        public static DateTime FechaHoy { get { return DateTime.Now; } }

        public const string LogoMTC = "https://siidgac.mtc.gob.pe/upload/foto_percard?img=logo_MTC.png";
        public static string LogoMTC_xs = "https://siidgac.mtc.gob.pe/upload/foto_percard?img=logo_MTC_xs.png";
        public static string UrlSoft = "https://siidgac.mtc.gob.pe/";

        #region CONSULTA RENIEC
        public const string usuario_RENIEC = "47395359";
        public const string password_RENIEC = "87654321";
        #endregion

        public static string UrlPveDGAC = ConfigHelper.GetSetting("UrlPveDGAC");

        public static string Environment = ConfigHelper.GetSetting("Environment");

        public static bool IsDevMode = (ConfigHelper.GetSetting("Environment") == "dev");
    }
}
