using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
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
    public class PveExamenTeoricoController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.SelCategoriaPve = new T_MAE_CATEGORIA_PVE_LN().prd_Select_Categoria_Pve();
            ViewBag.SelEstadoExamenPve = new T_MAE_ESTADO_EXAMEN_PVE_LN().prd_Select_Estado_Examen_Pve();

            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchExamenTeoricoPve(T_GENM_EXAMEN_TEORICO_PVE p_Genm_Examen_Teorico_Pve, int NumPag = 0, int CantRegxPag = 10)
        {
            var l_Genm_Examen_Teorico_Pve = new T_GENM_EXAMEN_TEORICO_PVE_LN().prd_Search_Examen_Teorico_Pve(p_Genm_Examen_Teorico_Pve, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Genm_Examen_Teorico_Pve);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSelectUsuarioPve(string NOMBRE_COMPLETO = "")
        {
            var l_Genm_Usuario_Pve = new List<T_GENM_USUARIO_PVE>();

            if (!string.IsNullOrEmpty(NOMBRE_COMPLETO))
            {
                l_Genm_Usuario_Pve = new T_GENM_USUARIO_PVE_LN().prd_Select_Usuario_Pve(NOMBRE_COMPLETO);
            }

            return JsonData(l_Genm_Usuario_Pve);
        }

        [HttpGet]
        public ActionResult Details(string XID_EXAMEN_TEORICO_PVE = "")
        {
            if (string.IsNullOrEmpty(XID_EXAMEN_TEORICO_PVE))
            {
                return HttpNotFound();
            }

            var o_Genm_Examen_Teorico_Pve = new T_GENM_EXAMEN_TEORICO_PVE_LN().prd_Get_Examen_Teorico_Pve(XID_EXAMEN_TEORICO_PVE);

            ViewBag.SelExamenTeoricoPve = new T_GENM_EXAMEN_TEORICO_PVE_LN().prd_Select_Examen_Teorico_Pve(o_Genm_Examen_Teorico_Pve.XID_USUARIO_PVE, o_Genm_Examen_Teorico_Pve.XID_CATEGORIA_PVE);
            ViewBag.SelMonitoreoExamTeorico = new T_GEND_MONITOREO_EXAM_TEORICO_LN().prd_Select_Monitoreo_Exam_Teorico(XID_EXAMEN_TEORICO_PVE);

            return View(o_Genm_Examen_Teorico_Pve);
        }

        [HttpGet]
        public ActionResult AuthExamenTeoricoPve(string XID_EXAMEN_TEORICO_PVE = "")
        {
            if (string.IsNullOrEmpty(XID_EXAMEN_TEORICO_PVE))
            {
                return HttpNotFound();
            }

            ViewBag.ObjGenmExamenTeoricoPve = new T_GENM_EXAMEN_TEORICO_PVE_LN().prd_Get_Examen_Teorico_Pve(XID_EXAMEN_TEORICO_PVE);

            return PartialView("_AuthExamenTeoricoPve");
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxAuthExamenTeoricoPve(V_AUTH_EXAMEN_TEORICO_PVE v_Auth_Examen_Teorico_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    var o_Gend_Monitoreo_Exam_Teorico = new T_GEND_MONITOREO_EXAM_TEORICO();

                    o_Gend_Monitoreo_Exam_Teorico.XID_EXAMEN_TEORICO_PVE = v_Auth_Examen_Teorico_Pve.XID_EXAMEN_TEORICO_PVE;
                    o_Gend_Monitoreo_Exam_Teorico.NUMERO_DOCUMENTO = v_Auth_Examen_Teorico_Pve.DOCUMENTO_RECLAMO;
                    o_Gend_Monitoreo_Exam_Teorico.DESCRIPCION = v_Auth_Examen_Teorico_Pve.ANOTACIONES;
                    o_Gend_Monitoreo_Exam_Teorico.NOTA_ANTERIOR = v_Auth_Examen_Teorico_Pve.NOTA_ANTERIOR;
                    o_Gend_Monitoreo_Exam_Teorico.NOTA_ACTUAL = v_Auth_Examen_Teorico_Pve.NOTA_ACTUAL;
                    o_Gend_Monitoreo_Exam_Teorico.FEC_REG = Variables.FechaHoy;
                    o_Gend_Monitoreo_Exam_Teorico.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GEND_MONITOREO_EXAM_TEORICO_LN().prd_Auth_Examen_Teorico_Pve(o_Gend_Monitoreo_Exam_Teorico);

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);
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
        public ActionResult SwitchExamenTeoricoPve(string XID_EXAMEN_TEORICO_PVE = "")
        {
            if (string.IsNullOrEmpty(XID_EXAMEN_TEORICO_PVE))
            {
                return HttpNotFound();
            }

            ViewBag.ObjGenmExamenTeoricoPve = new T_GENM_EXAMEN_TEORICO_PVE_LN().prd_Get_Examen_Teorico_Pve(XID_EXAMEN_TEORICO_PVE);

            return PartialView("_SwitchExamenTeoricoPve");
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSwitchExamenTeoricoPve(V_SWITCH_EXAMEN_TEORICO_PVE v_Switch_Examen_Teorico_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    var o_Gend_Monitoreo_Exam_Teorico = new T_GEND_MONITOREO_EXAM_TEORICO();

                    o_Gend_Monitoreo_Exam_Teorico.XID_EXAMEN_TEORICO_PVE = v_Switch_Examen_Teorico_Pve.XID_EXAMEN_TEORICO_PVE;
                    o_Gend_Monitoreo_Exam_Teorico.DESCRIPCION = v_Switch_Examen_Teorico_Pve.MOTIVO;
                    o_Gend_Monitoreo_Exam_Teorico.FLG_ESTADO = v_Switch_Examen_Teorico_Pve.FLG_ESTADO;
                    o_Gend_Monitoreo_Exam_Teorico.FEC_REG = Variables.FechaHoy;
                    o_Gend_Monitoreo_Exam_Teorico.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GEND_MONITOREO_EXAM_TEORICO_LN().prd_Switch_Examen_Teorico_Pve(o_Gend_Monitoreo_Exam_Teorico);

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);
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
            if (string.IsNullOrEmpty(XID_EXAMEN_TEORICO_PVE))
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

            var fileDownloadName = string.Format("{0}-{1}.pdf", o_Genm_Examen_Teorico_Pve.APE_NOMBRES.Replace(" ", "_"), o_Genm_Examen_Teorico_Pve.DESC_CATEGORIA.Replace(" ", "_"));

            return File(beReporte.REPORTE, "application/pdf", fileDownloadName);
        }

        //[HttpPost]
        //public ActionResult RptExamenTeoricoPve(V_RPT_EXAMEN_TEORICO_PVE v_Rpt_Examen_Teorico_Pve)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        BEReporte beReporte = new BEReporte();

        //        beReporte.NOMBRE_REPORTE = "PVE_DGAC/RptExamenTeoricoPve.rdl";
        //        beReporte.RUTA_REPORTE = "";

        //        List<BEParameter> lBeParameter = new List<BEParameter>();
        //        lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_EXAMEN_TEORICO_PVE", Str_Value = CShrapEncryption.DecryptString(v_Rpt_Examen_Teorico_Pve.XID_EXAMEN_TEORICO_PVE, VariablesWeb.AuthKey) });
        //        lBeParameter.Add(new BEParameter() { str_Nombre = "IN_RESPUESTA", Str_Value = Convert.ToString(v_Rpt_Examen_Teorico_Pve.RESPUESTA) });

        //        beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lBeParameter, beReporte.NOMBRE_REPORTE);

        //        return Json(new { Rpta = true, Message = beReporte.REPORT_VIEW }, JsonRequestBehavior.AllowGet);
        //    }

        //    return Json(new { Rpta = false, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
        //}

        private void SendMailMeetExamenTeoricoPve(string XID_EXAMEN_TEORICO_PVE)
        {
            try
            {
                /*
                 * GENERAR EL LINK de Meet
                 */
                var asunto = "Resultado del Examen de conocimientos teóricos de personal aeronáutico.";
                var destinatario = "VariablesWeb.AuthAccount.CORREO";
                var cuerpo = "";

                //MailHelper.EnvioCorreo(asunto, destinatario, cuerpo, beReporte.REPORTE, "application/pdf");
            }
            catch (Exception ex)
            {
                //new T_AUX_LOG_EXAMEN_PVE_LN().prd_Insert_Log_Examen_Pve(EnumTipoLog.Error, EnumTipoExamenPve.ExamenTeorico, "No se pudo enviar el correo.", ex, MethodBase.GetCurrentMethod(), XID_EXAMEN_TEORICO_PVE);
            }
        }
    }
}
