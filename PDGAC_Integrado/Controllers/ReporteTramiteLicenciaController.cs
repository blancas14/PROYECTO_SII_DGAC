using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Models;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserAuthorize]
    public class ReporteTramiteLicenciaController : Controller
    {
        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.SelTipoTramiteLicencia = new T_MAE_TIPO_TRAMITE_LICENCIA_LN().prd_Select_Tipo_Tramite_Licencia();

            return View();
        }

        [HttpPost]
        public ActionResult RptTramiteLicencia(V_RPT_TRAMITE_LICENCIA v_Rpt_Tramite_Licencia)
        {
            if (ModelState.IsValid)
            {
                BEReporte beReporte = new BEReporte();

                beReporte.NOMBRE_REPORTE = "Licencias/RptTramiteLicencia.rdl";
                beReporte.RUTA_REPORTE = "";

                List<BEParameter> lBeParameter = new List<BEParameter>();
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_TIPO_TRAMITE_LICENCIA", Str_Value = Convert.ToString(v_Rpt_Tramite_Licencia.ID_TIPO_TRAMITE_LICENCIA) });
                lBeParameter.Add(new BEParameter() { str_Nombre = "FECHA_ENTREGA_DESDE", Str_Value = v_Rpt_Tramite_Licencia.XFECHA_ENTREGA_DESDE });
                lBeParameter.Add(new BEParameter() { str_Nombre = "FECHA_ENTREGA_HASTA", Str_Value = v_Rpt_Tramite_Licencia.XFECHA_ENTREGA_HASTA });

                beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lBeParameter, beReporte.NOMBRE_REPORTE);

                return Json(new { Rpta = true, Message = beReporte.REPORT_VIEW }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { Rpta = false, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult EmisionCard()
        {
            ViewBag.SelTipoLicencia = new T_MAE_TIPO_LICENCIA_LN().prd_select_tipo_licencia();

            return View();
        }

        [HttpPost]
        public ActionResult RptEmisionCard(V_RPT_EMISION_CARD v_Rpt_Emision_Card)
        {
            if (ModelState.IsValid)
            {
                BEReporte beReporte = new BEReporte();

                beReporte.NOMBRE_REPORTE = "Licencias/RptEmisionCard.rdl";
                beReporte.RUTA_REPORTE = "";

                List<BEParameter> lBeParameter = new List<BEParameter>();
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_TIPO_LICENCIA", Str_Value = CShrapEncryption.DecryptStringReturnNull(v_Rpt_Emision_Card.XID_TIPO_LICENCIA, VariablesWeb.AuthKey) });
                lBeParameter.Add(new BEParameter() { str_Nombre = "FECHA_EMISION_DESDE", Str_Value = v_Rpt_Emision_Card.XFECHA_EMISION_DESDE });
                lBeParameter.Add(new BEParameter() { str_Nombre = "FECHA_EMISION_HASTA", Str_Value = v_Rpt_Emision_Card.XFECHA_EMISION_HASTA });

                beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lBeParameter, beReporte.NOMBRE_REPORTE);

                return Json(new { Rpta = true, Message = beReporte.REPORT_VIEW }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { Rpta = false, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
        }
    }
}
