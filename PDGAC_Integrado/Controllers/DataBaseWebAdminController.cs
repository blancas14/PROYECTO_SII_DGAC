using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class DataBaseWebAdminController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

    }
}
