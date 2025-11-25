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
    public class PveEvaluadorController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.SelTipoEvaluadorPve = new T_MAE_TIPO_EVALUADOR_PVE_LN().prd_Select_Tipo_Evaluador_Pve();

            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchEvaluadorPve(T_GENM_EVALUADOR_PVE p_Genm_Evaluador_Pve, int NumPag = 0, int CantRegxPag = 10)
        {
            var l_Genm_Evaluador_Pve = new T_GENM_EVALUADOR_PVE_LN().prd_Search_Evaluador_Pve(p_Genm_Evaluador_Pve, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Genm_Evaluador_Pve);
        }

        [HttpGet]
        [AjaxOnly(DataType ="html", IsModal = true)]
        public ActionResult EvaluadorPve(string XID_EVALUADOR_PVE = "")
        {
            T_GENM_EVALUADOR_PVE o_Genm_Evaluador_Pve = null;

            if (string.IsNullOrEmpty(XID_EVALUADOR_PVE))
            {
                o_Genm_Evaluador_Pve = new T_GENM_EVALUADOR_PVE();
            }
            else
            {
                o_Genm_Evaluador_Pve = new T_GENM_EVALUADOR_PVE_LN().prd_Get_Evaluador_Pve(XID_EVALUADOR_PVE);
            }

            ViewBag.SelTipoEvaluadorPve = new T_MAE_TIPO_EVALUADOR_PVE_LN().prd_Select_Tipo_Evaluador_Pve();

            return PartialView("_EvaluadorPve", o_Genm_Evaluador_Pve);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSelectTrabajador(string NOMBRE_COMPLETO = "")
        {
            var l_Genm_Trabajador = new List<T_GENM_TRABAJADOR>();

            if (!string.IsNullOrEmpty(NOMBRE_COMPLETO))
            {
                l_Genm_Trabajador = new T_GENM_EVALUADOR_PVE_LN().prd_Select_Trabajador(NOMBRE_COMPLETO);
            }

            return JsonData(l_Genm_Trabajador);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveEvaluadorPve(T_GENM_EVALUADOR_PVE o_Genm_Evaluador_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    if (string.IsNullOrEmpty(o_Genm_Evaluador_Pve.XID_EVALUADOR_PVE))
                    {
                        o_Genm_Evaluador_Pve.FEC_REG = Variables.FechaHoy;
                        o_Genm_Evaluador_Pve.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_EVALUADOR_PVE_LN().prd_Insert_Evaluador_Pve(o_Genm_Evaluador_Pve);
                    }
                    else
                    {
                        o_Genm_Evaluador_Pve.FEC_ACT = Variables.FechaHoy;
                        o_Genm_Evaluador_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_EVALUADOR_PVE_LN().prd_Update_Evaluador_Pve(o_Genm_Evaluador_Pve);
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
