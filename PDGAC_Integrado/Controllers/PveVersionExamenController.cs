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
    public class PveVersionExamenController : baseController
    {
        [HttpGet]
        public ActionResult Index(string XID_EXAMEN_COMLING_PVE = "")
        {
            if (string.IsNullOrEmpty(XID_EXAMEN_COMLING_PVE))
            {
                return RedirectToAction("Index", "PveExamenComling");
            }

            var o_Genm_Examen_Comling_Pve = new T_GENM_EXAMEN_COMLING_PVE_LN().prd_Get_Examen_Comling_Pve(XID_EXAMEN_COMLING_PVE);

            return View(o_Genm_Examen_Comling_Pve);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchVersionExamenPve(T_GENM_VERSION_EXAMEN_PVE p_Gend_Version_Examen_Pve)
        {
            var l_Gem_Version_Examen_Pve = new T_GENM_VERSION_EXAMEN_PVE_LN().prd_Search_Version_Examen_Pve(p_Gend_Version_Examen_Pve);

            return JsonData(l_Gem_Version_Examen_Pve);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html")]
        public ActionResult PartialVersionExamenPve(string XID_VERSION_EXAMEN_PVE = "")
        {
            var o_Genm_Version_Examen_Pve = new T_GENM_VERSION_EXAMEN_PVE_LN().prd_Get_Version_Examen_Pve(XID_VERSION_EXAMEN_PVE);

            ViewBag.SelEstructuraPartePve = new T_MAE_ESTRUCTURA_PARTE_PVE_LN().prd_Select_Estructura_Parte_Pve(o_Genm_Version_Examen_Pve.XID_ESTRUCTURA_EXAMEN_PVE);

            return PartialView("_Index", o_Genm_Version_Examen_Pve);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveVersionExamenPve(T_GENM_VERSION_EXAMEN_PVE o_Genm_Version_Examen_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            
            try
            {
                if (ModelState.IsValid)
                {
                    if (string.IsNullOrEmpty(o_Genm_Version_Examen_Pve.XID_VERSION_EXAMEN_PVE))
                    {
                        o_Genm_Version_Examen_Pve.FEC_REG = Variables.FechaHoy;
                        o_Genm_Version_Examen_Pve.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_VERSION_EXAMEN_PVE_LN().prd_Insert_Version_Examen_Pve(o_Genm_Version_Examen_Pve);
                    }
                    else
                    {
                        o_Genm_Version_Examen_Pve.FEC_ACT = Variables.FechaHoy;
                        o_Genm_Version_Examen_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_VERSION_EXAMEN_PVE_LN().prd_Update_Version_Examen_Pve(o_Genm_Version_Examen_Pve);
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

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxLockVersionExamenPve(T_GENM_VERSION_EXAMEN_PVE o_Genm_Version_Examen_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                o_Genm_Version_Examen_Pve.FEC_ACT = Variables.FechaHoy;
                o_Genm_Version_Examen_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                result = new T_GENM_VERSION_EXAMEN_PVE_LN().prd_Lock_Version_Examen_Pve(o_Genm_Version_Examen_Pve);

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

