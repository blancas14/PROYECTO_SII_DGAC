using Entidades;
using LogicaNegocios;
using Microsoft.Ajax.Utilities;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Models;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserAuthorize]
    public class PveMonitoreoExamTeoricoRPASController : Controller
    {
        [HttpGet]
        public ActionResult Index()
        {
            var l_Genm_Examen_Teorico_Rpas_Pve = new T_GEND_MON_EXAM_TEORICO_RPAS_LN().prd_Search_Examen_Teorico_Rpas_Pve(new T_GENM_EXAMEN_TEORICO_RPAS_PVE());

            ViewBag.SelUsuarioPve = l_Genm_Examen_Teorico_Rpas_Pve.Select(o => new T_GENM_USUARIO_PVE { XID_USUARIO_PVE = o.XID_USUARIO_PVE, NOMBRE_COMPLETO = o.NOMBRE_COMPLETO });
            ViewBag.SelCategoriaRpasPve = l_Genm_Examen_Teorico_Rpas_Pve.Select(o => new T_MAE_CATEGORIA_RPAS_PVE { XID_CATEGORIA_RPAS_PVE = o.XID_CATEGORIA_RPAS_PVE, DESCRIPCION = o.DESC_CATEGORIA_RPAS_PVE }).DistinctBy(o => o.XID_CATEGORIA_RPAS_PVE);

            return View();
        }

        [HttpGet]
        public ActionResult PartialExamenTeoricoRpasPve(T_GENM_EXAMEN_TEORICO_RPAS_PVE p_Genm_Examen_Teorico_Rpas_Pve)
        {
            var l_Genm_Examen_Teorico_Rpas_Pve = new T_GEND_MON_EXAM_TEORICO_RPAS_LN().prd_Search_Examen_Teorico_Rpas_Pve(p_Genm_Examen_Teorico_Rpas_Pve);

            return PartialView("_ExamenTeoricoRPASPve", l_Genm_Examen_Teorico_Rpas_Pve);
        }

        [HttpGet]
        public ActionResult CancelExamenTeoricoRpasPve(string XID_EXAMEN_TEORICO_RPAS_PVE = "")
        {
            if (string.IsNullOrEmpty(XID_EXAMEN_TEORICO_RPAS_PVE))
            {
                return HttpNotFound();
            }

            ViewBag.ObjGenmExamenTeoricoRpasPve = new T_GENM_EXAMEN_TEORICO_RPAS_PVE_LN().prd_Get_Examen_Teorico_Rpas_Pve(XID_EXAMEN_TEORICO_RPAS_PVE);

            return PartialView("_CancelExamenTeoricoRPASPve");
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxCancelExamenTeoricoRpasPve(V_CANCEL_EXAMEN_TEORICO_RPAS_PVE v_Cancel_Examen_Teorico_Rpas_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    var o_Gend_Mon_Exam_Teorico_Rpas = new T_GEND_MON_EXAM_TEORICO_RPAS();

                    o_Gend_Mon_Exam_Teorico_Rpas.XID_EXAMEN_TEORICO_RPAS_PVE = v_Cancel_Examen_Teorico_Rpas_Pve.XID_EXAMEN_TEORICO_RPAS_PVE;
                    o_Gend_Mon_Exam_Teorico_Rpas.DESCRIPCION = v_Cancel_Examen_Teorico_Rpas_Pve.MOTIVO;
                    o_Gend_Mon_Exam_Teorico_Rpas.FEC_REG = Variables.FechaHoy;
                    o_Gend_Mon_Exam_Teorico_Rpas.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GEND_MON_EXAM_TEORICO_RPAS_LN().prd_Cancel_Examem_Teorico_Rpas_Pve(o_Gend_Mon_Exam_Teorico_Rpas);

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { Rpta = true, Message = result["message"], COD_CONEXION = result["connectionId"] }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = false, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult UpdateExamenTeoricoRpasPve(string XID_EXAMEN_TEORICO_RPAS_PVE = "", int ID_EVENTO_EXAMEN_PVE = 0)
        {
            if (string.IsNullOrEmpty(XID_EXAMEN_TEORICO_RPAS_PVE) || ID_EVENTO_EXAMEN_PVE == 0)
            {
                return HttpNotFound();
            }

            ViewBag.ObjGenmExamenTeoricoRpasPve = new T_GENM_EXAMEN_TEORICO_RPAS_PVE_LN().prd_Get_Examen_Teorico_Rpas_Pve(XID_EXAMEN_TEORICO_RPAS_PVE);

            return PartialView((ID_EVENTO_EXAMEN_PVE == (int)EnumEventoExamenPve.Terminar)
                ? "_FinishExamenTeoricoRPASPve"
                : "_EnableExamenTeoricoRPASPve");
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxUpdateExamenTeoricoRpasPve(V_UPDATE_EXAMEN_TEORICO_RPAS_PVE v_Update_Examen_Teorico_Rpas_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    var o_Gend_Mon_Exam_Teorico_Rpas = new T_GEND_MON_EXAM_TEORICO_RPAS();

                    o_Gend_Mon_Exam_Teorico_Rpas.XID_EXAMEN_TEORICO_RPAS_PVE = v_Update_Examen_Teorico_Rpas_Pve.XID_EXAMEN_TEORICO_RPAS_PVE;
                    o_Gend_Mon_Exam_Teorico_Rpas.FEC_REG = Variables.FechaHoy;
                    o_Gend_Mon_Exam_Teorico_Rpas.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = (v_Update_Examen_Teorico_Rpas_Pve.ID_EVENTO_EXAMEN_PVE == (int)EnumEventoExamenPve.Terminar)
                        ? new T_GEND_MON_EXAM_TEORICO_RPAS_LN().prd_Finish_Examen_Teorico_Rpas_Pve(o_Gend_Mon_Exam_Teorico_Rpas)
                        : new T_GEND_MON_EXAM_TEORICO_RPAS_LN().prd_Enable_Examen_Teorico_Rpas_Pve(o_Gend_Mon_Exam_Teorico_Rpas);

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { Rpta = true, Message = result["message"], COD_CONEXION = result["connectionId"] }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = false, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult DownloadExamenTeoricoRpasPve(string XID_EXAMEN_TEORICO_RPAS_PVE = "")
        {
            if (string.IsNullOrEmpty(XID_EXAMEN_TEORICO_RPAS_PVE))
            {
                return HttpNotFound();
            }

            var o_Genm_Examen_Teorico_Rpas_Pve = new T_GENM_EXAMEN_TEORICO_RPAS_PVE_LN().prd_Get_Examen_Teorico_Rpas_Pve(XID_EXAMEN_TEORICO_RPAS_PVE);

            if (o_Genm_Examen_Teorico_Rpas_Pve == null)
            {
                return HttpNotFound();
            }

            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "PVE_DGAC/RptEvalTeoricaPostulanteRPAS.rdl";
            beReporte.RUTA_REPORTE = "";

            List<BEParameter> lBeParameter = new List<BEParameter>();
            lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_EXAM_TEORICO_RPAS_PVE", Str_Value = CShrapEncryption.DecryptString(XID_EXAMEN_TEORICO_RPAS_PVE, VariablesWeb.AuthKey) });

            beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lBeParameter, beReporte.NOMBRE_REPORTE);

            var fileDownloadName = string.Format("{0}-{1}.pdf", o_Genm_Examen_Teorico_Rpas_Pve.NOMBRE_COMPLETO.Replace(" ", "_"), o_Genm_Examen_Teorico_Rpas_Pve.DESC_CATEGORIA_RPAS_PVE.Replace(" ", "_"));

            return File(beReporte.REPORTE, "application/pdf", fileDownloadName);
        }


    }
}
