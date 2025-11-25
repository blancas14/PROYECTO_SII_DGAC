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
using UtilFactoria.Log;

namespace PDGAC_Integrado.Controllers
{
    [UserAuthorize]
    public class PveReservaExamTeoricoRPASController : baseController
    {
        private static readonly ILogger _logger = LogHelper.GetLogger(typeof(PveReservaExamTeoricoRPASController));

        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.SelEstadoTramitePve = new T_MAE_ESTADO_TRAMITE_PVE_LN().prd_Select_Estado_Tramite_Pve();

            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchReservaExamTeoricoRPASPve(T_GENM_RESERVA_EXAMEN_PVE p_Genm_Reserva_Examen_Pve, string StartDate, string EndDate)
        {
            p_Genm_Reserva_Examen_Pve.ID_TIPO_EXAMEN_PVE = (int)EnumTipoExamenPve.ExamenTeoricoRPAS;

            var l_Genm_Reserva_Examen_Pve = new T_GENM_RESERVA_EXAMEN_PVE_LN().prd_Search_Reserva_Examen_Pve(p_Genm_Reserva_Examen_Pve, StartDate, EndDate);

            return JsonData(l_Genm_Reserva_Examen_Pve);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult ReservaExamTeoricoRPASPve()
        {
            ViewBag.SelEvaluacionPve = new T_GEND_EVALUACION_PVE_LN().prd_Select_Evaluacion_Pve((int)EnumTipoExamenPve.ExamenTeoricoRPAS);
            ViewBag.SelPersonaJuridica = new T_GENM_RESERVA_EXAMEN_PVE_LN().prd_Select_CIAC_AOC();

            return PartialView("_ReservaExamTeoricoRPASPve");
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSelectPostulantePve(string NOMBRE_COMPLETO = "")
        {
            var l_Genm_Usuario_Pve = new List<T_GENM_USUARIO_PVE>();

            if (!string.IsNullOrEmpty(NOMBRE_COMPLETO))
            {
                l_Genm_Usuario_Pve = new T_GENM_RESERVA_EXAMEN_PVE_LN().prd_Select_Usuario_Pve(NOMBRE_COMPLETO, (int)EnumTipoExamenPve.ExamenTeoricoRPAS);
            }

            return JsonData(l_Genm_Usuario_Pve);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSelectProgramacionExamTeoricoRPASPve(string StartDate = "", string EndDate = "")
        {
            var dates = new List<string>();

            if (!string.IsNullOrEmpty(StartDate) && StringHelper.IsValidDate(StartDate, "dd/MM/yyyy") && !string.IsNullOrEmpty(EndDate) && StringHelper.IsValidDate(EndDate, "dd/MM/yyyy"))
            {
                dates = new T_GENM_RESERVA_EXAMEN_PVE_LN().prd_Select_Programacion_Examen_Pve(StartDate, EndDate, (int)EnumTipoExamenPve.ExamenTeoricoRPAS);
            }

            return JsonData(dates);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSelectTurnoExamTeoricoRPASPve(string XFECHA_EVALUACION = "", string XID_EVALUACION_PVE = "")
        {
            var l_Mae_Turno_Examen_Pve = new List<T_MAE_TURNO_EXAMEN_PVE>();

            if (!string.IsNullOrEmpty(XFECHA_EVALUACION) && StringHelper.IsValidDate(XFECHA_EVALUACION, "dd/MM/yyyy") && !string.IsNullOrEmpty(XID_EVALUACION_PVE))
            {
                l_Mae_Turno_Examen_Pve = new T_GENM_RESERVA_EXAMEN_PVE_LN().prd_Select_Cupo_Examen_Pve(XFECHA_EVALUACION, XID_EVALUACION_PVE, (int)EnumTipoExamenPve.ExamenTeoricoRPAS);
            }
            return JsonData(l_Mae_Turno_Examen_Pve);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult Details(string XID_RESERVA_EXAMEN_PVE = "")
        {
            var o_Genm_Reserva_Examen_Pve = new T_GENM_RESERVA_EXAMEN_PVE_LN().prd_Get_Reserva_Examen_Pve(XID_RESERVA_EXAMEN_PVE);

            return PartialView("_Details", o_Genm_Reserva_Examen_Pve);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSelectUsuarioPve(string NOMBRE_COMPLETO = "")
        {
            var l_Genm_Usuario_Pve = new List<T_GENM_USUARIO_PVE>();

            if (!string.IsNullOrEmpty(NOMBRE_COMPLETO))
            {
                l_Genm_Usuario_Pve = new T_GENM_USUARIO_PVE_LN().prd_Select_Usuario_Pve(NOMBRE_COMPLETO);
            }

            return JsonData(l_Genm_Usuario_Pve);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveReservaExamTeoricoRPASPve(T_GENM_RESERVA_EXAMEN_PVE o_Genm_Reserva_Examen_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    o_Genm_Reserva_Examen_Pve.ID_TIPO_EXAMEN_PVE = (int)EnumTipoExamenPve.ExamenTeoricoRPAS;
                    o_Genm_Reserva_Examen_Pve.NRO_EXPEDIENTE = "S/N";
                    o_Genm_Reserva_Examen_Pve.FLG_USUARIO_INTERNO = true;

                    if (string.IsNullOrEmpty(o_Genm_Reserva_Examen_Pve.XID_RESERVA_EXAMEN_PVE))
                    {
                        o_Genm_Reserva_Examen_Pve.ID_ESTADO_TRAMITE_PVE = (int)EnumEstadoTramitePve.Confirmado;
                        o_Genm_Reserva_Examen_Pve.FEC_REG = Variables.FechaHoy;
                        o_Genm_Reserva_Examen_Pve.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_RESERVA_EXAMEN_PVE_LN().prd_Insert_Reserva_Examen_Pve(o_Genm_Reserva_Examen_Pve);
                    }
                    else
                    {
                        o_Genm_Reserva_Examen_Pve.FEC_ACT = Variables.FechaHoy;
                        o_Genm_Reserva_Examen_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_RESERVA_EXAMEN_PVE_LN().prd_Update_Reserva_Examen_Pve(o_Genm_Reserva_Examen_Pve);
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
