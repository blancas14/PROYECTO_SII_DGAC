using System;
using System.Web;
using UtilFactoria.Log;

namespace PDGAC_IntegradoWCF
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            LogHelper.Configure();
        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            Response.AddHeader("Access-Control-Allow-Origin", "*");
            if (HttpContext.Current.Request.HttpMethod == "OPTIONS")
            {
                Response.AddHeader("Access-Control-Allow-Methods", "*");
                Response.AddHeader("Access-Control-Allow-Headers", "Content-Type, Accept");
                Response.AddHeader("Access-Control-Max-Age", "1728000");
                Response.End();
            }
        }
    }
}