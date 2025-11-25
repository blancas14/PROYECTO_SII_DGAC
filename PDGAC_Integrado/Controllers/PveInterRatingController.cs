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
    public class PveInterRatingController : baseController
    {
        [HttpGet]
        public ActionResult Index(string XID_ESTRUCTURA_EXAMEN_PVE = "")
        {
            T_GENM_INTER_RATING_PVE o_Genm_Inter_Rating_Pve = null;

            if (string.IsNullOrEmpty(XID_ESTRUCTURA_EXAMEN_PVE))
            {
                return HttpNotFound();
            }

            var o_Mae_Estructura_Examen_Pve = new T_MAE_ESTRUCTURA_EXAMEN_PVE_LN().prd_Get_Estructura_Examen_Pve(XID_ESTRUCTURA_EXAMEN_PVE);

            if (string.IsNullOrEmpty(o_Mae_Estructura_Examen_Pve.XID_INTER_RATING_PVE))
            {
                o_Genm_Inter_Rating_Pve = new T_GENM_INTER_RATING_PVE();
                o_Genm_Inter_Rating_Pve.XID_ESTRUCTURA_EXAMEN_PVE = o_Mae_Estructura_Examen_Pve.XID_ESTRUCTURA_EXAMEN_PVE;
                o_Genm_Inter_Rating_Pve.DESCRIPCION = o_Mae_Estructura_Examen_Pve.DESCRIPCION;
                o_Genm_Inter_Rating_Pve.FLG_ESTADO = true;
                o_Genm_Inter_Rating_Pve.FEC_REG = Variables.FechaHoy;
                o_Genm_Inter_Rating_Pve.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                var result = new T_GENM_INTER_RATING_PVE_LN().prd_Insert_Inter_Rating_Pve(o_Genm_Inter_Rating_Pve);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    return HttpNotFound();
                }

                o_Genm_Inter_Rating_Pve.XID_INTER_RATING_PVE = Convert.ToString(result["XID_INTER_RATING_PVE"]);
            }
            else
            {
                o_Genm_Inter_Rating_Pve = new T_GENM_INTER_RATING_PVE_LN().prd_Get_Inter_Rating_Pve(o_Mae_Estructura_Examen_Pve.XID_INTER_RATING_PVE);

                if (o_Genm_Inter_Rating_Pve == null)
                {
                    return HttpNotFound();
                }
            }

            return View(o_Genm_Inter_Rating_Pve);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html")]
        public ActionResult PartialInterRatingPve(T_GEND_DIM_INTER_RATING p_Gend_Dim_Inter_Rating)
        {
            var l_Gend_Dim_Inter_Rating = new T_GEND_DIM_INTER_RATING_LN().prd_Search_Dim_Inter_Rating(p_Gend_Dim_Inter_Rating);

            ViewBag.SelScoreComlingPve = new T_MAE_SCORE_COMLING_PVE_LN().prd_Select_Score_Comling_Pve();

            return PartialView("_Index", l_Gend_Dim_Inter_Rating);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult InterRatingPve(string XID_INTER_RATING_PVE = "")
        {
            T_GENM_INTER_RATING_PVE o_Genm_Inter_Rating_Pve = null;

            if (string.IsNullOrEmpty(XID_INTER_RATING_PVE))
            {
                return HttpNotFound();
            }

            o_Genm_Inter_Rating_Pve = new T_GENM_INTER_RATING_PVE_LN().prd_Get_Inter_Rating_Pve(XID_INTER_RATING_PVE);

            ViewBag.SelDimEvaluacionPve = new T_MAE_DIM_EVALUACION_PVE_LN().prd_Select_Dim_Evaluacion_Pve();

            return PartialView("_InterRatingPve", o_Genm_Inter_Rating_Pve);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveInterRatingPve(T_GENM_INTER_RATING_PVE o_Genm_Inter_Rating_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    o_Genm_Inter_Rating_Pve.FEC_ACT = Variables.FechaHoy;
                    o_Genm_Inter_Rating_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GENM_INTER_RATING_PVE_LN().prd_Update_Inter_Rating_Pve(o_Genm_Inter_Rating_Pve);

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

