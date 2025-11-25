using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Content.reporte
{
    public partial class rptInterface : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                try
                {
                   string Paramans = Request.QueryString["PARAM"].ToString();
                    string Report = Request.QueryString["NOMREPORT"].ToString();

                    string [] flg_param = Page.ClientQueryString.Split('&');
                    int count_split=Page.ClientQueryString.Split('&').Count();


                    //string ReportPath = Request.QueryString["RUTA"].ToString();

                    ReportView.ProcessingMode = ProcessingMode.Remote;

                    ServerReport serverReport = ReportView.ServerReport;

                    serverReport.ReportServerUrl = new Uri(System.Configuration.ConfigurationManager.AppSettings["UrlReport"].ToString());
                    //serverReport.ReportPath = System.Configuration.ConfigurationManager.AppSettings["ReportPath"].ToString() + "/" + Report.ToString().Trim() + ".rdl";
                    //serverReport.ReportPath = "/DGAC/" + Report.ToString().Trim();// +".rdl";
                    serverReport.ReportPath = "/DGAC/" + Report.ToString().Trim();// +".rdl";

                    IReportServerCredentials irsc = new CustomReportCredentials(System.Configuration.ConfigurationManager.AppSettings["UserReport"].ToString(), System.Configuration.ConfigurationManager.AppSettings["UserPass"].ToString(), System.Configuration.ConfigurationManager.AppSettings["Domain"].ToString());
                    ReportView.ServerReport.ReportServerCredentials = irsc;

                    List<ReportParameter> lReportParam = new List<ReportParameter>();

                    // Parametros
                    foreach (var sTextParameter in Paramans.ToString().Trim().Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        string[] sText = sTextParameter.ToString().Trim().Split(new[] { "^" }, StringSplitOptions.RemoveEmptyEntries);

                        ReportParameter rParameter = new ReportParameter();
                        rParameter.Name = sText[0].ToString().Trim();
                        //rParameter.Values.Add(UtilFactoria.CShrapEncryption.DecryptString(sText[1].ToString().Trim(), VariablesWeb.AuthKey));
                        //rParameter.Values.Add(sText[1].ToString().Trim());
                        var value = sText.Length > 1
                            ? sText[1].ToString().Trim()
                            : null;
                        rParameter.Values.Add(value);
                        lReportParam.Add(rParameter);
                    }

                    ReportView.ServerReport.SetParameters(lReportParam);
                    ReportView.ServerReport.Refresh();
                    
                    ReportView.ShowPromptAreaButton = false;

                    //PARAMETROS DE EXPORTACION E IMPRESION
                    if (count_split >= 3)
                    {
                        string[] flg_export = flg_param[2].Split('=');
                        ReportView.ShowExportControls = Convert.ToBoolean(Convert.ToInt16(flg_export[1].ToString().Trim()));
                    }
                    if (count_split >= 4)
                    {
                        string[] flg_print = flg_param[3].Split('=');
                        ReportView.ShowPrintButton = Convert.ToBoolean(Convert.ToInt16(flg_print[1].ToString().Trim()));
                    }
                    if (count_split >= 5)
                    {
                        string[] flg_show_promp = flg_param[4].Split('=');
                        ReportView.ShowParameterPrompts = Convert.ToBoolean(Convert.ToInt16(flg_show_promp[1].ToString().Trim()));
                    }
                    else
                    {
                        ReportView.ShowParameterPrompts = false;
                    }

                    
                    
                    ReportView.Visible = true;
                }
                catch (Exception ex)
                {
                    divMensaje.InnerText = ex.Message;
                }
            }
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