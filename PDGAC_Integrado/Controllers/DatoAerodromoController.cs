using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PDGAC_Integrado.Controllers
{
    public class DatoAerodromoController : Controller
    {
        //
        // GET: /DatoAerodromo/
        [AllowAnonymous]
        public ActionResult Aerodromo(string XAERODROMO = "")
        {
            T_MAE_AERODROMO obj_Aerodromo = new T_MAE_AERODROMO();

            return View(obj_Aerodromo);
        }

    }
}
