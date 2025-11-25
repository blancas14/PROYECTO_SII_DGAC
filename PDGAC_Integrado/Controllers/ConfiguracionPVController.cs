using Entidades;
using LogicaNegocios;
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
    [UserSystem]
    public class ConfiguracionPVController : Controller
    {
        
        public ActionResult IndexLV()
        {
            
            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearch( int NumPag = 0, int CantRegxPag = 10)
        {
            var lMaeInicio = new T_MAE_INICIO_LV_LN().prd_select_inicio_lv();

            var total = 10;

            return Json(new { Rpta = true, DataLV = lMaeInicio, TotalVirtual = total }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult ListaVerificacion(string Index)
        {
            T_MAE_INICIO_LV oInicio = null;

            ViewBag.CoordinacionTecnica = new T_GENM_COORDINACION_TECNICA_LN().prd_select_coordinacion2();

            if (string.IsNullOrEmpty(Index))
            {
                oInicio = new T_MAE_INICIO_LV();
            }
            else
            {
                oInicio = new T_MAE_INICIO_LV_LN().prd_get_inicio_lv(Index);
            }

            return PartialView("ListaVerificacion", oInicio);
        }

        [AjaxOnly]
        [HttpPost]
        public ActionResult SaveInicioLista(T_MAE_INICIO_LV oInicio)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                var valido = TryUpdateModel<T_MAE_INICIO_LV>(oInicio);

                if (valido)
                {

                    oInicio.FEC_ACT = Variables.FechaHoy;
                    oInicio.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_MAE_INICIO_LV_LN().prd_update_inicio_lv(oInicio);
                    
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

        public ActionResult IndexPV()
        {

            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchPV(int NumPag = 0, int CantRegxPag = 10)
        {
            var lMaePV = new T_MAE_CONTADOR_PLAN_VIGILANCIA_LN().prd_select_main_pv();

            var total = 10;

            return Json(new { Rpta = true, DataPV = lMaePV, TotalVirtual = total }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult PlanVigilancia(string Index)
        {
            T_MAE_CONTADOR_PLAN_VIGILANCIA oContador = null;

            ViewBag.CoordinacionTecnica = new T_GENM_COORDINACION_TECNICA_LN().prd_select_coordinacion2();

            if (string.IsNullOrEmpty(Index))
            {
                oContador = new T_MAE_CONTADOR_PLAN_VIGILANCIA();
            }
            else
            {
                oContador = new T_MAE_CONTADOR_PLAN_VIGILANCIA_LN().prd_get_main_pv(Index);
            }

            return PartialView("PlanVigilancia", oContador);
        }

        [AjaxOnly]
        [HttpPost]
        public ActionResult SavePlanVigilancia(T_MAE_CONTADOR_PLAN_VIGILANCIA oContador)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                var valido = TryUpdateModel<T_MAE_CONTADOR_PLAN_VIGILANCIA>(oContador);

                if (valido)
                {
                    if (string.IsNullOrEmpty(oContador.XID_CONTADOR_PLAN_VIGILANCIA))
                    {
                        
                        result = new T_MAE_CONTADOR_PLAN_VIGILANCIA_LN().prd_inserta_main_pv(oContador);
                    }
                    else
                    {
                        
                        result = new T_MAE_CONTADOR_PLAN_VIGILANCIA_LN().prd_actualiza_main_pv(oContador);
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
