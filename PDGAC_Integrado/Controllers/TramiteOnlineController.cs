using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

using System.Configuration;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class TramiteOnlineController : baseController
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult ListarConceptoPagoOnline(T_GEND_CONCEPTO_PAGO_ONLINE o_GEND_CONCEPTO_PAGO_ONLINE, int page = 0, int pageSize = 10)
        {
            List<T_GEND_CONCEPTO_PAGO_ONLINE> l_GEND_CONCEPTO_PAGO_ONLINE = new T_GEND_CONCEPTO_PAGO_ONLINE_LN().prd_pag_concepto_pago_online(page, pageSize, o_GEND_CONCEPTO_PAGO_ONLINE.NUMERO_DOCUMENTO, o_GEND_CONCEPTO_PAGO_ONLINE.PERSONAL_AERONAUTICO);

            pageSize = l_GEND_CONCEPTO_PAGO_ONLINE.Count == 0 ? 0 : l_GEND_CONCEPTO_PAGO_ONLINE[0].TotalVirtual;

            return Json(new { TOTAL = pageSize, DATA = l_GEND_CONCEPTO_PAGO_ONLINE }, JsonRequestBehavior.AllowGet);
        }
    }
}
