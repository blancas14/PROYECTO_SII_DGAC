using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using UtilFactoria;
using UtilesWeb;
using UtilesMVC;
using Entidades.Helpers;
using Entidades.Base;

namespace PDGAC_Integrado.Controllers
{
    public class HoraController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult ObtenerHora()
        {
            var horaServidor = DateTime.Now;
            return Json(new { hora = horaServidor.ToString("HH:mm:ss") }, JsonRequestBehavior.AllowGet);
        }
    }
}
