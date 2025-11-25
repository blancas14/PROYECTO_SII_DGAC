using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class InspectorResolucionController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchInspectorResolucion(T_MAE_INSPECTOR_RESOLUCION p_Mae_Inspector_Resolucion, int NumPag = 0, int CantRegxPag = 10)
        {
            var l_Mae_Inspector_Resolucion = new T_MAE_INSPECTOR_RESOLUCION_LN().prd_Search_Inspector_Resolucion(p_Mae_Inspector_Resolucion, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Mae_Inspector_Resolucion);
        }

        [HttpGet]
        public ActionResult InspectorResolucion(string XID_INSPECTOR_RESOLUCION = "")
        {
            T_MAE_INSPECTOR_RESOLUCION o_Mae_Inspector_Resolucion = null;

            if (String.IsNullOrEmpty(XID_INSPECTOR_RESOLUCION))
            {
                o_Mae_Inspector_Resolucion = new T_MAE_INSPECTOR_RESOLUCION();
            }
            else
            {
                o_Mae_Inspector_Resolucion = new T_MAE_INSPECTOR_RESOLUCION_LN().prd_Get_Inspector_Resolucion(XID_INSPECTOR_RESOLUCION);
            }

            ViewBag.SelAno = new T_MAE_ANO_LN().prd_cb_Ano();

            return PartialView("_InspectorResolucion", o_Mae_Inspector_Resolucion);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveInspectorResolucion(T_MAE_INSPECTOR_RESOLUCION o_Mae_Inspector_Resolucion)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    if (String.IsNullOrEmpty(o_Mae_Inspector_Resolucion.XID_INSPECTOR_RESOLUCION))
                    {
                        o_Mae_Inspector_Resolucion.FEC_REG = Variables.FechaHoy;
                        o_Mae_Inspector_Resolucion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_MAE_INSPECTOR_RESOLUCION_LN().prd_Insert_Inspector_Resolucion(o_Mae_Inspector_Resolucion);
                    }
                    else
                    {
                        o_Mae_Inspector_Resolucion.FEC_ACT = Variables.FechaHoy;
                        o_Mae_Inspector_Resolucion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_MAE_INSPECTOR_RESOLUCION_LN().prd_Update_Inspector_Resolucion(o_Mae_Inspector_Resolucion);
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
