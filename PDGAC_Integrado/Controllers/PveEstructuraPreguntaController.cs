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
    public class PveEstructuraPreguntaController : baseController
    {
        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult EstructuraPreguntaPve(string XID_ESTRUCTURA_PREGUNTA_PVE = "", string XID_ESTRUCTURA_SECCION_PVE = "")
        {
            T_MAE_ESTRUCTURA_PREGUNTA_PVE o_Mae_Estructura_Pregunta_Pve = null;

            if (string.IsNullOrEmpty(XID_ESTRUCTURA_PREGUNTA_PVE))
            {
                o_Mae_Estructura_Pregunta_Pve = new T_MAE_ESTRUCTURA_PREGUNTA_PVE() { XID_ESTRUCTURA_SECCION_PVE = XID_ESTRUCTURA_SECCION_PVE };
            }
            else
            {
                o_Mae_Estructura_Pregunta_Pve = new T_MAE_ESTRUCTURA_PREGUNTA_PVE_LN().prd_Get_Estructura_Pregunta_Pve(XID_ESTRUCTURA_PREGUNTA_PVE);
            }

            ViewBag.SelFormatoPreguntaPve = new T_MAE_FORMATO_PREGUNTA_PVE_LN().prd_Select_Formato_Pregunta_Pve();
            ViewBag.SelEstructuraPreguntaPve = new T_MAE_ESTRUCTURA_PREGUNTA_PVE_LN().prd_Search_Estructura_Pregunta_Pve(o_Mae_Estructura_Pregunta_Pve);

            return PartialView("_EstructuraPreguntaPve", o_Mae_Estructura_Pregunta_Pve);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveEstructuraPreguntaPve(T_MAE_ESTRUCTURA_PREGUNTA_PVE o_Mae_Estructura_Pregunta_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    if (string.IsNullOrEmpty(o_Mae_Estructura_Pregunta_Pve.XID_ESTRUCTURA_PREGUNTA_PVE))
                    {
                        o_Mae_Estructura_Pregunta_Pve.FEC_REG = Variables.FechaHoy;
                        o_Mae_Estructura_Pregunta_Pve.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_MAE_ESTRUCTURA_PREGUNTA_PVE_LN().prd_Insert_Estructura_Pregunta_Pve(o_Mae_Estructura_Pregunta_Pve);
                    }
                    else
                    {
                        o_Mae_Estructura_Pregunta_Pve.FEC_ACT = Variables.FechaHoy;
                        o_Mae_Estructura_Pregunta_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_MAE_ESTRUCTURA_PREGUNTA_PVE_LN().prd_Update_Estructura_Pregunta_Pve(o_Mae_Estructura_Pregunta_Pve);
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
        public ActionResult OrderEstructuraPreguntaPve(string XID_ESTRUCTURA_SECCION_PVE = "")
        {
            if (string.IsNullOrEmpty(XID_ESTRUCTURA_SECCION_PVE))
            {
                return HttpNotFound();
            }

            var l_Mae_Estructura_Pregunta_Pve = new T_MAE_ESTRUCTURA_PREGUNTA_PVE_LN().prd_Select_Estructura_Pregunta_Pve(XID_ESTRUCTURA_SECCION_PVE);

            return PartialView("_OrderEstructuraPreguntaPve", l_Mae_Estructura_Pregunta_Pve);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxOrderEstructuraPreguntaPve(List<T_MAE_ESTRUCTURA_PREGUNTA_PVE> l_Mae_Estructura_Pregunta_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                l_Mae_Estructura_Pregunta_Pve.ForEach(o_Mae_Estructura_Pregunta_Pve =>
                {
                    o_Mae_Estructura_Pregunta_Pve.FEC_ACT = Variables.FechaHoy;
                    o_Mae_Estructura_Pregunta_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                });

                result = new T_MAE_ESTRUCTURA_PREGUNTA_PVE_LN().prd_Order_Estructura_Pregunta_Pve(l_Mae_Estructura_Pregunta_Pve);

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

