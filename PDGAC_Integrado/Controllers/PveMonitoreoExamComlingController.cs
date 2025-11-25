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
    public class PveMonitoreoExamComlingController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            var l_Genm_Evaluacion_Comling_Pve = new T_GEND_MONITOREO_EXAM_COMLING_LN().prd_Search_Evaluacion_Comling_Pve(new T_GENM_EVALUACION_COMLING_PVE());

            ViewBag.SelUsuarioPve = l_Genm_Evaluacion_Comling_Pve.Select(o => new T_GENM_USUARIO_PVE { XID_USUARIO_PVE = o.XID_USUARIO_PVE, NOMBRE_COMPLETO = o.NOMBRE_COMPLETO });
            ViewBag.SelExamenComlingPve = l_Genm_Evaluacion_Comling_Pve.Select(o => new T_GENM_EXAMEN_COMLING_PVE { XID_EXAMEN_COMLING_PVE = o.XID_EXAMEN_COMLING_PVE, DESCRIPCION = o.DESC_EXAMEN_COMLING_PVE }).DistinctBy(o => o.XID_EXAMEN_COMLING_PVE);

            return View();
        }

        [HttpGet]
        [AjaxOnly(DataType = "html")]
        public ActionResult PartialEvaluacionComlingPve(T_GENM_EVALUACION_COMLING_PVE p_Genm_Evaluacion_Comling_Pve)
        {
            var l_Genm_Evaluacion_Comling_Pve = new T_GEND_MONITOREO_EXAM_COMLING_LN().prd_Search_Evaluacion_Comling_Pve(p_Genm_Evaluacion_Comling_Pve);

            return PartialView("_Index", l_Genm_Evaluacion_Comling_Pve);
        }

        [HttpGet]
        public ActionResult CancelEvaluacionComlingPve(string XID_EVALUACION_COMLING_PVE = "")
        {
            V_CANCEL_EVALUACION_COMLING_PVE v_Cancel_Examen_Teorico_Pve = null;

            if (string.IsNullOrEmpty(XID_EVALUACION_COMLING_PVE))
            {
                return HttpNotFound();
            }

            v_Cancel_Examen_Teorico_Pve = new V_CANCEL_EVALUACION_COMLING_PVE { XID_EVALUACION_COMLING_PVE = XID_EVALUACION_COMLING_PVE };

            ViewBag.ObjGenmEvaluacionComlingPve = new T_GENM_EVALUACION_COMLING_PVE_LN().prd_Get_Evaluacion_Comling_Pve(XID_EVALUACION_COMLING_PVE);

            return PartialView("_CancelEvaluacionComlingPve");
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxCancelEvaluacionComlingPve(V_CANCEL_EVALUACION_COMLING_PVE v_Cancel_Examen_Teorico_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    var o_Gend_Monitoreo_Exam_Comling = new T_GEND_MONITOREO_EXAM_COMLING();

                    o_Gend_Monitoreo_Exam_Comling.XID_EVALUACION_COMLING_PVE = v_Cancel_Examen_Teorico_Pve.XID_EVALUACION_COMLING_PVE;
                    o_Gend_Monitoreo_Exam_Comling.DESCRIPCION = v_Cancel_Examen_Teorico_Pve.MOTIVO;
                    o_Gend_Monitoreo_Exam_Comling.FEC_REG = Variables.FechaHoy;
                    o_Gend_Monitoreo_Exam_Comling.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GEND_MONITOREO_EXAM_COMLING_LN().prd_Cancel_Evaluacion_Comling_Pve(o_Gend_Monitoreo_Exam_Comling);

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
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult EnableEvaluacionComlingPve(string XID_EVALUACION_COMLING_PVE = "")
        {
            T_GENM_EVALUACION_COMLING_PVE o_Genm_Evaluacion_Comling_Pve = null;

            if (string.IsNullOrEmpty(XID_EVALUACION_COMLING_PVE))
            {
                return HttpNotFound();
            }

            o_Genm_Evaluacion_Comling_Pve = new T_GENM_EVALUACION_COMLING_PVE_LN().prd_Get_Evaluacion_Comling_Pve(XID_EVALUACION_COMLING_PVE);

            return PartialView("_EnableEvaluacionComlingPve", o_Genm_Evaluacion_Comling_Pve);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxEnableEvaluacionComlingPve(T_GENM_EVALUACION_COMLING_PVE o_Genm_Evaluacion_Comling_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                var o_Gend_Monitoreo_Exam_Comling = new T_GEND_MONITOREO_EXAM_COMLING();

                o_Gend_Monitoreo_Exam_Comling.XID_EVALUACION_COMLING_PVE = o_Genm_Evaluacion_Comling_Pve.XID_EVALUACION_COMLING_PVE;
                o_Gend_Monitoreo_Exam_Comling.FEC_REG = Variables.FechaHoy;
                o_Gend_Monitoreo_Exam_Comling.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                result = new T_GEND_MONITOREO_EXAM_COMLING_LN().prd_Enable_Evaluacion_Comling_Pve(o_Gend_Monitoreo_Exam_Comling);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());

                    return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = true, Message = result["message"], COD_CONEXION = result["connectionId"] }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult FinishEvaluacionComlingPve(string XID_EVALUACION_COMLING_PVE = "")
        {
            T_GENM_EVALUACION_COMLING_PVE o_Genm_Evaluacion_Comling_Pve = null;

            if (string.IsNullOrEmpty(XID_EVALUACION_COMLING_PVE))
            {
                return HttpNotFound();
            }

            o_Genm_Evaluacion_Comling_Pve = new T_GENM_EVALUACION_COMLING_PVE_LN().prd_Get_Evaluacion_Comling_Pve(XID_EVALUACION_COMLING_PVE);

            return PartialView("_FinishEvaluacionComlingPve", o_Genm_Evaluacion_Comling_Pve);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxFinishEvaluacionComlingPve(T_GENM_EVALUACION_COMLING_PVE o_Genm_Evaluacion_Comling_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                var o_Gend_Monitoreo_Exam_Comling = new T_GEND_MONITOREO_EXAM_COMLING();

                o_Gend_Monitoreo_Exam_Comling.XID_EVALUACION_COMLING_PVE = o_Genm_Evaluacion_Comling_Pve.XID_EVALUACION_COMLING_PVE;
                o_Gend_Monitoreo_Exam_Comling.FEC_REG = Variables.FechaHoy;
                o_Gend_Monitoreo_Exam_Comling.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                result = new T_GEND_MONITOREO_EXAM_COMLING_LN().prd_Finish_Evaluacion_Comling_Pve(o_Gend_Monitoreo_Exam_Comling);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());

                    return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = true, Message = result["message"], COD_CONEXION = result["connectionId"] }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult EvaluacionComlingPve(string XID_EVALUACION_COMLING_PVE = "")
        {
            T_GENM_EVALUACION_COMLING_PVE o_Genm_Evaluacion_Comling_Pve = null;

            if (string.IsNullOrEmpty(XID_EVALUACION_COMLING_PVE))
            {
                return HttpNotFound();
            }

            o_Genm_Evaluacion_Comling_Pve = new T_GENM_EVALUACION_COMLING_PVE_LN().prd_Get_Evaluacion_Comling_Pve(XID_EVALUACION_COMLING_PVE);

            return PartialView("_EvaluacionComlingPve", o_Genm_Evaluacion_Comling_Pve);
        }

        [HttpGet]
        public ActionResult DownloadFotografia(string URL_ARCHIVO)
        {
            if (String.IsNullOrEmpty(URL_ARCHIVO))
            {
                return HttpNotFound();
            }

            var fileContents = Array.Empty<byte>();
            var contentType = "";

            if (!Utiles.ReadFileBase(URL_ARCHIVO, "CarpetaPve", out fileContents, out contentType))
            {
                return HttpNotFound();
            }

            return File(fileContents, contentType, URL_ARCHIVO);
        }
    }
}
