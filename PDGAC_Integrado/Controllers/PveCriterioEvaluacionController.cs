using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class PveCriterioEvaluacionController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult PartialCriterioEvaluacionPve(T_MAE_CRITERIO_EVALUACION_PVE p_Mae_Criterio_Evaluacion_Pve)
        {
            var l_Mae_Criterio_Evaluacion_Pve = new T_MAE_CRITERIO_EVALUACION_PVE_LN().prd_Search_Criterio_Evaluacion_Pve(p_Mae_Criterio_Evaluacion_Pve);

            ViewBag.SelDimEvaluacionPve = new T_MAE_DIM_EVALUACION_PVE_LN().prd_Select_Dim_Evaluacion_Pve();

            return PartialView("_Index", l_Mae_Criterio_Evaluacion_Pve);
        }

        [HttpGet]
        public ActionResult CriterioEvaluacionPve(string XID_CRITERIO_EVALUACION_PVE = "", string XID_DIM_EVALUACION_PVE = "")
        {
            T_MAE_CRITERIO_EVALUACION_PVE o_Mae_Criterio_Evaluacion_Pve = null;

            if (string.IsNullOrEmpty(XID_CRITERIO_EVALUACION_PVE))
            {
                o_Mae_Criterio_Evaluacion_Pve = new T_MAE_CRITERIO_EVALUACION_PVE() { XID_DIM_EVALUACION_PVE  = XID_DIM_EVALUACION_PVE };
            }
            else
            {
                o_Mae_Criterio_Evaluacion_Pve = new T_MAE_CRITERIO_EVALUACION_PVE_LN().prd_Get_Criterio_Evaluacion_Pve(XID_CRITERIO_EVALUACION_PVE);
            }

            //ViewBag.SelCriterioEvaluacionPve = new T_MAE_CRITERIO_EVALUACION_PVE_LN().prd_GetAll_Criterio_Evaluacion_Pve(o_Mae_Criterio_Evaluacion_Pve.XID_DIM_EVALUACION_PVE);

            return PartialView("_CriterioEvaluacionPve", o_Mae_Criterio_Evaluacion_Pve);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchOpcionCriterioEval(T_GEND_OPCION_CRITERIO_EVAL p_Gend_Opcion_Criterio_Eval)
        {
            var l_Gend_Parte_Pregunta_Examen = new T_GEND_OPCION_CRITERIO_EVAL_LN().prd_Search_Opcion_Criterio_Eval(p_Gend_Opcion_Criterio_Eval);

            return JsonData(l_Gend_Parte_Pregunta_Examen);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveCriterioEvaluacionPve(T_MAE_CRITERIO_EVALUACION_PVE o_Mae_Criterio_Evaluacion_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    if (string.IsNullOrEmpty(o_Mae_Criterio_Evaluacion_Pve.XID_CRITERIO_EVALUACION_PVE))
                    {
                        o_Mae_Criterio_Evaluacion_Pve.FEC_REG = Variables.FechaHoy;
                        o_Mae_Criterio_Evaluacion_Pve.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_MAE_CRITERIO_EVALUACION_PVE_LN().prd_Insert_Criterio_Evaluacion_Pve(o_Mae_Criterio_Evaluacion_Pve);
                    }
                    else
                    {
                        o_Mae_Criterio_Evaluacion_Pve.FEC_ACT = Variables.FechaHoy;
                        o_Mae_Criterio_Evaluacion_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_MAE_CRITERIO_EVALUACION_PVE_LN().prd_Update_Criterio_Evaluacion_Pve(o_Mae_Criterio_Evaluacion_Pve);
                    }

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
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult OrderCriterioEvaluacionPve(string XID_DIM_EVALUACION_PVE)
        {
            var l_Mae_Criterio_Evaluacion_Pve = new T_MAE_CRITERIO_EVALUACION_PVE_LN().prd_Select_Criterio_Evaluacion_Pve(XID_DIM_EVALUACION_PVE);

            return PartialView("_OrderCriterioEvaluacionPve", l_Mae_Criterio_Evaluacion_Pve);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxOrderCriterioEvaluacionPve(List<T_MAE_CRITERIO_EVALUACION_PVE> l_Mae_Criterio_Evaluacion_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                l_Mae_Criterio_Evaluacion_Pve.ForEach(o_Mae_Criterio_Evaluacion_Pve =>
                {
                    o_Mae_Criterio_Evaluacion_Pve.FEC_ACT = Variables.FechaHoy;
                    o_Mae_Criterio_Evaluacion_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                });

                result = new T_MAE_CRITERIO_EVALUACION_PVE_LN().prd_Order_Criterio_Evaluacion_Pve(l_Mae_Criterio_Evaluacion_Pve);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());

                    return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}
