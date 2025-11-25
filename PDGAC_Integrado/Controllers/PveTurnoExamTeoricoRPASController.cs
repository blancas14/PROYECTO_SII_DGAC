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
    public class PveTurnoExamTeoricoRPASController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchTurnoExamTeoricoRPASPve(T_MAE_TURNO_EXAMEN_PVE p_Mae_Turno_Examen_Pve, int NumPag = 0, int CantRegxPag = 10)
        {
            p_Mae_Turno_Examen_Pve.ID_TIPO_EXAMEN_PVE = (int)EnumTipoExamenPve.ExamenTeoricoRPAS;

            var l_Mae_Turno_Examen_Pve = new T_MAE_TURNO_EXAMEN_PVE_LN().prd_Search_Turno_Examen_Pve(p_Mae_Turno_Examen_Pve, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Mae_Turno_Examen_Pve);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult TurnoExamTeoricoRPASPve(string XID_TURNO_EXAMEN_PVE = "")
        {
            T_MAE_TURNO_EXAMEN_PVE o_Mae_Turno_Examen_Pve = null;

            if (string.IsNullOrEmpty(XID_TURNO_EXAMEN_PVE))
            {
                o_Mae_Turno_Examen_Pve = new T_MAE_TURNO_EXAMEN_PVE();
            }
            else
            {
                o_Mae_Turno_Examen_Pve = new T_MAE_TURNO_EXAMEN_PVE_LN().prd_Get_Turno_Examen_Pve(XID_TURNO_EXAMEN_PVE);
            }

            return PartialView("_TurnoExamTeoricoRPASPve", o_Mae_Turno_Examen_Pve);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveTurnoExamTeoricoRPASPve(T_MAE_TURNO_EXAMEN_PVE o_Mae_Turno_Examen_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    o_Mae_Turno_Examen_Pve.ID_TIPO_EXAMEN_PVE = (int)EnumTipoExamenPve.ExamenTeoricoRPAS;
                    
                    if (string.IsNullOrEmpty(o_Mae_Turno_Examen_Pve.XID_TURNO_EXAMEN_PVE))
                    {
                        o_Mae_Turno_Examen_Pve.FEC_REG = Variables.FechaHoy;
                        o_Mae_Turno_Examen_Pve.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_MAE_TURNO_EXAMEN_PVE_LN().prd_Insert_Turno_Examen_Pve(o_Mae_Turno_Examen_Pve);
                    }
                    else
                    {
                        o_Mae_Turno_Examen_Pve.FEC_ACT = Variables.FechaHoy;
                        o_Mae_Turno_Examen_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_MAE_TURNO_EXAMEN_PVE_LN().prd_Update_Turno_Examen_Pve(o_Mae_Turno_Examen_Pve);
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
