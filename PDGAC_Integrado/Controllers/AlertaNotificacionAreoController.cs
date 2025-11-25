using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PDGAC_Integrado.Controllers
{
    public class AlertaNotificacionAreoController : Controller
    {
        //
        // GET: /AlertaNotificacionAreo/

        public ActionResult Index()
        {
            T_GENM_VENCERT_AERONAVE_PA o_T_GENM_VENCERT_AERONAVE_PA = new T_GENM_VENCERT_AERONAVE_PA();

            return View(o_T_GENM_VENCERT_AERONAVE_PA);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarNotificaciones(string objNotificvacion, int page = 0, int pageSize = 10)
        {
            List<T_GENM_VENCERT_AERONAVE_PA> l_GENM_VENCERT_AERONAVE_PA = new T_GENM_VENCERT_AERONAVE_PA_LN().prd_sel_pag_Notificacion(objNotificvacion, page, pageSize);

            pageSize = l_GENM_VENCERT_AERONAVE_PA.Count == 0 ? 0 : l_GENM_VENCERT_AERONAVE_PA[0].TotalVirtual;

            return Json(new { l_GENM_VENCERT_AERONAVE_PA = l_GENM_VENCERT_AERONAVE_PA, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult RptNotificacion(string id_Notificacion = "")
        {
            T_GENM_VENCERT_AERONAVE_PA o_GENM_VENCERT_AERONAVE_PA = null;

            o_GENM_VENCERT_AERONAVE_PA = new T_GENM_VENCERT_AERONAVE_PA();
            o_GENM_VENCERT_AERONAVE_PA.XID_VENCERT_AERONAVE_PA = id_Notificacion;
            o_GENM_VENCERT_AERONAVE_PA = new T_GENM_VENCERT_AERONAVE_PA_LN().prd_det_Notificacion(o_GENM_VENCERT_AERONAVE_PA);

            return PartialView("_NotificacionAereo", o_GENM_VENCERT_AERONAVE_PA);
        }

    }
}
