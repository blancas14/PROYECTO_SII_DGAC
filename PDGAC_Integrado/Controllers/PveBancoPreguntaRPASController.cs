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
    public class PveBancoPreguntaRPASController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.SelTemaRPASPve = new T_MAE_TEMA_RPAS_PVE_LN().prd_Select_Tema_RPAS_Pve();

            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchPreguntaRPASPve(T_MAE_PREGUNTA_RPAS_PVE p_Mae_Pregunta_RPAS_Pve, int NumPag = 0, int CantRegxPag = 10)
        {
            var l_Mae_Pregunta_RPAS_Pve = new T_MAE_PREGUNTA_RPAS_PVE_LN().prd_Search_Pregunta_RPAS_Pve(p_Mae_Pregunta_RPAS_Pve, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Mae_Pregunta_RPAS_Pve);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult PreguntaRPASPve(string XID_PREGUNTA_RPAS_PVE = "")
        {
            T_MAE_PREGUNTA_RPAS_PVE o_Mae_Pregunta_RPAS_Pve = null;

            if (string.IsNullOrEmpty(XID_PREGUNTA_RPAS_PVE))
            {
                o_Mae_Pregunta_RPAS_Pve = new T_MAE_PREGUNTA_RPAS_PVE();
            }
            else
            {
                o_Mae_Pregunta_RPAS_Pve = new T_MAE_PREGUNTA_RPAS_PVE_LN().prd_Get_Pregunta_RPAS_Pve(XID_PREGUNTA_RPAS_PVE);
            }

            ViewBag.SelTemaRPASPve = new T_MAE_TEMA_RPAS_PVE_LN().prd_Select_Tema_RPAS_Pve();

            return PartialView("_PreguntaRPASPve", o_Mae_Pregunta_RPAS_Pve);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSavePreguntaRPASPve(T_MAE_PREGUNTA_RPAS_PVE o_Mae_Pregunta_RPAS_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    if (string.IsNullOrEmpty(o_Mae_Pregunta_RPAS_Pve.XID_PREGUNTA_RPAS_PVE))
                    {
                        o_Mae_Pregunta_RPAS_Pve.FEC_REG = Variables.FechaHoy;
                        o_Mae_Pregunta_RPAS_Pve.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_MAE_PREGUNTA_RPAS_PVE_LN().prd_Insert_Pregunta_RPAS_Pve(o_Mae_Pregunta_RPAS_Pve);
                    }
                    else
                    {
                        o_Mae_Pregunta_RPAS_Pve.FEC_ACT = Variables.FechaHoy;
                        o_Mae_Pregunta_RPAS_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_MAE_PREGUNTA_RPAS_PVE_LN().prd_Update_Pregunta_RPAS_Pve(o_Mae_Pregunta_RPAS_Pve);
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
