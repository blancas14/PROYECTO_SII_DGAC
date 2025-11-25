using AutoMapper;
using Entidades;
using LogicaNegocios;
using PDGAC_IntegradoWCF.DTO;
using PDGAC_IntegradoWCF.Filters;
using PDGAC_IntegradoWCF.Interfaces;
using PDGAC_IntegradoWCF.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using UPDGAC_IntegradoWCF.Utils;
using UtilFactoria;

namespace PDGAC_IntegradoWCF
{
    [AutomapServiceBehavior]
    [GlobalErrorBehavior(typeof(GlobalErrorHandler))]
    public class LicenciaAeronauticaService : ILicenciaAeronauticaService
    {
        public StatusResponse Ping()
        {
            var response = new StatusResponse();
            response.Success = true;
            response.Code = "200";
            response.Message = "Ping";
            return response;
        }

        public StatusResponse Login(V_LOGIN_USUARIO_PA_WCF v_Login_Usuario_Pa_Wcf)
        {
            var response = new StatusResponse();

            var validationResults = ValidatorHelper.Validate(v_Login_Usuario_Pa_Wcf);

            if (validationResults.Count > 0)
            {
                response.Success = false;
                response.Code = "400";
                response.Message = "Acceso no autorizado";
                response.Validations = validationResults.Select(o => o.ErrorMessage).ToList();
                return response;
            }

            var result = new T_GENM_LICENCIA_AERONAUTICA_LN().prd_Login_Usuario_Pa(Mapper.Map<T_GENM_USUARIO_PA>(v_Login_Usuario_Pa_Wcf));

            if (!Convert.ToBoolean(result["flag"]))
            {
                response.Success = false;
                response.Code = "401";
                response.Message = "Acceso no autorizado";
                response.Validations = new List<string>() { result["message"].ToString() };
                return response;
            }

            var o_Genm_Usuario_Pa = new T_GENM_LICENCIA_AERONAUTICA_LN().prd_Get_Usuario_Pa(result["XID_USUARIO_PA"].ToString());

            var token = TokenGenerator.GenerateTokenJwt(Mapper.Map<UserClaims>(o_Genm_Usuario_Pa));

            response.Success = true;
            response.Code = "200";
            response.Message = token;
            return response;
        }

        [Authorization]
        public V_GET_PERSONAL_AERONAUTICO_WCF GetPersonalAeronautico()
        {
            var o_Genm_Personal_Aeronautico = new T_GENM_LICENCIA_AERONAUTICA_LN().prd_Get_Personal_Aeronautico(TokenHelper.GetUserIdFromToken());

            return Mapper.Map<V_GET_PERSONAL_AERONAUTICO_WCF>(o_Genm_Personal_Aeronautico);
        }

        [Authorization]
        public List<V_GET_LICENCIA_WCF> SelectLicencia()
        {
            var l_Genm_Licencia = new T_GENM_LICENCIA_AERONAUTICA_LN().prd_Select_Licencia(TokenHelper.GetUserIdFromToken());

            return Mapper.Map<List<V_GET_LICENCIA_WCF>>(l_Genm_Licencia);
        }

        public StatusResponse<V_GET_LICENCIA_WCF> Validate(V_VALIDATE_USUARIO_PA_WCF v_Validate_Personal_Aeronautico_Wcf)
        {
            var response = new StatusResponse<V_GET_LICENCIA_WCF>();

            var validationResults = ValidatorHelper.Validate(v_Validate_Personal_Aeronautico_Wcf);

            if (validationResults.Count > 0)
            {
                response.Success = false;
                response.Code = "400";
                response.Message = "No se puede grabar";
                response.Validations = validationResults.Select(o => o.ErrorMessage).ToList();
                return response;
            }

            var result = new T_GENM_LICENCIA_AERONAUTICA_LN().prd_Validate_Usuario_Pa(Mapper.Map<T_GENM_USUARIO_PA>(v_Validate_Personal_Aeronautico_Wcf));

            if (!Convert.ToBoolean(result["flag"]))
            {
                response.Success = false;
                response.Code = "401";
                response.Message = "No se puede grabar";
                response.Validations = new List<string>() { result["message"].ToString() };
                return response;
            }

            var o_Genm_Licencia = new T_GENM_LICENCIA_AERONAUTICA_LN().prd_Get_Licencia(result["XID_LICENCIA"].ToString());

            response.Success = true;
            response.Code = "200";
            response.Message = result["message"].ToString();
            response.Data = Mapper.Map<V_GET_LICENCIA_WCF>(o_Genm_Licencia);
            return response;
        }

