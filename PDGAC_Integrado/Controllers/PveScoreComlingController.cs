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
    public class PveScoreComlingController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchScoreComlingPve(T_MAE_SCORE_COMLING_PVE p_Mae_Score_Comling_Pve, int NumPag = 0, int CantRegxPag = 10)
        {
            var l_Mae_Score_Comling_Pve = new T_MAE_SCORE_COMLING_PVE_LN().prd_Search_Score_Comling_Pve(p_Mae_Score_Comling_Pve, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Mae_Score_Comling_Pve);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult ScoreComlingPve(string XID_SCORE_COMLING_PVE = "")
        {
            T_MAE_SCORE_COMLING_PVE o_Mae_Score_Comling_Pve = null;

            if (string.IsNullOrEmpty(XID_SCORE_COMLING_PVE))
            {
                o_Mae_Score_Comling_Pve = new T_MAE_SCORE_COMLING_PVE();
            }
            else
            {
                o_Mae_Score_Comling_Pve = new T_MAE_SCORE_COMLING_PVE_LN().prd_Get_Score_Comling_Pve(XID_SCORE_COMLING_PVE);
            }

            return PartialView("_ScoreComlingPve", o_Mae_Score_Comling_Pve);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveScoreComlingPve(T_MAE_SCORE_COMLING_PVE o_Mae_Score_Comling_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                var valido = TryUpdateModel<T_MAE_SCORE_COMLING_PVE>(o_Mae_Score_Comling_Pve);

                if (valido)
                {
                    if (string.IsNullOrEmpty(o_Mae_Score_Comling_Pve.XID_SCORE_COMLING_PVE))
                    {
                        o_Mae_Score_Comling_Pve.FEC_REG = Variables.FechaHoy;
                        o_Mae_Score_Comling_Pve.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_MAE_SCORE_COMLING_PVE_LN().prd_Insert_Score_Comling_Pve(o_Mae_Score_Comling_Pve);
                    }
                    else
                    {
                        o_Mae_Score_Comling_Pve.FEC_ACT = Variables.FechaHoy;
                        o_Mae_Score_Comling_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_MAE_SCORE_COMLING_PVE_LN().prd_Update_Score_Comling_Pve(o_Mae_Score_Comling_Pve);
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
    }
}
