using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace PDGAC_Integrado.Helper
{
    public static class AuthorizeHelper 
    {
        public static bool HasPermission(string actionName)
        {
            var AuthAccount = (T_GENM_USUARIO)HttpContext.Current.Session["AuthAccount"];

            if (AuthAccount != null)
            {
                var requestUrl = new UrlHelper(HttpContext.Current.Request.RequestContext).Action(actionName);

                if (AuthAccount.l_GEND_PERFIL_URL.Any(o => o.FLG_ESTADO 
                    && FormatUrl(o.DESCRIPCION).Equals(FormatUrl(requestUrl), StringComparison.OrdinalIgnoreCase)))
                {
                    return true;
                }

                return false;
            }

            return false;
        }

        public static bool HasPermission(string actionName, string controllerName)
        {
            var AuthAccount = (T_GENM_USUARIO)HttpContext.Current.Session["AuthAccount"];

            if (AuthAccount != null)
            {
                var requestUrl = new UrlHelper(HttpContext.Current.Request.RequestContext).Action(actionName, controllerName);

                if (AuthAccount.l_GEND_PERFIL_URL.Any(o => o.FLG_ESTADO 
                    && FormatUrl(o.DESCRIPCION).Equals(FormatUrl(requestUrl), StringComparison.OrdinalIgnoreCase)))
                {
                    return true;
                }

                return false;
            }

            return false;
        }

        public static string FormatUrl(string url)
        {
            url = url.Trim('/');

            string[] segments = url.Split(new char[] { '/' }, StringSplitOptions.RemoveEmptyEntries);

            string controllerName = segments.Length > 0 ? segments[0] : "";
            string actionName = segments.Length > 1 ? segments[1] : "Index";

            return "/" + controllerName + "/" + actionName;
        }
    }
}
