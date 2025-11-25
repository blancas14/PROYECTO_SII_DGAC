using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class ExceptionErrorController : Controller
    {
        //
        // GET: /_Errors/

        [UserSystemAttribute]
        public ActionResult http404()
        {
            return View();
        }

        public ActionResult Unauthorized()
        {
            return PartialView("_Unauthorized");
        }

        public ActionResult UnauthorizedModal()
        {
            return PartialView("_UnauthorizedModal");
        }

        public ViewResult NotFound()
        {
            return View();
        }
    }
}
