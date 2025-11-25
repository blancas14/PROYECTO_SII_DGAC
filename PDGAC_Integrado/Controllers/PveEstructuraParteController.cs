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
    public class PveEstructuraParteController : baseController
    {
        [HttpGet]
        public ActionResult Index(string XID_ESTRUCTURA_EXAMEN_PVE = "")
        {
            if (string.IsNullOrEmpty(XID_ESTRUCTURA_EXAMEN_PVE))
            {
                return RedirectToAction("Index", "PveEstructuraExamen");
            }

            var o_Mae_Estructura_Examen_Pve = new T_MAE_ESTRUCTURA_EXAMEN_PVE_LN().prd_Get_Estructura_Examen_Pve(XID_ESTRUCTURA_EXAMEN_PVE);

            return View(o_Mae_Estructura_Examen_Pve);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html")]
        public ActionResult PartialEstructuraPartePve(T_MAE_ESTRUCTURA_PARTE_PVE p_Mae_Estructura_Parte_Pve)
        {
            var l_Mae_Estructura_Parte_Pve = new T_MAE_ESTRUCTURA_PARTE_PVE_LN().prd_Search_Estructura_Parte_Pve(p_Mae_Estructura_Parte_Pve);

            return PartialView("_Index", l_Mae_Estructura_Parte_Pve);
        }

        [HttpGet]
        public ActionResult EstructuraPartePve(string XID_ESTRUCTURA_PARTE_PVE = "", string XID_ESTRUCTURA_EXAMEN_PVE = "")
        {
            T_MAE_ESTRUCTURA_PARTE_PVE o_Mae_Estructura_Parte_Pve = null;

            if (string.IsNullOrEmpty(XID_ESTRUCTURA_PARTE_PVE))
            {
                o_Mae_Estructura_Parte_Pve = new T_MAE_ESTRUCTURA_PARTE_PVE() { XID_ESTRUCTURA_EXAMEN_PVE = XID_ESTRUCTURA_EXAMEN_PVE };
            }
            else
            {
                o_Mae_Estructura_Parte_Pve = new T_MAE_ESTRUCTURA_PARTE_PVE_LN().prd_Get_Estructura_Parte_Pve(XID_ESTRUCTURA_PARTE_PVE);
            }

            return PartialView("_EstructuraPartePve", o_Mae_Estructura_Parte_Pve);
        }

        [HttpPost]
        [AjaxOnly]
        [ValidateInput(false)]
        public ActionResult AjaxSaveEstructuraPartePve(T_MAE_ESTRUCTURA_PARTE_PVE o_Mae_Estructura_Parte_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    if (string.IsNullOrEmpty(o_Mae_Estructura_Parte_Pve.XID_ESTRUCTURA_PARTE_PVE))
                    {
                        o_Mae_Estructura_Parte_Pve.FEC_REG = Variables.FechaHoy;
                        o_Mae_Estructura_Parte_Pve.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_MAE_ESTRUCTURA_PARTE_PVE_LN().prd_Insert_Estructura_Parte_Pve(o_Mae_Estructura_Parte_Pve);
                    }
                    else
                    {
                        o_Mae_Estructura_Parte_Pve.FEC_ACT = Variables.FechaHoy;
                        o_Mae_Estructura_Parte_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_MAE_ESTRUCTURA_PARTE_PVE_LN().prd_Update_Estructura_Parte_Pve(o_Mae_Estructura_Parte_Pve);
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
        public ActionResult OrderEstructuraPartePve(string XID_ESTRUCTURA_EXAMEN_PVE = "")
        {
            if (string.IsNullOrEmpty(XID_ESTRUCTURA_EXAMEN_PVE))
            {
                return HttpNotFound();
            }

            var l_Mae_Estructura_Parte_Pve = new T_MAE_ESTRUCTURA_PARTE_PVE_LN().prd_Select_Estructura_Parte_Pve(XID_ESTRUCTURA_EXAMEN_PVE);

            return PartialView("_OrderEstructuraPartePve", l_Mae_Estructura_Parte_Pve);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxOrderEstructuraPartePve(List<T_MAE_ESTRUCTURA_PARTE_PVE> l_Mae_Estructura_Parte_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                l_Mae_Estructura_Parte_Pve.ForEach(o_Mae_Estructura_Parte_Pve =>
                {
                    o_Mae_Estructura_Parte_Pve.FEC_ACT = Variables.FechaHoy;
                    o_Mae_Estructura_Parte_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                });

                result = new T_MAE_ESTRUCTURA_PARTE_PVE_LN().prd_Order_Estructura_Parte_Pve(l_Mae_Estructura_Parte_Pve);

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

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult Details(string XID_ESTRUCTURA_PARTE_PVE = "")
        {
            if (string.IsNullOrEmpty(XID_ESTRUCTURA_PARTE_PVE))
            {
                return HttpNotFound();
            }

            var o_Mae_Estructura_Parte_Pve = new T_MAE_ESTRUCTURA_PARTE_PVE_LN().prd_Get_Estructura_Parte_Pve(XID_ESTRUCTURA_PARTE_PVE);

            return PartialView("_Details", o_Mae_Estructura_Parte_Pve);
        }
    }
}

