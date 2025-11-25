using Entidades;
using Microsoft.Reporting.WebForms;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI.WebControls;

namespace PDGAC_IntegradoWCF.Utils
{
    public static class ReportingServiceHelper
    {
        public static byte[] DownloadReport(string NombreReporte, List<BEParameter> parametro, string Formato = "PDF")
        {
            ServerReport rse = new ServerReport();
            rse.ReportServerUrl = new Uri(ConfigurationManager.AppSettings["UrlReport"]);
            rse.ReportPath = "/DGAC/" + NombreReporte.Remove(NombreReporte.Length - 4);

            //credenciales
            IReportServerCredentials irsc = new CustomReportCredentials(ConfigurationManager.AppSettings["UserReport"], ConfigurationManager.AppSettings["UserPass"], ConfigurationManager.AppSettings["Domain"]);
            rse.ReportServerCredentials = irsc;
            List<ReportParameter> lReportParam = new List<ReportParameter>();

            // Parametros
            string sParametroValor = "";
            //formateamos los parametros
            foreach (BEParameter param in parametro)
            {
                sParametroValor += "|" + param.str_Nombre + "^" + param.Str_Value;
            }
            foreach (var sTextParameter in sParametroValor.ToString().Trim().Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries))
            {
                string[] sText = sTextParameter.ToString().Trim().Split(new[] { "^" }, StringSplitOptions.RemoveEmptyEntries);

                ReportParameter rParameter = new ReportParameter();
                rParameter.Name = sText[0].ToString().Trim();
                rParameter.Values.Add(sText[1].ToString().Trim());
                lReportParam.Add(rParameter);
            }
            rse.SetParameters(lReportParam);

            string mime;
            string enconding;
            string FileNameExtension;
            string[] stream;
            Warning[] warnings;
            byte[] resultado = rse.Render(Formato, null, out mime, out enconding, out FileNameExtension, out stream, out warnings);

            return resultado;
        }

        public class CustomReportCredentials : IReportServerCredentials
        {
            private string _UserName;
            private string _PassWord;
            private string _DomainName;

            public CustomReportCredentials(string UserName, string PassWord, string DomainName)
            {
                _UserName = UserName;
                _PassWord = PassWord;
                _DomainName = DomainName;
            }

            public System.Security.Principal.WindowsIdentity ImpersonationUser
            {
                get { return null; }
            }

            public ICredentials NetworkCredentials
            {
                get { return new NetworkCredential(_UserName, _PassWord, _DomainName); }
            }

            public bool GetFormsCredentials(out Cookie authCookie, out string user,
             out string password, out string authority)
            {
                authCookie = null;
                user = password = authority = null;
                return false;
            }
        }
    }
}