
using Entidades;
using Entidades.Helpers;
using PDGAC_Integrado.Helper;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PDGAC_Integrado.Security
{
    public class UserSystemAttribute : AuthorizeAttribute
    {
        protected bool security = Convert.ToBoolean(Convert.ToInt16(ConfigurationManager.AppSettings["Flg_Security"].ToString()));
        
        public string GetRelativeUrl() 
        {
            var appUrl = VirtualPathUtility.ToAbsolute("~/");

            return HttpContext.Current.Request.Url.AbsolutePath.Remove(0, appUrl.Length - 1);
        }
        /**/


        public bool IsPageIndex(string relativeUrl)
        {
            return ConfigurationManager.AppSettings["PageIndex"].ToString().Equals(relativeUrl);
        }

        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            var authroized = base.AuthorizeCore(httpContext);
            if (!authroized)
            {
                return false;
            }

            var AuthAccount = (T_GENM_USUARIO) httpContext.Session["AuthAccount"];

            if (AuthAccount != null)
            {
                
                if(security){

                    /**/
                    var relativeUrl = GetRelativeUrl().Trim();

                    if (IsPageIndex(relativeUrl) || AjaxRequestExtensions.IsAjaxRequest(httpContext.Request))
                    {
                        // mientras se este actualizando permisos para perfiles se permitira que todo ajax pase
                        return true;
                    }

                    foreach (var Menu in AuthAccount.l_T_GENM_MENU)
                    {
                        if (relativeUrl.Equals(Menu.URL.Trim(), StringComparison.OrdinalIgnoreCase))
                        {
                            return true;
                        }
                    }

                    foreach (var Perfil_Url in AuthAccount.l_GEND_PERFIL_URL)
                    {
                        if (relativeUrl.Equals(Perfil_Url.DESCRIPCION.Trim(), StringComparison.OrdinalIgnoreCase))
                        {
                            return true;
                        }
                    }
                    /**/

                }
                else
                {
                    return true;
                }
                /**/
                //var relativeUrl = GetRelativeUrl().Trim();

                //if (IsPageIndex(relativeUrl) || AjaxRequestExtensions.IsAjaxRequest(httpContext.Request))
                //{
                //    // mientras se este actualizando permisos para perfiles se permitira que todo ajax pase
                //    return true;
                //}

                //foreach (var Menu in AuthAccount.l_T_GENM_MENU)
                //{
                //    if (relativeUrl.Equals(Menu.URL.Trim(), StringComparison.OrdinalIgnoreCase))
                //    {
                //        return true;
                //    }
                //}

                //foreach (var Perfil_Url in AuthAccount.l_GEND_PERFIL_URL)
                //{
                //    if (relativeUrl.Equals(Perfil_Url.DESCRIPCION.Trim(), StringComparison.OrdinalIgnoreCase))
                //    {
                //        return true;
                //    }
                //}
                /**/


                //return true; // esta linea se quitara cuando se aya colocado todas las URL a los perfiles
            }

            return false;
        }

        //protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        //{
        //    if (!filterContext.HttpContext.Request.IsAjaxRequest())
        //    {
        //        base.HandleUnauthorizedRequest(filterContext);
        //    }
        //    else
        //    {
        //        var attributes = filterContext.ActionDescriptor.GetCustomAttributes(typeof(AjaxOnlyAttribute), true);

        //        if (!attributes.Any())
        //        {
        //            base.HandleUnauthorizedRequest(filterContext);
        //        }
        //        else
        //        {
        //            foreach (var attribute in attributes)
        //            {
        //                var dataType = (attribute as AjaxOnlyAttribute).DataType;

        //                if (String.IsNullOrEmpty(dataType))
        //                {
        //                    base.HandleUnauthorizedRequest(filterContext);
        //                }
        //                else
        //                {
        //                    Dictionary<string, object> lista = new Dictionary<string, object>();

        //                    switch (dataType)
        //                    {
        //                        case "html":
        //                            var viewName = (attribute as AjaxOnlyAttribute).IsModal 
        //                                ? "UnauthorizedModal" : "Unauthorized";

        //                            filterContext.Result = new RedirectResult(String.Format("~/ExceptionError/{0}", viewName));
        //                            break;
        //                        case "json":
        //                            lista.Add("*", "No está autorizado a acceder a este recurso. Inicie Sesion Nuevamente");

        //                            filterContext.Result = new JsonResult
        //                            {
        //                                Data = new { Rpta = false, Errors = lista },
        //                                JsonRequestBehavior = JsonRequestBehavior.AllowGet
        //                            };
        //                            break;
        //                        default:
        //                            base.HandleUnauthorizedRequest(filterContext);
        //                            break;
        //                    }
        //                }
        //            }
        //        }
        //    }
        //}
    }
}
