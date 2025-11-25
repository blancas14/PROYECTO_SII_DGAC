using Entidades;
using Microsoft.Reporting.WebForms;
//using Microsoft.Reporting.WebForms.Internal.Soap.ReportingServices2005.Execution;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace UtilFactoria
{
    public static class ReportLibrary
    {
        /*public static byte[] DescargaArchivos(List<BEParameter> parametro, string NombreReporte, string Formato = "PDF")
        {
            //Crear las credenciales

            ICredentials credentials = new NetworkCredential(
                ConfigurationManager.AppSettings["UserReport"].ToString(),
                ConfigurationManager.AppSettings["UserPass"].ToString(),
                ConfigurationManager.AppSettings["Domain"].ToString()
                );
            //Servicio de Ejecucion
            //PROTEGIENDO
            ReportExecutionService rse = new ReportExecutionService();
            rse.Credentials = credentials;
            rse.Url = ConfigurationManager.AppSettings["UrlReport"].ToString();
            string dato = ConfigurationManager.AppSettings["ReportPath"].ToString() + NombreReporte;
            rse.LoadReport(ConfigurationManager.AppSettings["ReportPath"].ToString() + NombreReporte, null);
            //localhost/reportserver/ReportExecution2005.asmx
            //Crear parametros
            List<ParameterValue> parametros = new List<ParameterValue>();
            foreach (BEParameter param in parametro)
            {
                parametros.Add(new ParameterValue() { Name = param.str_Nombre, Value = param.Str_Value });
            }
            //Pasandole Parametro
            rse.SetExecutionParameters(parametros.ToArray(), "es-PE");

            string extension;
            string mime;
            string enconding;
            string[] stream;
            Warning[] warnings;
            //Ejecutar Parametro
            byte[] resultado = rse.Render(Formato, null, out extension,
                                        out mime, out enconding, out warnings, out stream);

            //Enviarlo para descarga
            //return File(resultado,
            //    System.Net.Mime.MediaTypeNames.Application.Octet,
            //    "VentasPorZona.pdf");
            return resultado;
        }
         */ 

        public static string DescargaArchivosString(List<BEParameter> parametro, string NombreReporte)
        {
            string sServidor = ConfigurationManager.AppSettings["ReportPath"];

            string sCarpeta = "/Pages/ReportViewer.aspx?%2fDGAC%2f";

            string sReporte = NombreReporte.Remove(NombreReporte.Length - 4); // remover la extension .rdl

            string comandos = "&rs:Command=Render&rc:Parameters=false";

            string sParametroValor = "";

            foreach (BEParameter param in parametro)
            {
                sParametroValor += "|" + param.str_Nombre + "^" + (string.IsNullOrEmpty(param.Str_Value) ? "" : param.Str_Value);
            }

            StringBuilder sb = new StringBuilder();
            //sb.Append("<iframe id='ifReporte' width='100%' style='height: 100%' frameborder='0'");
            //sb.AppendFormat("src='{0}{1}{2}{3}{4}'", sServidor, sCarpeta, sReporte, sParametroValor, comandos);
            //sb.AppendFormat(" src='/Content/Reporte/rptInterface.aspx?NOMREPORT=" + sReporte + "&PARAM=" + sParametroValor + "'");
            sb.AppendFormat(sReporte + "&PARAM=" + sParametroValor);
            //sb.Append("></iframe>");

            return sb.ToString();
        }


        public static string DescargaArchivosStringCliente(List<BEParameter> parametro, string NombreReporte, int FLG_EXPORT, int FLG_PRINT, int FLG_SHOW_PROMP)
        {
            string sServidor = ConfigurationManager.AppSettings["ReportPath"];

            string sCarpeta = "/Pages/ReportViewer.aspx?%2fDGAC%2f";

            string sReporte = NombreReporte.Remove(NombreReporte.Length - 4); // remover la extension .rdl

            string comandos = "&rs:Command=Render&rc:Parameters=false";

            string sParametroValor = "";

            foreach (BEParameter param in parametro)
            {
                sParametroValor += "|" + param.str_Nombre + "^" + param.Str_Value;
            }

            StringBuilder sb = new StringBuilder();
            //sb.Append("<iframe id='ifReporte' width='100%' style='height: 100%' frameborder='0'");
            //sb.AppendFormat("src='{0}{1}{2}{3}{4}'", sServidor, sCarpeta, sReporte, sParametroValor, comandos);
            //sb.AppendFormat(" src='/Content/Reporte/rptInterface.aspx?NOMREPORT=" + sReporte + "&PARAM=" + sParametroValor + "'");
            sb.AppendFormat(sReporte + "&PARAM=" + sParametroValor + "&FLG_EXPORT=" + FLG_EXPORT + "&FLG_PRINT=" + FLG_PRINT + "&FLG_SHOW_PROMP=" + FLG_SHOW_PROMP);
            //sb.Append("></iframe>");

            return sb.ToString();
        }


        public static byte[] DescargaArchivosReporting(List<BEParameter> parametro, string NombreReporte, string Formato = "PDF")
        {
            ServerReport rse = new ServerReport();
            rse.ReportServerUrl = new Uri(System.Configuration.ConfigurationManager.AppSettings["UrlReport"].ToString());
            rse.ReportPath = "/DGAC/" + NombreReporte.Remove(NombreReporte.Length - 4);

            //credenciales
            IReportServerCredentials irsc = new CustomReportCredentials(System.Configuration.ConfigurationManager.AppSettings["UserReport"].ToString(), System.Configuration.ConfigurationManager.AppSettings["UserPass"].ToString(), System.Configuration.ConfigurationManager.AppSettings["Domain"].ToString());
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
