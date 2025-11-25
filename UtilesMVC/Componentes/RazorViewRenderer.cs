using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace UtilesMVC.Componentes
{
    public class RazorViewRenderer
    {
        public static string RenderViewToString(ControllerContext controllerContext, string viewName, ViewDataDictionary viewData = null, TempDataDictionary tempData = null)
        {
            viewData = viewData ?? new ViewDataDictionary();
            tempData = tempData ?? new TempDataDictionary();

            var viewResult = ViewEngines.Engines.FindView(controllerContext, viewName, null);

            using (var sw = new StringWriter())
            {
                var viewContext = new ViewContext(controllerContext, viewResult.View, viewData, tempData, sw);

                viewResult.View.Render(viewContext, sw);

                viewResult.ViewEngine.ReleaseView(controllerContext, viewResult.View);

                return sw.ToString();
            }
        }
    }
}
