using Componentes;
using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Models;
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
    public class PveReservaExamComlingController : baseController
    {
        private static readonly ILogger _logger = LogHelper.GetLogger(typeof(PveReservaExamComlingController));

        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.SelEstadoTramitePve = new T_MAE_ESTADO_TRAMITE_PVE_LN().prd_Select_Estado_Tramite_Pve();

            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchReservaExamComlingPve(T_GENM_RESERVA_EXAMEN_PVE p_Genm_Reserva_Examen_Pve, string StartDate, string EndDate)
        {
            p_Genm_Reserva_Examen_Pve.ID_TIPO_EXAMEN_PVE = (int)EnumTipoExamenPve.ExamenCompetenciaLinguistica;

            var l_Genm_Reserva_Examen_Pve = new T_GENM_RESERVA_EXAMEN_PVE_LN().prd_Search_Reserva_Examen_Pve(p_Genm_Reserva_Examen_Pve, StartDate, EndDate);

            return JsonData(l_Genm_Reserva_Examen_Pve);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult ReservaExamComlingPve()
        {
            ViewBag.SelEvaluacionPve = new T_GEND_EVALUACION_PVE_LN().prd_Select_Evaluacion_Pve((int)EnumTipoExamenPve.ExamenCompetenciaLinguistica);
            ViewBag.SelPersonaJuridica = new T_GENM_PERSONA_JURIDICA_LN().prd_sel_juridica_certificada();
            ViewBag.SelTipoLicencia = new T_MAE_TIPO_LICENCIA_LN().prd_select_tipo_licencia();

            return PartialView("_ReservaExamComlingPve");
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSelectPostulantePve(string NOMBRE_COMPLETO = "")
        {
            var l_Genm_Usuario_Pve = new List<T_GENM_USUARIO_PVE>();

            if (!string.IsNullOrEmpty(NOMBRE_COMPLETO))
            {
                l_Genm_Usuario_Pve = new T_GENM_RESERVA_EXAMEN_PVE_LN().prd_Select_Usuario_Pve(NOMBRE_COMPLETO, (int)EnumTipoExamenPve.ExamenCompetenciaLinguistica);
            }

            return JsonData(l_Genm_Usuario_Pve);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSelectProgramacionExamComlingPve(string StartDate = "", string EndDate = "")
        {
            var dates = new List<string>();

            if (!string.IsNullOrEmpty(StartDate) && StringHelper.IsValidDate(StartDate, "dd/MM/yyyy") && !string.IsNullOrEmpty(EndDate) && StringHelper.IsValidDate(EndDate, "dd/MM/yyyy"))
            {
                dates = new T_GENM_RESERVA_EXAMEN_PVE_LN().prd_Select_Programacion_Examen_Pve(StartDate, EndDate, (int)EnumTipoExamenPve.ExamenCompetenciaLinguistica);
            }

            return JsonData(dates);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSelectTurnoExamComlingPve(string XFECHA_EVALUACION = "", string XID_EVALUACION_PVE = "")
        {
            var l_Mae_Turno_Examen_Pve = new List<T_MAE_TURNO_EXAMEN_PVE>();

            if (!string.IsNullOrEmpty(XFECHA_EVALUACION) && StringHelper.IsValidDate(XFECHA_EVALUACION, "dd/MM/yyyy") && !string.IsNullOrEmpty(XID_EVALUACION_PVE))
            {
                l_Mae_Turno_Examen_Pve = new T_GENM_RESERVA_EXAMEN_PVE_LN().prd_Select_Cupo_Examen_Pve(XFECHA_EVALUACION, XID_EVALUACION_PVE, (int)EnumTipoExamenPve.ExamenCompetenciaLinguistica);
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
        public ActionResult AjaxSaveReservaExamComlingPve(T_GENM_RESERVA_EXAMEN_PVE o_Genm_Reserva_Examen_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    o_Genm_Reserva_Examen_Pve.ID_TIPO_EXAMEN_PVE = (int)EnumTipoExamenPve.ExamenCompetenciaLinguistica;
                    o_Genm_Reserva_Examen_Pve.NRO_EXPEDIENTE = "S/N"; //new WServiceSTDServiceAgent().CrearExpediente(o_Genm_Reserva_Examen_Pve);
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

        [HttpGet]
        public ActionResult CancelReservaExamComlingPve(string XID_RESERVA_EXAMEN_PVE = "")
        {
            if (string.IsNullOrEmpty(XID_RESERVA_EXAMEN_PVE))
            {
                return HttpNotFound();
            }

            ViewBag.ObjReservaExamenPve = new T_GENM_RESERVA_EXAMEN_PVE_LN().prd_Get_Reserva_Examen_Pve(XID_RESERVA_EXAMEN_PVE);

            return PartialView("_CancelReservaExamComlingPve");
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxCancelReservaExamComlingPve(V_CANCEL_RESERVA_EXAM_COMLING_PVE v_Cancel_Reserva_Exam_Comling_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    var o_Genm_Reserva_Examen_Pve = new T_GENM_RESERVA_EXAMEN_PVE();
                    o_Genm_Reserva_Examen_Pve.XID_RESERVA_EXAMEN_PVE = v_Cancel_Reserva_Exam_Comling_Pve.XID_RESERVA_EXAMEN_PVE;
                    o_Genm_Reserva_Examen_Pve.ID_ESTADO_TRAMITE_PVE = v_Cancel_Reserva_Exam_Comling_Pve.ID_ESTADO_TRAMITE_PVE;
                    o_Genm_Reserva_Examen_Pve.COMENTARIO = v_Cancel_Reserva_Exam_Comling_Pve.COMENTARIO;
                    o_Genm_Reserva_Examen_Pve.FLG_ENVIO_CORREO = v_Cancel_Reserva_Exam_Comling_Pve.FLG_ENVIO_CORREO;
                    o_Genm_Reserva_Examen_Pve.ID_TIPO_EXAMEN_PVE = (int)EnumTipoExamenPve.ExamenCompetenciaLinguistica;
                    o_Genm_Reserva_Examen_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_Genm_Reserva_Examen_Pve.FEC_ACT = Variables.FechaHoy;

                    result = new T_GENM_RESERVA_EXAMEN_PVE_LN().prd_Cancel_Reserva_Examen_Pve(o_Genm_Reserva_Examen_Pve);

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    if (!SendMailCancelReservaExamComlingPve(o_Genm_Reserva_Examen_Pve.XID_RESERVA_EXAMEN_PVE))
                    {
                        return Json(new { Rpta = true, Message = "Se guardo con exito, pero no se pudo enviar la notificación por correo electrónico.", IsProcessComplete = false }, JsonRequestBehavior.AllowGet);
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
        public ActionResult CancelAllReservaExamComlingPve(string XFECHA_EVALUACION = "")
        {
            if (string.IsNullOrEmpty(XFECHA_EVALUACION))
            {
                return HttpNotFound();
            }

            ViewBag.SelReservaExamenPve = new T_GENM_RESERVA_EXAMEN_PVE_LN().prd_Select_Reserva_Examen_Pve(XFECHA_EVALUACION, (int)EnumTipoExamenPve.ExamenCompetenciaLinguistica);

            var v_Cancel_All_Reserva_Exam_Comling_Pve = new V_CANCEL_ALL_RESERVA_EXAM_COMLING_PVE() { XFECHA_EVALUACION = XFECHA_EVALUACION, FLG_ENVIO_CORREO = true };

            return PartialView("_CancelAllReservaExamComlingPve", v_Cancel_All_Reserva_Exam_Comling_Pve);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxCancelAllReservaExamComlingPve(V_CANCEL_ALL_RESERVA_EXAM_COMLING_PVE v_Cancel_All_Reserva_Exam_Comling_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    var o_Genm_Reserva_Examen_Pve = new T_GENM_RESERVA_EXAMEN_PVE();
                    o_Genm_Reserva_Examen_Pve.XFECHA_EVALUACION = v_Cancel_All_Reserva_Exam_Comling_Pve.XFECHA_EVALUACION;
                    o_Genm_Reserva_Examen_Pve.ID_ESTADO_TRAMITE_PVE = v_Cancel_All_Reserva_Exam_Comling_Pve.ID_ESTADO_TRAMITE_PVE;
                    o_Genm_Reserva_Examen_Pve.COMENTARIO = v_Cancel_All_Reserva_Exam_Comling_Pve.COMENTARIO;
                    o_Genm_Reserva_Examen_Pve.FLG_ENVIO_CORREO = v_Cancel_All_Reserva_Exam_Comling_Pve.FLG_ENVIO_CORREO;
                    o_Genm_Reserva_Examen_Pve.ID_TIPO_EXAMEN_PVE = (int)EnumTipoExamenPve.ExamenCompetenciaLinguistica;
                    o_Genm_Reserva_Examen_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_Genm_Reserva_Examen_Pve.FEC_ACT = Variables.FechaHoy;

                    result = new T_GENM_RESERVA_EXAMEN_PVE_LN().prd_Cancel_All_Reserva_Examen_Pve(o_Genm_Reserva_Examen_Pve);

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    var l_Genm_Reserva_Examen_Pve = new T_GENM_RESERVA_EXAMEN_PVE_LN().prd_Select_Reserva_Examen_Pve(o_Genm_Reserva_Examen_Pve.XFECHA_EVALUACION, (int)EnumTipoExamenPve.ExamenCompetenciaLinguistica);
                    
                    foreach (var item in l_Genm_Reserva_Examen_Pve)
                    {
                        if (item.ID_TIPO_EXAMEN_PVE == (int)EnumEstadoTramitePve.Pendiente || item.ID_TIPO_EXAMEN_PVE == (int)EnumEstadoTramitePve.Confirmado)
                        {
                            SendMailCancelReservaExamComlingPve(o_Genm_Reserva_Examen_Pve.XID_RESERVA_EXAMEN_PVE);
                        }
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

        private bool SendMailCancelReservaExamComlingPve(string XID_RESERVA_EXAMEN_PVE)
        {
            try
            {
                var o_Genm_Reserva_Examen_Pve = new T_GENM_RESERVA_EXAMEN_PVE_LN().prd_Get_Reserva_Examen_Pve(XID_RESERVA_EXAMEN_PVE);

                var asunto = "PLATAFORMA VIRTUAL DE EXÁMENES DE LA DGAC";
                var destinatario = o_Genm_Reserva_Examen_Pve.CORREO;
                if (ConfigHelper.GetSetting("Environment") == "dev")
                {
                    destinatario = "angel.cayo.morales@gmail.com";
                }
                var cuerpo = "Su examen acaba de ser '" + o_Genm_Reserva_Examen_Pve.DESC_ESTADO_TRAMITE_PVE + "', por el siguiente motivos: " + o_Genm_Reserva_Examen_Pve.COMENTARIO;

                return MailHelper.EnvioCorreo(asunto, destinatario, cuerpo);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.Message, ex);
                return false;
            }
        }
    }
}