        public List<V_GET_TIPO_LICENCIA_WCF> SelectTipoLicencia()
        {
            var l_Mae_Tipo_Licencia = new T_GENM_LICENCIA_AERONAUTICA_LN().prd_Select_Tipo_Licencia();

            return Mapper.Map<List<V_GET_TIPO_LICENCIA_WCF>>(l_Mae_Tipo_Licencia);
        }

        public StatusResponse Insert(V_INSERT_USUARIO_PA_WCF v_Insert_Usuario_Pa_Wcf)
        {
            var response = new StatusResponse();

            var validationResults = ValidatorHelper.Validate(v_Insert_Usuario_Pa_Wcf);

            if (validationResults.Count > 0)
            {
                response.Success = false;
                response.Code = "400";
                response.Message = "No se puede grabar";
                response.Validations = validationResults.Select(o => o.ErrorMessage).ToList();
                return response;
            }

            var result = new T_GENM_LICENCIA_AERONAUTICA_LN().prd_Insert_Usuario_Pa(Mapper.Map<T_GENM_USUARIO_PA>(v_Insert_Usuario_Pa_Wcf));

            if (!Convert.ToBoolean(result["flag"]))
            {
                response.Success = false;
                response.Code = "401";
                response.Message = "No se puede grabar";
                response.Validations = new List<string>() { result["message"].ToString() };
                return response;
            }

            response.Success = true;
            response.Code = "200";
            response.Message = "Se guardo con exito";
            return response;
        }

        [Authorization]
        public List<V_GET_EVALUACION_LIC_WCF> SelectNivelOaci()
        {
            var l_Genm_Evaluacion_Lic = new T_GENM_LICENCIA_AERONAUTICA_LN().prd_Select_Nivel_Oaci(TokenHelper.GetUserIdFromToken());

            return Mapper.Map<List<V_GET_EVALUACION_LIC_WCF>>(l_Genm_Evaluacion_Lic);
        }

        [Authorization]
        public V_GET_RECORD_HORA_WCF GetRecordHora(string XID_TIPO_FUNCION)
        {
            var o_Genm_Record_Hora = new T_GENM_RECORD_HORA();

            if (!string.IsNullOrEmpty(XID_TIPO_FUNCION) && StringHelper.IsValidEncryptedString(XID_TIPO_FUNCION, ConfigHelper.GetSetting("EncryptedText")))
            {
                o_Genm_Record_Hora = new T_GENM_LICENCIA_AERONAUTICA_LN().prd_Select_Record_Hora(TokenHelper.GetUserIdFromToken(), XID_TIPO_FUNCION);
            }
            return Mapper.Map<V_GET_RECORD_HORA_WCF>(o_Genm_Record_Hora);
        }

        [Authorization]
        public List<V_GET_RESERVA_EXAMEN_PVE_WCF> SelectReservaExamenPve(string XSTART_DATE, string XEND_DATE)
        {
            var l_Genm_Reserva_Examen_Pve = new List<T_GENM_RESERVA_EXAMEN_PVE>();

            if (!string.IsNullOrEmpty(XSTART_DATE) && StringHelper.IsValidDate(XSTART_DATE, "dd/MM/yyyy")
                && !string.IsNullOrEmpty(XEND_DATE) && StringHelper.IsValidDate(XEND_DATE, "dd/MM/yyyy"))
            {
                l_Genm_Reserva_Examen_Pve = new T_GENM_LICENCIA_AERONAUTICA_LN().prd_Select_Reserva_Examen_Pve(TokenHelper.GetUserIdFromToken(), XSTART_DATE, XEND_DATE);
            }
            return Mapper.Map<List<V_GET_RESERVA_EXAMEN_PVE_WCF>>(l_Genm_Reserva_Examen_Pve);
        }

        [Authorization]
        public V_GET_RES_EVAL_EXAMEN_WCF GetResEvalExamen()
        {
            var o_Genm_Res_Eval_Examen = new T_GENM_LICENCIA_AERONAUTICA_LN().prd_Get_Res_Eval_Examen(TokenHelper.GetUserIdFromToken());

            return Mapper.Map<V_GET_RES_EVAL_EXAMEN_WCF>(o_Genm_Res_Eval_Examen);
        }

        [Authorization]
        public List<V_GET_VINCULO_LABORAL_PJ_PA_WCF> SelectVinculoLaboral()
        {
            var o_Gend_Vinculo_Laboral_Pj_Pa = new T_GENM_LICENCIA_AERONAUTICA_LN().prd_Select_Vinculo_Laboral(TokenHelper.GetUserIdFromToken());

            return Mapper.Map<List<V_GET_VINCULO_LABORAL_PJ_PA_WCF>>(o_Gend_Vinculo_Laboral_Pj_Pa);
        }
    }
}
