using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PDGAC_Integrado.Controllers
{
    public class AsistenciaDemoController : Controller
    {
        //
        // GET: /AsistenciaDemo/

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult TarjetaTurno()
        {
            return PartialView();
        }

        public ActionResult AsignacionVacaciones()
        {
            return PartialView();
        }

        public ActionResult Conceptos()
        {
            return PartialView();
        }
    }
}
