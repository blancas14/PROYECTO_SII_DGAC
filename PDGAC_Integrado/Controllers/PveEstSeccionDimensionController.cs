using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    [Obsolete("Esta clase está obsoleto. Usa la clase PveRatingFormController en su lugar.")]
    public class PveEstSeccionDimensionController : baseController
    {
        [HttpGet]
        public ActionResult Index(string XID_ESTRUCTURA_EXAMEN_PVE = "")
        {
            if (String.IsNullOrEmpty(XID_ESTRUCTURA_EXAMEN_PVE))
            {
                return RedirectToAction("Index", "PveEstructuraExamen");
            }

            var o_Mae_Estructura_Examen_Pve = new T_MAE_ESTRUCTURA_EXAMEN_PVE_LN().prd_Get_Estructura_Examen_Pve(XID_ESTRUCTURA_EXAMEN_PVE);

            return View(o_Mae_Estructura_Examen_Pve);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html")]
        public ActionResult PartialEstSeccionDimension(T_GEND_EST_SECCION_DIMENSION p_Gend_Est_Seccion_Dimension)
        {
            var l_Gend_Seccion_Dimension = new T_GEND_EST_SECCION_DIMENSION_LN().prd_Search_Est_Seccion_Dimension(p_Gend_Est_Seccion_Dimension);

            ViewBag.SelEstructuraPartePve = new T_MAE_ESTRUCTURA_PARTE_PVE_LN().prd_Select_Estructura_Parte_Pve(p_Gend_Est_Seccion_Dimension.XID_ESTRUCTURA_EXAMEN_PVE);
            ViewBag.SelDimEvaluacionPve = new T_MAE_DIM_EVALUACION_PVE_LN().prd_Select_Dim_Evaluacion_Pve();

            return PartialView("_Index", l_Gend_Seccion_Dimension);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult EstSeccionDimension(string XID_EST_SECCION_DIMENSION = "", string XID_ESTRUCTURA_SECCION_PVE = "", string XID_DIM_EVALUACION_PVE = "")
        {
            T_GEND_EST_SECCION_DIMENSION o_Gend_Est_Seccion_Dimension = null;

            if (String.IsNullOrEmpty(XID_EST_SECCION_DIMENSION))
            {
                o_Gend_Est_Seccion_Dimension = new T_GEND_EST_SECCION_DIMENSION()
                {
                    XID_ESTRUCTURA_SECCION_PVE = XID_ESTRUCTURA_SECCION_PVE,
                    XID_DIM_EVALUACION_PVE = XID_DIM_EVALUACION_PVE
                };
            }
            else
            {
                o_Gend_Est_Seccion_Dimension = new T_GEND_EST_SECCION_DIMENSION_LN().prd_Get_Est_Seccion_DimensioN(XID_EST_SECCION_DIMENSION);
            }

            ViewBag.ObjEstructuraSeccionPve = new T_MAE_ESTRUCTURA_SECCION_PVE_LN().prd_Get_Estructura_Seccion_Pve(o_Gend_Est_Seccion_Dimension.XID_ESTRUCTURA_SECCION_PVE);
            ViewBag.ObjDimEvaluacionPve = new T_MAE_DIM_EVALUACION_PVE_LN().prd_Get_Dim_Evaluacion_Pve(o_Gend_Est_Seccion_Dimension.XID_DIM_EVALUACION_PVE);
            ViewBag.SelCriterioEvaluacionPve = new T_MAE_CRITERIO_EVALUACION_PVE_LN().prd_Select_Criterio_Evaluacion_Pve(o_Gend_Est_Seccion_Dimension.XID_DIM_EVALUACION_PVE);

            return PartialView("_EstSeccionDimension", o_Gend_Est_Seccion_Dimension);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveEstSeccionDimension(T_GEND_EST_SECCION_DIMENSION o_Gend_Est_Seccion_Dimension)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    if (String.IsNullOrEmpty(o_Gend_Est_Seccion_Dimension.XID_EST_SECCION_DIMENSION))
                    {
                        o_Gend_Est_Seccion_Dimension.FEC_REG = Variables.FechaHoy;
                        o_Gend_Est_Seccion_Dimension.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GEND_EST_SECCION_DIMENSION_LN().prd_Insert_Est_Seccion_Dimension(o_Gend_Est_Seccion_Dimension);
                    }
                    else
                    {
                        o_Gend_Est_Seccion_Dimension.FEC_ACT = Variables.FechaHoy;
                        o_Gend_Est_Seccion_Dimension.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GEND_EST_SECCION_DIMENSION_LN().prd_Update_Est_Seccion_Dimension(o_Gend_Est_Seccion_Dimension);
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
    }
}

