using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PDGAC_Integrado.Helper
{
    public class AjaxOnlyAttribute : ActionMethodSelectorAttribute
    {
        public string DataType { get; set; }
        public bool IsModal { get; set; }

        public AjaxOnlyAttribute(string dataType = "json", bool isModal = false)
        {
            DataType = dataType;
            IsModal = isModal;
        }

        public override bool IsValidForRequest(ControllerContext controllerContext, System.Reflection.MethodInfo methodInfo)
        {
            return controllerContext.RequestContext.HttpContext.Request.IsAjaxRequest();
        }
    }
}