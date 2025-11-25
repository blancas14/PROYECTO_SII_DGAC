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
    public class PveFechaTurnoExamTeoricoRPASController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.SelTurnoExamenPve = new T_MAE_TURNO_EXAMEN_PVE_LN().prd_Select_Turno_Examen_Pve((int)EnumTipoExamenPve.ExamenTeoricoRPAS);

            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchFechaTurnoExamTeoricoRPASPve(T_GEND_FECHA_TURNO_EXAMEN_PVE p_Genm_Fecha_Turno_Examen_Pve, string StartDate, string EndDate)
        {
            p_Genm_Fecha_Turno_Examen_Pve.ID_TIPO_EXAMEN_PVE = (int)EnumTipoExamenPve.ExamenTeoricoRPAS;

            var l_Genm_Fecha_Turno_Examen_Pve = new T_GEND_FECHA_TURNO_EXAMEN_PVE_LN().prd_Search_Fecha_Turno_Examen_Pve(p_Genm_Fecha_Turno_Examen_Pve, StartDate, EndDate);

            return JsonData(l_Genm_Fecha_Turno_Examen_Pve);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult ProgramacionExamTeoricoRPASPve()
        {
            ViewBag.SelTurnoExamenPve = new T_MAE_TURNO_EXAMEN_PVE_LN().prd_Select_Turno_Examen_Pve((int)EnumTipoExamenPve.ExamenTeoricoRPAS);

            return PartialView("_ProgramacionExamTeoricoRPASPve");
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSelectTurnoExamTeoricoRPASPve()
        {
            var l_Mae_Turno_Examen_Pve = new T_MAE_TURNO_EXAMEN_PVE_LN().prd_Select_Turno_Examen_Pve((int)EnumTipoExamenPve.ExamenTeoricoRPAS);

            return JsonData(l_Mae_Turno_Examen_Pve);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveProgramacionExamTeoricoRPASPve(T_AUX_PROGRAMACION_EXAM_PVE o_Aux_Programacion_Exam_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    o_Aux_Programacion_Exam_Pve.ID_TIPO_EXAMEN_PVE = (int)EnumTipoExamenPve.ExamenTeoricoRPAS;
                    o_Aux_Programacion_Exam_Pve.FEC_ACT = Variables.FechaHoy;
                    o_Aux_Programacion_Exam_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GEND_FECHA_TURNO_EXAMEN_PVE_LN().prd_Insert_Programacion_Exam_Pve(o_Aux_Programacion_Exam_Pve);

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
