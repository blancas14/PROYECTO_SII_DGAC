using AutoMapper;
using Entidades;
using LogicaNegocios;
using Microsoft.IdentityModel.Tokens;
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
using UtilFactoria;
using UtilFactoria.Log;

namespace PDGAC_IntegradoWCF
{
    [AutomapServiceBehavior]
    public class PersonalAeronauticoService : IPersonalAeronauticoService
    {
        private static readonly ILogger _logger = LogHelper.GetLogger(typeof(PersonalAeronauticoService));

        public PersonalAeronauticoService()
        {
            HttpContext.Current.Session["AuthAccount"] = new T_GENM_USUARIO()
            {
                AuthKey = ConfigurationManager.AppSettings["EncryptedText"].ToString()
            };
        }

        public StatusResponse<T_GENM_USUARIO_WCF> Login_Usuario_Personal_Aeronautico(V_LOGIN_USUARIO_PA_WCF v_Login_Usuario_Pa_Wcf)
        {
            var response = new StatusResponse<T_GENM_USUARIO_WCF>();

            try
            {
                var validations = ValidatorHelper.Validate(v_Login_Usuario_Pa_Wcf);

                if (validations.Count > 0)
                {
                    response.Success = false;
                    response.Code = "400";
                    response.Message = "Error de validación";
                    response.Validations = validations.Select(o => o.ErrorMessage).ToList();
                    return response;
                }

                var o_Genm_Usuario = Mapper.Map<T_GENM_USUARIO>(v_Login_Usuario_Pa_Wcf);

                var result = new T_AUX_APP_MOVIL_DGAC_LN().prd_Login_Usuario_Personal_Aeronautico(o_Genm_Usuario);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    response.Success = false;
                    response.Code = "400";
                    response.Message = "No se puede grabar";
                    response.Validations = new List<string>() { result["message"].ToString() };
                    return response;
                }

                o_Genm_Usuario = new T_AUX_APP_MOVIL_DGAC_LN().prd_Get_Usuario_Personal_Aeronautico(Convert.ToString(result["XID_USUARIO"]));

                response.Success = true;
                response.Code = "200";
                response.Message = result["message"].ToString();
                response.Data = Mapper.Map<T_GENM_USUARIO_WCF>(o_Genm_Usuario);
                return response;
            }
            catch (Exception ex)
            {
                _logger.Error("¡Lo sentimos! Hubo un problema", ex);

                WebOperationContext.Current.OutgoingResponse.StatusCode = HttpStatusCode.InternalServerError;

                response.Success = false;
                response.Code = "500";
                response.Message = "¡Lo sentimos! Hubo un problema";
                return response;
            }
        }

        public StatusResponse<V_GET_PERSONAL_AERONAUTICO_WCF> Validar_Personal_Aeronautico(V_VALIDATE_PERSONAL_AERONAUTICO_WCF v_Validate_Personal_Aeronautico_Wcf)
        {
            var response = new StatusResponse<V_GET_PERSONAL_AERONAUTICO_WCF>();

            try
            {
                var validations = ValidatorHelper.Validate(v_Validate_Personal_Aeronautico_Wcf);

                if (validations.Count > 0)
                {
                    response.Success = false;
                    response.Code = "400";
                    response.Message = "Error de validación";
                    response.Validations = validations.Select(o => o.ErrorMessage).ToList();
                    return response;
                }

                var o_Genm_Personal_Aeronautico = Mapper.Map<T_GENM_PERSONAL_AERONAUTICO>(v_Validate_Personal_Aeronautico_Wcf);

                var result = new T_AUX_APP_MOVIL_DGAC_LN().prd_Validate_Personal_Aeronautico(o_Genm_Personal_Aeronautico);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    response.Success = false;
                    response.Code = "400";
                    response.Message = "No se puede grabar";
                    response.Validations = new List<string>() { result["message"].ToString() };
                    return response;
                }
                
                o_Genm_Personal_Aeronautico = new T_AUX_APP_MOVIL_DGAC_LN().prd_Get_Personal_Aeronautico(Convert.ToString(result["XID_PERSONAL_AERONAUTICO"]));

                response.Success = true;
                response.Code = "200";
                response.Message = result["message"].ToString();
                response.Data = Mapper.Map<V_GET_PERSONAL_AERONAUTICO_WCF>(o_Genm_Personal_Aeronautico);
                return response;
            }
            catch (Exception ex)
            {
                _logger.Error("¡Lo sentimos! Hubo un problema", ex);

                WebOperationContext.Current.OutgoingResponse.StatusCode = HttpStatusCode.InternalServerError;

                response.Success = false;
                response.Code = "500";
                response.Message = "¡Lo sentimos! Hubo un problema";
                return response;
            }
        }

        public StatusResponse Insertar_Usuario_Personal_Aeronautico(V_INSERT_USUARIO_PA_WCF v_Insert_Usuario_Pa_Wcf)
        {
            var response = new StatusResponse();

            try
            {
                var validationResults = ValidatorHelper.Validate(v_Insert_Usuario_Pa_Wcf);

                if (validationResults.Count > 0)
                {
                    response.Success = false;
                    response.Code = "400";
                    response.Message = "No se puede grabar";
                    response.Validations = validationResults.Select(o => o.ErrorMessage).ToList();
                    return response;
                }

                var o_Genm_Personal_Aeronautico = Mapper.Map<T_GENM_PERSONAL_AERONAUTICO>(v_Insert_Usuario_Pa_Wcf);
                o_Genm_Personal_Aeronautico.FEC_REG = Variables.FechaHoy;

                var result = new T_AUX_APP_MOVIL_DGAC_LN().prd_Insert_Usuario_Personal_Aeronautico(o_Genm_Personal_Aeronautico);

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

        public StatusResponse<V_GET_PERSONAL_AERONAUTICO_WCF> Obtener_Personal_Aeronautico(string XID_PERSONAL_AERONAUTICO)
        {
            var response = new StatusResponse<V_GET_PERSONAL_AERONAUTICO_WCF>();

            try
            {
                if (String.IsNullOrEmpty(XID_PERSONAL_AERONAUTICO))
                {
                    WebOperationContext.Current.OutgoingResponse.StatusCode = HttpStatusCode.BadRequest;

                    response.Success = false;
                    response.Code = "400";
                    response.Message = "Solicitud incorrecta";
                    return response;
                }

                var o_Genm_Personal_Aeronautico = new T_AUX_APP_MOVIL_DGAC_LN().prd_Get_Personal_Aeronautico(XID_PERSONAL_AERONAUTICO);

                response.Success = true;
                response.Code = "200";
                response.Message = "";
                response.Data = Mapper.Map<V_GET_PERSONAL_AERONAUTICO_WCF>(o_Genm_Personal_Aeronautico);

                return response;
            }
            catch (Exception ex)
            {
                _logger.Error("¡Lo sentimos! Hubo un problema", ex);

                WebOperationContext.Current.OutgoingResponse.StatusCode = HttpStatusCode.InternalServerError;

                response.Success = false;
                response.Code = "500";
                response.Message = "¡Lo sentimos! Hubo un problema";
                return response;
            }
        }
    }
}
