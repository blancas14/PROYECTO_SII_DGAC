using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Models;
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
    public class PveBandejaCalificacionController : baseController
    {
        //
        // GET: /PveBandejaCalificacion/

        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.SelExamenComlingPve = new T_GENM_EXAMEN_COMLING_PVE_LN().prd_Select_Examen_Comling_Pve();
            ViewBag.SelEstadoExamenPve = new T_MAE_ESTADO_EXAMEN_PVE_LN().prd_Select_Estado_Examen_Pve();

            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxBandejaEvaluacionComlingPve(T_GENM_EVALUACION_COMLING_PVE p_Genm_Evaluacion_Comling_Pve, int NumPag = 0, int CantRegxPag = 10)
        {
            var l_Genm_Evaluacion_Comling_Pve = new T_GENM_EVALUACION_COMLING_PVE_LN().prd_Bandeja_Evaluacion_Comling_Pve(p_Genm_Evaluacion_Comling_Pve, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Genm_Evaluacion_Comling_Pve);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveAsignacion(V_SWITCH_EVALUACION_COMLING_PVE v_Switch_Evaluacion_Comling_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    var o_Gend_Monitoreo_Eval_Comling = new T_GEND_MONITOREO_EXAM_COMLING();

                    o_Gend_Monitoreo_Eval_Comling.XID_EVALUACION_COMLING_PVE = v_Switch_Evaluacion_Comling_Pve.XID_EVALUACION_COMLING_PVE;
                    o_Gend_Monitoreo_Eval_Comling.DESCRIPCION = v_Switch_Evaluacion_Comling_Pve.MOTIVO;
                    o_Gend_Monitoreo_Eval_Comling.FLG_ESTADO = v_Switch_Evaluacion_Comling_Pve.FLG_ESTADO;
                    o_Gend_Monitoreo_Eval_Comling.FEC_REG = Variables.FechaHoy;
                    o_Gend_Monitoreo_Eval_Comling.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GEND_MONITOREO_EXAM_COMLING_LN().prd_Switch_Evaluacion_Comling_Pve(o_Gend_Monitoreo_Eval_Comling);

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
