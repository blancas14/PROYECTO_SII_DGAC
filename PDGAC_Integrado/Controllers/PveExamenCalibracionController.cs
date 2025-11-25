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
    public class PveExamenCalibracionController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            var o_Genm_Examen_Calibracion_Pve = new T_GENM_EXAMEN_CALIBRACION_PVE_LN().prd_Get_Examen_Calibracion_Pve();

            return View(o_Genm_Examen_Calibracion_Pve);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveExamenCalibracionPve(T_GENM_EXAMEN_CALIBRACION_PVE o_Genm_Examen_Calibracion_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    o_Genm_Examen_Calibracion_Pve.FEC_ACT = Variables.FechaHoy;
                    o_Genm_Examen_Calibracion_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GENM_EXAMEN_CALIBRACION_PVE_LN().prd_Update_Examen_Calibracion_Pve(o_Genm_Examen_Calibracion_Pve);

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

