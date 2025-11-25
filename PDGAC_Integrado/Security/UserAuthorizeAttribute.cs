
using Entidades;
using PDGAC_Integrado.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PDGAC_Integrado.Security
{
    public class UserAuthorizeAttribute : AuthorizeAttribute
    {
        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            var authroized = base.AuthorizeCore(httpContext);
            
            if (!authroized)
            {
                return false;
            }

            var AuthAccount = (T_GENM_USUARIO)httpContext.Session["AuthAccount"];

            if (AuthAccount != null)
            {
                var requestUrl = HttpContext.Current.Request.Url.AbsolutePath;

                if (AuthAccount.l_GEND_PERFIL_URL.Any(o => o.FLG_ESTADO 
                    && AuthorizeHelper.FormatUrl(o.DESCRIPCION).Equals(AuthorizeHelper.FormatUrl(requestUrl), StringComparison.OrdinalIgnoreCase)))
                {
                    return true;
                }

                return false;
            }

            return false;
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            if (!filterContext.HttpContext.Request.IsAjaxRequest())
            {
                base.HandleUnauthorizedRequest(filterContext);
            }
            else
            {
                var attributes = filterContext.ActionDescriptor.GetCustomAttributes(typeof(AjaxOnlyAttribute), true);

                if (!attributes.Any())
                {
                    base.HandleUnauthorizedRequest(filterContext);
                }
                else
                {
                    foreach (var attribute in attributes)
                    {
                        var dataType = (attribute as AjaxOnlyAttribute).DataType;

                        if (String.IsNullOrEmpty(dataType))
                        {
                            base.HandleUnauthorizedRequest(filterContext);
                        }
                        else
                        {
                            Dictionary<string, object> lista = new Dictionary<string, object>();

                            switch (dataType)
                            {
                                case "html":
                                    var viewName = (attribute as AjaxOnlyAttribute).IsModal
                                        ? "UnauthorizedModal" : "Unauthorized";

                                    filterContext.Result = new RedirectResult(String.Format("~/ExceptionError/{0}", viewName));
                                    break;
                                case "json":
                                    lista.Add("*", "No está autorizado a acceder a este recurso. Inicie Sesion Nuevamente");

                                    filterContext.Result = new JsonResult
                                    {
                                        Data = new { Rpta = false, Errors = lista },
                                        JsonRequestBehavior = JsonRequestBehavior.AllowGet
                                    };
                                    break;
                                default:
                                    base.HandleUnauthorizedRequest(filterContext);
                                    break;
                            }
                        }
                    }
                }
            }
        }
    }
}
