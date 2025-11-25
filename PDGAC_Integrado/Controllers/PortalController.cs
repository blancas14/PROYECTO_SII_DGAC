using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace PDGAC_Integrado.Controllers
{
    public class PortalController : Controller
    {
        //
        // GET: /Portal/

        [AllowAnonymous]
        public ActionResult Index()
        {
            return View();
        }

    }
}
