using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserAuthorize]
    public class PveDimInterRatingController : baseController
    {
        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult DimInterRating(string XID_DIM_INTER_RATING = "")
        {
            T_GEND_DIM_INTER_RATING o_Gend_Dim_Inter_Rating = null;

            if (string.IsNullOrEmpty(XID_DIM_INTER_RATING))
            {
                return HttpNotFound();
            }

            o_Gend_Dim_Inter_Rating = new T_GEND_DIM_INTER_RATING_LN().prd_Get_Dim_Inter_Rating(XID_DIM_INTER_RATING);

            ViewBag.SelCriterioEvaluacionPve = new T_MAE_CRITERIO_EVALUACION_PVE_LN().prd_Select_Criterio_Evaluacion_Pve(o_Gend_Dim_Inter_Rating.XID_DIM_EVALUACION_PVE);

            return PartialView("_DimInterRating", o_Gend_Dim_Inter_Rating);
        }

        [HttpPost]
        [AjaxOnly]
        [ValidateInput(false)]
        public ActionResult AjaxSaveDimInterRating(T_GEND_DIM_INTER_RATING o_Gend_Dim_Inter_Rating)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                o_Gend_Dim_Inter_Rating.FEC_ACT = Variables.FechaHoy;
                o_Gend_Dim_Inter_Rating.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                result = new T_GEND_DIM_INTER_RATING_LN().prd_Update_Dim_Inter_Rating(o_Gend_Dim_Inter_Rating);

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

