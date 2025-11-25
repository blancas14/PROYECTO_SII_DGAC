using AutoMapper;
using Entidades;
using LogicaNegocios;
using PDGAC_IntegradoWCF.DTO;
using PDGAC_IntegradoWCF.Filters;
using PDGAC_IntegradoWCF.Interfaces;
using PDGAC_IntegradoWCF.Models;
using PDGAC_IntegradoWCF.Utils;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.ServiceModel.Web;
using System.Web;
using UtilesWeb;
using UtilFactoria;
using UtilFactoria.Log;

namespace PDGAC_IntegradoWCF
{
    [AutomapServiceBehavior]
    public class PveReservaExamComlingService : IPveReservaExamComlingService
    {
        private static readonly ILogger _logger = LogHelper.GetLogger(typeof(PveReservaExamComlingService));

        public PveReservaExamComlingService()
        {
            HttpContext.Current.Session["AuthAccount"] = new T_GENM_USUARIO()
            {
                AuthKey = ConfigurationManager.AppSettings["EncryptedText"].ToString()
            };
        }

        [Authorization]
        public List<T_GEND_EVALUACION_PVE_WCF> Listar_Evaluacion_Pve()
        {
            var l_Gend_Evaluacion_Pve = new T_GEND_EVALUACION_PVE_LN().prd_Select_Evaluacion_Pve((int)EnumTipoExamenPve.ExamenCompetenciaLinguistica);

            return Mapper.Map<List<T_GEND_EVALUACION_PVE_WCF>>(l_Gend_Evaluacion_Pve);
        }

        [Authorization]
        public List<T_GENM_PERSONA_JURIDICA_WCF> Listar_Persona_Juridica()
        {
            var l_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA_LN().prd_sel_juridica_certificada();

            return Mapper.Map<List<T_GENM_PERSONA_JURIDICA_WCF>>(l_Genm_Persona_Juridica);
        }

        [Authorization]
        public List<T_MAE_TIPO_LICENCIA_WCF> Listar_Tipo_Licencia(string XID_EVALUACION_PVE)
        {
            var l_Gend_Examen_Tipo_Licencia = new List<T_GEND_EXAMEN_TIPO_LICENCIA>();

            if (!string.IsNullOrEmpty(XID_EVALUACION_PVE))
            {
                l_Gend_Examen_Tipo_Licencia = new T_GENM_RESERVA_EXAMEN_PVE_LN().prd_Select_Examen_Tipo_Licencia(XID_EVALUACION_PVE, (int)EnumTipoExamenPve.ExamenCompetenciaLinguistica);
            }

            return Mapper.Map<List<T_MAE_TIPO_LICENCIA_WCF>>(l_Gend_Examen_Tipo_Licencia);
        }

        [Authorization]
        public List<string> Listar_Programacion_Examen_Pve(string XFECHA_DESDE, string XFECHA_HASTA)
        {
            var dates = new List<string>();

            if (!string.IsNullOrEmpty(XFECHA_DESDE) && StringHelper.IsValidDate(XFECHA_DESDE, "dd/MM/yyyy")
                && !string.IsNullOrEmpty(XFECHA_HASTA) && StringHelper.IsValidDate(XFECHA_HASTA, "dd/MM/yyyy"))
            {
                dates = new T_GENM_RESERVA_EXAMEN_PVE_LN().prd_Select_Programacion_Examen_Pve(XFECHA_DESDE, XFECHA_HASTA, (int)EnumTipoExamenPve.ExamenCompetenciaLinguistica);
            }

            return dates;
        }

        [Authorization]
        public List<T_MAE_TURNO_EXAMEN_PVE_WCF> Listar_Turno_Examen_Pve(string XFECHA_EVALUACION, string XID_EVALUACION_PVE)
        {
            var l_Mae_Turno_Examen_Pve = new List<T_MAE_TURNO_EXAMEN_PVE>();

            if (!string.IsNullOrEmpty(XFECHA_EVALUACION) 
                && StringHelper.IsValidDate(XFECHA_EVALUACION, "dd/MM/yyyy") 
                && !string.IsNullOrEmpty(XID_EVALUACION_PVE) 
                && StringHelper.IsValidEncryptedString(XID_EVALUACION_PVE, VariablesWeb.AuthKey))
            {
                l_Mae_Turno_Examen_Pve = new T_GENM_RESERVA_EXAMEN_PVE_LN().prd_Select_Cupo_Examen_Pve(XFECHA_EVALUACION, XID_EVALUACION_PVE, (int)EnumTipoExamenPve.ExamenCompetenciaLinguistica);
            }

            return Mapper.Map<List<T_MAE_TURNO_EXAMEN_PVE_WCF>>(l_Mae_Turno_Examen_Pve);
        }

