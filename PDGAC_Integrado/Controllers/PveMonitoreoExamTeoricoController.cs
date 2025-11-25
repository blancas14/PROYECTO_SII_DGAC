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
    [UserSystem]
    public class PveMonitoreoExamTeoricoController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            var l_Genm_Examen_Teorico_Pve = new T_GEND_MONITOREO_EXAM_TEORICO_LN().prd_Search_Examen_Teorico_Pve(new T_GENM_EXAMEN_TEORICO_PVE());

            ViewBag.SelUsuarioPve = l_Genm_Examen_Teorico_Pve.Select(o => new T_GENM_USUARIO_PVE { XID_USUARIO_PVE = o.XID_USUARIO_PVE, NOMBRE_COMPLETO = o.APE_NOMBRES });
            ViewBag.SelCategoriaPve = l_Genm_Examen_Teorico_Pve.Select(o => new T_MAE_CATEGORIA_PVE { XID_CATEGORIA_PVE = o.XID_CATEGORIA_PVE, DESCRIPCION = o.DESC_CATEGORIA }).DistinctBy(o => o.XID_CATEGORIA_PVE);

            return View();
        }

        [HttpGet]
        public ActionResult PartialExamenTeoricoPve(T_GENM_EXAMEN_TEORICO_PVE p_Genm_Examen_Teorico_Pve)
        {
            var l_Genm_Examen_Teorico_Pve = new T_GEND_MONITOREO_EXAM_TEORICO_LN().prd_Search_Examen_Teorico_Pve(p_Genm_Examen_Teorico_Pve);

            return PartialView("_ExamenTeoricoPve", l_Genm_Examen_Teorico_Pve);
        }

        [HttpGet]
        public ActionResult CancelExamenTeoricoPve(string XID_EXAMEN_TEORICO_PVE = "")
        {
            if (String.IsNullOrEmpty(XID_EXAMEN_TEORICO_PVE))
            {
                return HttpNotFound();
            }

            ViewBag.ObjGenmExamenTeoricoPve = new T_GENM_EXAMEN_TEORICO_PVE_LN().prd_Get_Examen_Teorico_Pve(XID_EXAMEN_TEORICO_PVE);

            return PartialView("_CancelExamenTeoricoPve");
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxCancelExamemTeoricoPve(V_CANCEL_EXAMEN_TEORICO_PVE v_Cancel_Examen_Teorico_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    var o_Gend_Monitoreo_Exam_Teorico = new T_GEND_MONITOREO_EXAM_TEORICO();

                    o_Gend_Monitoreo_Exam_Teorico.XID_EXAMEN_TEORICO_PVE = v_Cancel_Examen_Teorico_Pve.XID_EXAMEN_TEORICO_PVE;
                    o_Gend_Monitoreo_Exam_Teorico.DESCRIPCION = v_Cancel_Examen_Teorico_Pve.MOTIVO;
                    o_Gend_Monitoreo_Exam_Teorico.FEC_REG = Variables.FechaHoy;
                    o_Gend_Monitoreo_Exam_Teorico.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GEND_MONITOREO_EXAM_TEORICO_LN().prd_Cancel_Examem_Teorico_Pve(o_Gend_Monitoreo_Exam_Teorico);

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
        public ActionResult UpdateExamenTeoricoPve(string XID_EXAMEN_TEORICO_PVE = "", int ID_EVENTO_EXAMEN_PVE = 0)
        {
            if (String.IsNullOrEmpty(XID_EXAMEN_TEORICO_PVE) || ID_EVENTO_EXAMEN_PVE == 0)
            {
                return HttpNotFound();
            }

            ViewBag.ObjGenmExamenTeoricoPve = new T_GENM_EXAMEN_TEORICO_PVE_LN().prd_Get_Examen_Teorico_Pve(XID_EXAMEN_TEORICO_PVE);

            return PartialView((ID_EVENTO_EXAMEN_PVE == (Int32)EnumEventoExamenPve.Terminar) 
                ? "_FinishExamenTeoricoPve"
                : "_EnableExamenTeoricoPve");
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxUpdateExamemTeoricoPve(V_UPDATE_EXAMEN_TEORICO_PVE v_Update_Examen_Teorico_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    var o_Gend_Monitoreo_Exam_Teorico = new T_GEND_MONITOREO_EXAM_TEORICO();

                    o_Gend_Monitoreo_Exam_Teorico.XID_EXAMEN_TEORICO_PVE = v_Update_Examen_Teorico_Pve.XID_EXAMEN_TEORICO_PVE;
                    o_Gend_Monitoreo_Exam_Teorico.FEC_REG = Variables.FechaHoy;
                    o_Gend_Monitoreo_Exam_Teorico.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = (v_Update_Examen_Teorico_Pve.ID_EVENTO_EXAMEN_PVE == (Int32)EnumEventoExamenPve.Terminar)
                        ? new T_GEND_MONITOREO_EXAM_TEORICO_LN().prd_Finish_Examen_Teorico_Pve(o_Gend_Monitoreo_Exam_Teorico)
                        : new T_GEND_MONITOREO_EXAM_TEORICO_LN().prd_Enable_Examen_Teorico_Pve(o_Gend_Monitoreo_Exam_Teorico);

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
        public ActionResult DownloadExamenTeoricoPve(string XID_EXAMEN_TEORICO_PVE = "")
        {
            if (String.IsNullOrEmpty(XID_EXAMEN_TEORICO_PVE))
            {
                return HttpNotFound();
            }

            var o_Genm_Examen_Teorico_Pve = new T_GENM_EXAMEN_TEORICO_PVE_LN().prd_Get_Examen_Teorico_Pve(XID_EXAMEN_TEORICO_PVE);

            if (o_Genm_Examen_Teorico_Pve == null)
            {
                return HttpNotFound();
            }

            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "PVE_DGAC/RptEvalTeoricaPostulante.rdl";
            beReporte.RUTA_REPORTE = "";

            List<BEParameter> lBeParameter = new List<BEParameter>();
            lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_EXAMEN_TEORICO_PVE", Str_Value = CShrapEncryption.DecryptString(XID_EXAMEN_TEORICO_PVE, VariablesWeb.AuthKey) });

            beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lBeParameter, beReporte.NOMBRE_REPORTE);

            var fileDownloadName = String.Format("{0}-{1}.pdf", o_Genm_Examen_Teorico_Pve.APE_NOMBRES.Replace(" ", "_"), o_Genm_Examen_Teorico_Pve.DESC_CATEGORIA.Replace(" ", "_"));

            return File(beReporte.REPORTE, "application/pdf", fileDownloadName);
        }
    }
}
