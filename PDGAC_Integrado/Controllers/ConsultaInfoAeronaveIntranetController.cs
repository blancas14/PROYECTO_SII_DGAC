using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PDGAC_Integrado.Controllers
{
    public class ConsultaInfoAeronaveIntranetController : Controller
    {
        //
        // GET: /ConsultaInfoAeronaveIntranet/

        public ActionResult Index()
        {
            T_GENM_AERONAVE_PA o_T_GENM_AERONAVE_PA = new T_GENM_AERONAVE_PA();
            return View();
        }

        //[UserSystemAttribute]
        //public ActionResult ListarInformacion(string MATRICULA = "")
        //{
        //    List<BEConsultaInfoAeronavePA> List_ConsultaInformacion = new List<BEConsultaInfoAeronavePA>();

        //    List_ConsultaInformacion = new T_GENM_AERONAVE_PA_LN().InformacionAeronaveIntranet(MATRICULA);

        //    return PartialView(List_ConsultaInformacion);
        //}

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarReporte(string Str_Matricula)
        {
            string resultado = new T_GENM_AERONAVE_PA_LN().InformacionAeronaveIntranet(Str_Matricula).ToString();
            return Json(new { resultado = resultado });
        }

    }
}
