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
    public class PveExamenComlingController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchExamenComlingPve(T_GENM_EXAMEN_COMLING_PVE p_Genm_Examen_Comling_Pve, int NumPag = 0, int CantRegxPag = 10)
        {
            var l_Genm_Examen_Comling_Pve = new T_GENM_EXAMEN_COMLING_PVE_LN().prd_Search_Examen_Comling_Pve(p_Genm_Examen_Comling_Pve, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Genm_Examen_Comling_Pve);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult ExamenComlingPve(string XID_EXAMEN_COMLING_PVE = "")
        {
            T_GENM_EXAMEN_COMLING_PVE o_Genm_Examen_Comling_Pve = null;

            if (string.IsNullOrEmpty(XID_EXAMEN_COMLING_PVE))
            {
                o_Genm_Examen_Comling_Pve = new T_GENM_EXAMEN_COMLING_PVE();
            }
            else
            {
                o_Genm_Examen_Comling_Pve = new T_GENM_EXAMEN_COMLING_PVE_LN().prd_Get_Examen_Comling_Pve(XID_EXAMEN_COMLING_PVE);
            }

            ViewBag.SelEstructuraExamenPve = new T_MAE_ESTRUCTURA_EXAMEN_PVE_LN().prd_Select_Estructura_Examen_Pve();
            ViewBag.SelTipoLicencia = new T_MAE_TIPO_LICENCIA_LN().prd_select_tipo_licencia();

            return PartialView("_ExamenComlingPve", o_Genm_Examen_Comling_Pve);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveExamenComlingPve(T_GENM_EXAMEN_COMLING_PVE o_Genm_Examen_Comling_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    if (string.IsNullOrEmpty(o_Genm_Examen_Comling_Pve.XID_EXAMEN_COMLING_PVE))
                    {
                        o_Genm_Examen_Comling_Pve.FEC_REG = Variables.FechaHoy;
                        o_Genm_Examen_Comling_Pve.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_EXAMEN_COMLING_PVE_LN().prd_Insert_Examen_Comling_Pve(o_Genm_Examen_Comling_Pve);
                    }
                    else
                    {
                        o_Genm_Examen_Comling_Pve.FEC_ACT = Variables.FechaHoy;
                        o_Genm_Examen_Comling_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_EXAMEN_COMLING_PVE_LN().prd_Update_Examen_Comling_Pve(o_Genm_Examen_Comling_Pve);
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
