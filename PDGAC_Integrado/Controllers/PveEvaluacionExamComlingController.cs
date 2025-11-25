using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Models;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class PveEvaluacionExamComlingController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchBancoEvaluacionPve(T_GEND_EVALUACION_PVE p_Gend_Evaluacion_Pve)
        {
            p_Gend_Evaluacion_Pve.ID_TIPO_EXAMEN_PVE = (Int32)EnumTipoExamenPve.ExamenCompetenciaLinguistica;

            var l_Gend_Evaluacion_Pve = new T_GEND_EVALUACION_PVE_LN().prd_Search_Banco_Evaluacion_Pve(p_Gend_Evaluacion_Pve);

            return JsonData(l_Gend_Evaluacion_Pve);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchEvaluacionExamComlingPve(T_GEND_EVALUACION_PVE p_Gend_Evaluacion_Pve)
        {
            p_Gend_Evaluacion_Pve.ID_TIPO_EXAMEN_PVE = (Int32)EnumTipoExamenPve.ExamenCompetenciaLinguistica;

            var l_Gend_Evaluacion_Pve = new T_GEND_EVALUACION_PVE_LN().prd_Search_Evaluacion_Pve(p_Gend_Evaluacion_Pve);

            return JsonData(l_Gend_Evaluacion_Pve);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveEvaluacionExamComlingPve(T_GEND_EVALUACION_PVE o_Gend_Evaluacion_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    o_Gend_Evaluacion_Pve.ID_TIPO_EXAMEN_PVE = (Int32)EnumTipoExamenPve.ExamenCompetenciaLinguistica;
                    
                    if (String.IsNullOrEmpty(o_Gend_Evaluacion_Pve.XID_EVALUACION_PVE))
                    {
                        o_Gend_Evaluacion_Pve.FEC_REG = Variables.FechaHoy;
                        o_Gend_Evaluacion_Pve.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GEND_EVALUACION_PVE_LN().prd_Insert_Evaluacion_Pve(o_Gend_Evaluacion_Pve);
                    }
                    else
                    {
                        o_Gend_Evaluacion_Pve.FEC_ACT = Variables.FechaHoy;
                        o_Gend_Evaluacion_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GEND_EVALUACION_PVE_LN().prd_Update_Evaluacion_Pve(o_Gend_Evaluacion_Pve);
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
        public ActionResult AjaxMoveAllEvaluacionExamComlingPve()
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                var o_Gend_Evaluacion_Pve = new T_GEND_EVALUACION_PVE();

                o_Gend_Evaluacion_Pve.ID_TIPO_EXAMEN_PVE = (Int32)EnumTipoExamenPve.ExamenCompetenciaLinguistica;
                o_Gend_Evaluacion_Pve.FEC_REG = Variables.FechaHoy;
                o_Gend_Evaluacion_Pve.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                result = new T_GEND_EVALUACION_PVE_LN().prd_MoveAll_Evaluacion_Pve(o_Gend_Evaluacion_Pve);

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

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxRemoveAllEvaluacionExamComlingPve()
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                var o_Gend_Evaluacion_Pve = new T_GEND_EVALUACION_PVE();

                o_Gend_Evaluacion_Pve.ID_TIPO_EXAMEN_PVE = (Int32)EnumTipoExamenPve.ExamenCompetenciaLinguistica;
                o_Gend_Evaluacion_Pve.FEC_ACT = Variables.FechaHoy;
                o_Gend_Evaluacion_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                result = new T_GEND_EVALUACION_PVE_LN().prd_RemoveAll_Evaluacion_Pve(o_Gend_Evaluacion_Pve);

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
