using Entidades;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;

namespace PDGAC_Integrado.Controllers
{
    public class AeronavePolizaController : Controller
    {
        //
        // GET: /AeronavePoliza/
        [UserSystem]
        public ActionResult Index()
        {
            return View();
        }

        [UserSystem]
        public ActionResult GetAeronavePoliza(string ESTADO_SEGURO = "", string NUMERO_MATRICULA = "", string RAZON_SOCIAL = "")
        {
            var Polizas = new List<T_GENM_AERONAVE_POLIZA>();
            T_GENM_AERONAVE_POLIZA c = new T_GENM_AERONAVE_POLIZA();
            c.NUMERO_MATRICULA = "NT95TA";
            c.RAZON_SOCIAL = "OB-1804";
            c.ESTADO_POLIZA = "Vigente";
            c.FEC_VIGENCIA = Convert.ToDateTime("24/02/2015");
            c.FEC_FIN = Convert.ToDateTime("24/09/2015");
            c.ASEGURADORA = "ASEGURADORA RENO PLUS";
            Polizas.Add(c);

            return Json(new { data = Polizas }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult NewAeronavePoliza()
        {
            return PartialView();
        }

        public ActionResult SaveAeronavePoliza(T_GENM_AERONAVE_POLIZA o_Poliza)
        {
            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }
    }
}
