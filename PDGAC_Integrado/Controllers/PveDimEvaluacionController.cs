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
    [UserAuthorize]
    public class PveDimEvaluacionController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchDimEvaluacionPve(T_MAE_DIM_EVALUACION_PVE p_Mae_Dim_Evaluacion_Pve, int NumPag = 0, int CantRegxPag = 10)
        {
            var l_Mae_Dim_Evaluacion_Pve = new T_MAE_DIM_EVALUACION_PVE_LN().prd_Search_Dim_Evaluacion_Pve(p_Mae_Dim_Evaluacion_Pve, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Mae_Dim_Evaluacion_Pve);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult DimEvaluacionPve(string XID_DIM_EVALUACION_PVE = "")
        {
            T_MAE_DIM_EVALUACION_PVE o_Mae_Dim_Evaluacion_Pve = null;

            if (string.IsNullOrEmpty(XID_DIM_EVALUACION_PVE))
            {
                o_Mae_Dim_Evaluacion_Pve = new T_MAE_DIM_EVALUACION_PVE();
            }
            else
            {
                o_Mae_Dim_Evaluacion_Pve = new T_MAE_DIM_EVALUACION_PVE_LN().prd_Get_Dim_Evaluacion_Pve(XID_DIM_EVALUACION_PVE);
            }

            return PartialView("_DimEvaluacionPve", o_Mae_Dim_Evaluacion_Pve);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveDimEvaluacionPve(T_MAE_DIM_EVALUACION_PVE o_Mae_Dim_Evaluacion_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                var valido = TryUpdateModel<T_MAE_DIM_EVALUACION_PVE>(o_Mae_Dim_Evaluacion_Pve);

                if (valido)
                {
                    if (string.IsNullOrEmpty(o_Mae_Dim_Evaluacion_Pve.XID_DIM_EVALUACION_PVE))
                    {
                        o_Mae_Dim_Evaluacion_Pve.FEC_REG = Variables.FechaHoy;
                        o_Mae_Dim_Evaluacion_Pve.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_MAE_DIM_EVALUACION_PVE_LN().prd_Insert_Dim_Evaluacion_Pve(o_Mae_Dim_Evaluacion_Pve);
                    }
                    else
                    {
                        o_Mae_Dim_Evaluacion_Pve.FEC_ACT = Variables.FechaHoy;
                        o_Mae_Dim_Evaluacion_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_MAE_DIM_EVALUACION_PVE_LN().prd_Update_Dim_Evaluacion_Pve(o_Mae_Dim_Evaluacion_Pve);
                    }

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = valido, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult OrderDimEvaluacionPve()
        {
            var l_Mae_Dim_Evaluacion_Pve = new T_MAE_DIM_EVALUACION_PVE_LN().prd_Select_Dim_Evaluacion_Pve();

            return PartialView("_OrderDimEvaluacionPve", l_Mae_Dim_Evaluacion_Pve);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxOrderDimEvaluacionPve(List<T_MAE_DIM_EVALUACION_PVE> l_Mae_Dim_Evaluacion_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                l_Mae_Dim_Evaluacion_Pve.ForEach(o_Mae_Dim_Evaluacion_Pve =>
                {
                    o_Mae_Dim_Evaluacion_Pve.FEC_ACT = Variables.FechaHoy;
                    o_Mae_Dim_Evaluacion_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                });

                result = new T_MAE_DIM_EVALUACION_PVE_LN().prd_Order_Dim_Evaluacion_Pve(l_Mae_Dim_Evaluacion_Pve);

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