        [Authorization]
        public T_GENM_USUARIO_PVE_WCF Obtener_Usuario_Pve(string ID_DOCUMENTO_TUPA, string NUMERO_DOCUMENTO, string APELLIDO_PATERNO, string APELLIDO_MATERNO, string NOMBRES, string CORREO)
        {
            #region BADREQUEST
            var response = new StatusResponse();

            var v_Get_Usuario_Pve_Wcf = new V_GET_USUARIO_PVE_WCF()
            {
                ID_DOCUMENTO_TUPA = ID_DOCUMENTO_TUPA,
                NUMERO_DOCUMENTO = NUMERO_DOCUMENTO,
                APELLIDO_PATERNO = APELLIDO_PATERNO,
                APELLIDO_MATERNO = APELLIDO_MATERNO,
                NOMBRES = NOMBRES,
                CORREO = CORREO
            };

            var validationResults = ValidatorHelper.Validate(v_Get_Usuario_Pve_Wcf);

            if (validationResults.Count > 0)
            {
                response.Success = false;
                response.Code = "400";
                response.Message = "Solicitud incorrecta";
                response.Validations = validationResults.Select(o => o.ErrorMessage).ToList();

                throw new WebFaultException<StatusResponse>(response, HttpStatusCode.BadRequest);
            }
            #endregion

            var o_Genm_Usuario_Pve = new T_GENM_USUARIO_PVE_LN().prd_Get_Or_New_Usuario_Pve(new T_GENM_PERSONA_NATURAL_PVE()
            {
                ID_DOCUMENTO_TUPA = ID_DOCUMENTO_TUPA,
                NUMERO_DOCUMENTO = NUMERO_DOCUMENTO,
                APELLIDO_PATERNO = APELLIDO_PATERNO,
                APELLIDO_MATERNO = APELLIDO_MATERNO,
                NOMBRES = NOMBRES,
                CORREO = CORREO
            });

            return Mapper.Map<T_GENM_USUARIO_PVE_WCF>(o_Genm_Usuario_Pve);
        }

        [Authorization]
        public StatusResponse Insertar_Reserva_Examen_Pve(V_SAVE_RESERVA_EXAMEN_PVE_WCF v_Save_Reserva_Examen_Pve_Wcf)
        {
            var response = new StatusResponse();

            try
            {
                var validationResults = ValidatorHelper.Validate(v_Save_Reserva_Examen_Pve_Wcf);
                
                if (validationResults.Count > 0)
                {
                    response.Success = false;
                    response.Code = "400";
                    response.Message = "No se puede grabar";
                    response.Validations = validationResults.Select(o => o.ErrorMessage).ToList();
                    return response;
                }

                var o_Genm_Reserva_Examen_Pve = Mapper.Map<T_GENM_RESERVA_EXAMEN_PVE>(v_Save_Reserva_Examen_Pve_Wcf);
                o_Genm_Reserva_Examen_Pve.ID_TIPO_EXAMEN_PVE = (int)EnumTipoExamenPve.ExamenCompetenciaLinguistica;
                o_Genm_Reserva_Examen_Pve.ID_ESTADO_TRAMITE_PVE = ConfigHelper.GetSetting("env") == "dev" 
                    ? (int)EnumEstadoTramitePve.Confirmado : (int)EnumEstadoTramitePve.Pendiente;
                o_Genm_Reserva_Examen_Pve.FEC_REG = Variables.FechaHoy;

                var result = new T_GENM_RESERVA_EXAMEN_PVE_LN().prd_Insert_Reserva_Examen_Pve(o_Genm_Reserva_Examen_Pve);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    response.Success = false;
                    response.Code = "400";
                    response.Message = "No se puede grabar";
                    response.Validations = new List<string>() { result["message"].ToString() };
                    return response;
                }

                response.Success = true;
                response.Code = "200";
                response.Message = result["message"].ToString();
                return response;
            }
            catch (Exception ex)
            {
                _logger.Error("No se puede grabar", ex);
                
                WebOperationContext.Current.OutgoingResponse.StatusCode = HttpStatusCode.InternalServerError;

                response.Success = false;
                response.Code = "500";
                response.Message = "¡Lo sentimos! Hubo un problema";
                return response;
            }
        }

        [Authorization]
        public StatusResponse Update_Reserva_Examen_Pve(V_UPDATE_RESERVA_EXAMEN_PVE_WCF v_Update_Reserva_Examen_Pve_Wcf)
        {
            var response = new StatusResponse();

            try
            {
                var validationResults = ValidatorHelper.Validate(v_Update_Reserva_Examen_Pve_Wcf);

                if (validationResults.Count > 0)
                {
                    response.Success = false;
                    response.Code = "400";
                    response.Message = "No se puede grabar";
                    response.Validations = validationResults.Select(o => o.ErrorMessage).ToList();
                    return response;
                }

                var o_Genm_Reserva_Examen_Pve = new T_GENM_RESERVA_EXAMEN_PVE();
                o_Genm_Reserva_Examen_Pve.ID_TIPO_EXAMEN_PVE = (int)EnumTipoExamenPve.ExamenCompetenciaLinguistica;
                o_Genm_Reserva_Examen_Pve.ID_TRAMITE_TUPA = v_Update_Reserva_Examen_Pve_Wcf.ID_TRAMITE_TUPA;
                o_Genm_Reserva_Examen_Pve.NRO_EXPEDIENTE = v_Update_Reserva_Examen_Pve_Wcf.NRO_EXPEDIENTE;
                o_Genm_Reserva_Examen_Pve.ID_ESTADO_TRAMITE_PVE = (Int32)EnumEstadoTramitePve.Confirmado;
                o_Genm_Reserva_Examen_Pve.FEC_ACT = Variables.FechaHoy;

                var result = new T_GENM_RESERVA_EXAMEN_PVE_LN().prd_Update_Reserva_Examen_Pve(o_Genm_Reserva_Examen_Pve);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    response.Success = false;
                    response.Code = "400";
                    response.Message = "No se puede grabar";
                    response.Validations = new List<string>() { result["message"].ToString() };
                    return response;
                }

                response.Success = true;
                response.Code = "200";
                response.Message = result["message"].ToString();
                return response;
            }
            catch (Exception ex)
            {
                _logger.Error("No se puede grabar", ex);
                
                WebOperationContext.Current.OutgoingResponse.StatusCode = HttpStatusCode.InternalServerError;

                response.Success = false;
                response.Code = "500";
                response.Message = "¡Lo sentimos! Hubo un problema";
                return response;
            }
        }
    }
}
